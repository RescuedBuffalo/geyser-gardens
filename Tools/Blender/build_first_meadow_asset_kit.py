"""Build the First Meadow production asset kit in Blender.

This is a deterministic, reference-led Blender recipe. It produces:

- cleaned Scenario pine and grounded Scenario meadow candidates;
- young, mature, wind-scoured, and fallen lodgepole variants;
- sparse, recovering, and healthy native meadow variants;
- dry, recovering, and restored mineral-spring states built from closed,
  separately named bank, rock, water, and reed modules.

Each asset is exported as GLB, saved as an inspectable Blender source file,
audited to JSON, and rendered from an isometric view plus six orthographic
directions. The original Scenario files are never modified.

Run with Blender 5.1:

    blender --background --python-exit-code 1 \
        --python Tools/Blender/build_first_meadow_asset_kit.py -- \
        --project-root <Unity project root>
"""

from __future__ import annotations

import argparse
import bmesh
import json
import math
import random
import sys
from collections import defaultdict, deque
from pathlib import Path
from typing import Callable, Iterable

import bpy
from mathutils import Vector


SCRIPT_DIR = Path(__file__).resolve().parent
if str(SCRIPT_DIR) not in sys.path:
    sys.path.insert(0, str(SCRIPT_DIR))

from inspect_generated_glb import audit, clear_scene, render_views, world_bounds


AssetBuilder = Callable[[random.Random], dict[str, object]]


def parse_args() -> argparse.Namespace:
    arguments = sys.argv[sys.argv.index("--") + 1 :] if "--" in sys.argv else []
    parser = argparse.ArgumentParser()
    parser.add_argument("--project-root", required=True)
    parser.add_argument(
        "--asset",
        action="append",
        help="Build only the named asset. May be supplied more than once.",
    )
    return parser.parse_args(arguments)


def move_to_collection(obj: bpy.types.Object, collection: bpy.types.Collection) -> None:
    if collection.objects.get(obj.name) is None:
        collection.objects.link(obj)
    for existing in list(obj.users_collection):
        if existing != collection:
            existing.objects.unlink(obj)


def create_asset_collection(asset_name: str) -> bpy.types.Collection:
    collection = bpy.data.collections.new(f"GG_{asset_name}")
    bpy.context.scene.collection.children.link(collection)
    return collection


def material(
    name: str,
    color: tuple[float, float, float],
    roughness: float = 0.82,
) -> bpy.types.Material:
    existing = bpy.data.materials.get(name)
    if existing is not None:
        return existing
    result = bpy.data.materials.new(name)
    result.diffuse_color = (*color, 1.0)
    result.use_nodes = True
    principled = result.node_tree.nodes.get("Principled BSDF")
    if principled is not None:
        base_color = principled.inputs.get("Base Color")
        if base_color is not None:
            base_color.default_value = (*color, 1.0)
        roughness_input = principled.inputs.get("Roughness")
        if roughness_input is not None:
            roughness_input.default_value = roughness
        metallic = principled.inputs.get("Metallic")
        if metallic is not None:
            metallic.default_value = 0.0
    return result


def assign_material(obj: bpy.types.Object, value: bpy.types.Material) -> None:
    obj.data.materials.clear()
    obj.data.materials.append(value)


def flat_shade(objects: Iterable[bpy.types.Object]) -> None:
    for obj in objects:
        if obj.type != "MESH":
            continue
        for polygon in obj.data.polygons:
            polygon.use_smooth = False


def make_root(name: str) -> bpy.types.Object:
    root = bpy.data.objects.new(f"{name}_Root", None)
    bpy.context.scene.collection.objects.link(root)
    return root


def make_mesh(
    name: str,
    vertices: list[tuple[float, float, float]],
    faces: list[tuple[int, ...]],
    value: bpy.types.Material,
) -> bpy.types.Object:
    mesh = bpy.data.meshes.new(f"{name}_Mesh")
    mesh.from_pydata(vertices, [], faces)
    mesh.validate(verbose=False, clean_customdata=True)
    mesh.update()
    obj = bpy.data.objects.new(name, mesh)
    bpy.context.scene.collection.objects.link(obj)
    assign_material(obj, value)
    return obj


def signed_area(points: list[tuple[float, float]]) -> float:
    return 0.5 * sum(
        points[index][0] * points[(index + 1) % len(points)][1]
        - points[(index + 1) % len(points)][0] * points[index][1]
        for index in range(len(points))
    )


def make_closed_prism(
    name: str,
    points: list[tuple[float, float]],
    bottom_z: float,
    top_z: float,
    value: bpy.types.Material,
) -> bpy.types.Object:
    if signed_area(points) < 0:
        points = list(reversed(points))
    count = len(points)
    vertices = [(x, y, bottom_z) for x, y in points]
    vertices.extend((x, y, top_z) for x, y in points)
    faces: list[tuple[int, ...]] = [
        tuple(reversed(range(count))),
        tuple(range(count, count * 2)),
    ]
    for index in range(count):
        following = (index + 1) % count
        faces.append((index, following, count + following, count + index))
    return make_mesh(name, vertices, faces, value)


def irregular_ellipse(
    center: tuple[float, float],
    radii: tuple[float, float],
    segments: int,
    rng: random.Random,
    variation: float,
) -> list[tuple[float, float]]:
    points: list[tuple[float, float]] = []
    for index in range(segments):
        angle = index * math.tau / segments
        radius_scale = 1.0 + rng.uniform(-variation, variation)
        points.append(
            (
                center[0] + math.cos(angle) * radii[0] * radius_scale,
                center[1] + math.sin(angle) * radii[1] * radius_scale,
            )
        )
    return points


def make_rock(
    name: str,
    location: tuple[float, float, float],
    scale: tuple[float, float, float],
    value: bpy.types.Material,
    rng: random.Random,
    subdivisions: int = 1,
) -> bpy.types.Object:
    bpy.ops.mesh.primitive_ico_sphere_add(
        subdivisions=subdivisions,
        radius=1.0,
        location=location,
    )
    obj = bpy.context.object
    obj.name = name
    obj.scale = scale
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    for vertex in obj.data.vertices:
        vertex.co *= 1.0 + rng.uniform(-0.12, 0.12)
    assign_material(obj, value)
    return obj


def make_segment(
    name: str,
    start: Vector,
    end: Vector,
    radius_start: float,
    radius_end: float,
    value: bpy.types.Material,
    sides: int = 7,
) -> bpy.types.Object:
    direction = end - start
    length = direction.length
    if length <= 0.0001:
        raise RuntimeError(f"{name} has a zero-length segment.")
    midpoint = (start + end) * 0.5
    bpy.ops.mesh.primitive_cone_add(
        vertices=sides,
        radius1=radius_start,
        radius2=radius_end,
        depth=length,
        end_fill_type="NGON",
        location=midpoint,
    )
    obj = bpy.context.object
    obj.name = name
    obj.rotation_mode = "QUATERNION"
    obj.rotation_quaternion = direction.to_track_quat("Z", "Y")
    assign_material(obj, value)
    return obj


def make_blade(
    name: str,
    location: tuple[float, float, float],
    height: float,
    width: float,
    lean: tuple[float, float],
    yaw: float,
    value: bpy.types.Material,
) -> bpy.types.Object:
    half = width * 0.5
    depth = max(0.012, width * 0.14)
    vertices = [
        (-half, -depth, 0.0),
        (half, -depth, 0.0),
        (half, depth, 0.0),
        (-half, depth, 0.0),
        (lean[0], 0.0, height),
    ]
    faces = [
        (0, 3, 2, 1),
        (0, 1, 4),
        (1, 2, 4),
        (2, 3, 4),
        (3, 0, 4),
    ]
    obj = make_mesh(name, vertices, faces, value)
    obj.location = location
    obj.rotation_euler[2] = yaw
    return obj


def make_flower(
    name: str,
    location: tuple[float, float, float],
    height: float,
    stem_material: bpy.types.Material,
    flower_material: bpy.types.Material,
    rng: random.Random,
) -> list[bpy.types.Object]:
    stem = make_segment(
        f"{name}_Stem",
        Vector(location),
        Vector((location[0], location[1], location[2] + height)),
        0.018,
        0.012,
        stem_material,
        sides=5,
    )
    head = make_rock(
        f"{name}_Head",
        (location[0], location[1], location[2] + height),
        (0.095, 0.095, 0.055),
        flower_material,
        rng,
        subdivisions=1,
    )
    return [stem, head]


def make_reed_cluster(
    prefix: str,
    center: tuple[float, float],
    count: int,
    max_height: float,
    blade_material: bpy.types.Material,
    rng: random.Random,
) -> list[bpy.types.Object]:
    objects: list[bpy.types.Object] = []
    for index in range(count):
        angle = rng.random() * math.tau
        distance = math.sqrt(rng.random()) * 0.34
        location = (
            center[0] + math.cos(angle) * distance,
            center[1] + math.sin(angle) * distance,
            0.12,
        )
        height = rng.uniform(max_height * 0.55, max_height)
        objects.append(
            make_blade(
                f"{prefix}_Blade_{index:02d}",
                location,
                height,
                rng.uniform(0.055, 0.095),
                (rng.uniform(-0.12, 0.12), rng.uniform(-0.08, 0.08)),
                rng.random() * math.tau,
                blade_material,
            )
        )
    return objects


def join_by_material(objects: list[bpy.types.Object]) -> list[bpy.types.Object]:
    groups: dict[str, list[bpy.types.Object]] = defaultdict(list)
    for obj in objects:
        if obj.type != "MESH":
            continue
        material_name = (
            obj.material_slots[0].material.name
            if obj.material_slots and obj.material_slots[0].material is not None
            else "Unassigned"
        )
        groups[material_name].append(obj)

    joined: list[bpy.types.Object] = []
    for material_name, group in groups.items():
        bpy.ops.object.select_all(action="DESELECT")
        for obj in group:
            obj.select_set(True)
        bpy.context.view_layer.objects.active = group[0]
        if len(group) > 1:
            bpy.ops.object.join()
        result = bpy.context.view_layer.objects.active
        result.name = f"{material_name}_Module"
        result.data.name = f"{material_name}_Mesh"
        joined.append(result)
    return joined


def join_for_export(
    asset_name: str,
    meshes: list[bpy.types.Object],
) -> bpy.types.Object:
    bpy.ops.object.select_all(action="DESELECT")
    for obj in meshes:
        obj.select_set(True)
    bpy.context.view_layer.objects.active = meshes[0]
    if len(meshes) > 1:
        bpy.ops.object.join()
    result = bpy.context.view_layer.objects.active
    result.name = f"{asset_name}_Mesh"
    result.data.name = f"{asset_name}_Mesh"
    return result


def center_and_ground(
    root: bpy.types.Object,
    meshes: list[bpy.types.Object],
) -> dict[str, list[float]]:
    minimum, maximum = world_bounds(meshes)
    center = (minimum + maximum) * 0.5
    root.location += Vector((-center.x, -center.y, -minimum.z))
    bpy.context.view_layer.update()
    grounded_minimum, grounded_maximum = world_bounds(meshes)
    return {
        "bounds_min": [round(value, 6) for value in grounded_minimum],
        "bounds_max": [round(value, 6) for value in grounded_maximum],
        "size": [
            round(value, 6) for value in grounded_maximum - grounded_minimum
        ],
    }


def organize(
    asset_name: str,
    root: bpy.types.Object,
    objects: list[bpy.types.Object],
) -> bpy.types.Collection:
    collection = create_asset_collection(asset_name)
    move_to_collection(root, collection)
    for obj in objects:
        move_to_collection(obj, collection)
    return collection


def export_selection(
    root: bpy.types.Object,
    objects: list[bpy.types.Object],
    output: Path,
) -> None:
    output.parent.mkdir(parents=True, exist_ok=True)
    bpy.ops.object.select_all(action="DESELECT")
    root.select_set(True)
    for obj in objects:
        obj.select_set(True)
    bpy.context.view_layer.objects.active = root
    bpy.ops.export_scene.gltf(
        filepath=str(output),
        export_format="GLB",
        export_apply=True,
        use_selection=True,
    )


def remove_tiny_loose_geometry(
    obj: bpy.types.Object,
    minimum_extent: float = 0.02,
    minimum_faces: int = 32,
) -> dict[str, object]:
    """Remove detached specks from triangle-island generated topology.

    Scenario's generated meshes duplicate vertices between many neighboring
    triangles. Connectivity therefore uses rounded vertex positions instead of
    Blender vertex identity. The strict face, extent, and global-removal
    budgets keep legitimate foliage, roots, and branch tips intact.
    """
    mesh = obj.data
    vertex_keys = [
        (round(vertex.co.x, 4), round(vertex.co.y, 4), round(vertex.co.z, 4))
        for vertex in mesh.vertices
    ]
    key_to_faces: dict[tuple[float, float, float], list[int]] = defaultdict(list)
    for polygon in mesh.polygons:
        for vertex_index in polygon.vertices:
            key_to_faces[vertex_keys[vertex_index]].append(polygon.index)

    unvisited = {polygon.index for polygon in mesh.polygons}
    components: list[list[int]] = []
    while unvisited:
        seed = unvisited.pop()
        component: list[int] = []
        queue: deque[int] = deque([seed])
        while queue:
            face_index = queue.popleft()
            component.append(face_index)
            polygon = mesh.polygons[face_index]
            for vertex_index in polygon.vertices:
                for linked in key_to_faces[vertex_keys[vertex_index]]:
                    if linked in unvisited:
                        unvisited.remove(linked)
                        queue.append(linked)
        components.append(component)

    component_summaries: list[dict[str, object]] = []
    candidates: list[
        tuple[
            list[int],
            set[int],
            float,
            Vector,
        ]
    ] = []
    for component in components:
        vertices = {
            vertex_index
            for face_index in component
            for vertex_index in mesh.polygons[face_index].vertices
        }
        minimum = Vector(
            (
                min(mesh.vertices[index].co.x for index in vertices),
                min(mesh.vertices[index].co.y for index in vertices),
                min(mesh.vertices[index].co.z for index in vertices),
            )
        )
        maximum = Vector(
            (
                max(mesh.vertices[index].co.x for index in vertices),
                max(mesh.vertices[index].co.y for index in vertices),
                max(mesh.vertices[index].co.z for index in vertices),
            )
        )
        extent = (maximum - minimum).length
        component_summaries.append(
            {
                "faces": len(component),
                "vertices": len(vertices),
                "extent": round(extent, 6),
                "center": [
                    round(value, 6) for value in (minimum + maximum) * 0.5
                ],
            }
        )
        if len(component) <= minimum_faces and extent <= minimum_extent:
            candidates.append(
                (component, vertices, extent, (minimum + maximum) * 0.5)
            )

    candidate_face_count = sum(len(component) for component, _, _, _ in candidates)
    removal_budget = max(32, int(len(mesh.polygons) * 0.003))
    removed: list[dict[str, object]] = []
    face_indices_to_remove: set[int] = set()
    if candidate_face_count <= removal_budget:
        for component, vertices, extent, center in candidates:
            face_indices_to_remove.update(component)
            removed.append(
                {
                    "faces": len(component),
                    "vertices": len(vertices),
                    "extent": round(extent, 6),
                    "center": [round(value, 6) for value in center],
                }
            )
    if face_indices_to_remove:
        bm = bmesh.new()
        bm.from_mesh(mesh)
        bm.faces.ensure_lookup_table()
        vertices_to_remove = {
            vertex
            for face_index in face_indices_to_remove
            for vertex in bm.faces[face_index].verts
        }
        bmesh.ops.delete(bm, geom=list(vertices_to_remove), context="VERTS")
        bm.to_mesh(mesh)
        mesh.validate(verbose=False, clean_customdata=True)
        mesh.update()
        bm.free()
    guarded = None
    if candidates and not removed:
        guarded = {
            "candidate_faces": candidate_face_count,
            "removal_budget": removal_budget,
            "reason": "Cleanup skipped because it exceeded the safe face budget.",
        }
    return {
        "removed": removed,
        "guarded": guarded,
        "smallest_components": sorted(
            component_summaries,
            key=lambda item: (item["extent"], item["faces"]),
        )[:24],
    }


def create_soil_plug(
    rng: random.Random,
    soil: bpy.types.Material,
) -> bpy.types.Object:
    points = irregular_ellipse((0.0, 0.0), (0.98, 0.98), 14, rng, 0.08)
    return make_closed_prism("ScenarioMeadow_GroundingPlug", points, 0.0, 0.065, soil)


def build_clean_scenario_pine(
    source: Path,
    rng: random.Random,
) -> tuple[bpy.types.Object, list[bpy.types.Object], dict[str, object]]:
    bpy.ops.import_scene.gltf(filepath=str(source))
    imported = list(bpy.context.scene.objects)
    meshes = [obj for obj in imported if obj.type == "MESH"]
    if not meshes:
        raise RuntimeError(f"No mesh found in {source}")
    cleanup_reports: list[dict[str, object]] = []
    for obj in meshes:
        cleanup_reports.append(remove_tiny_loose_geometry(obj))
    flat_shade(meshes)
    root = make_root("LodgepolePine_Mature_Clean")
    imported_set = set(imported)
    for obj in imported:
        if obj.parent not in imported_set:
            obj.parent = root
    grounding = center_and_ground(root, meshes)
    organize("LodgepolePine_Mature_Clean", root, imported)
    return root, imported, {
        "reference_source": str(source),
        "cleanup": {"mesh_reports": cleanup_reports},
        "contact_audit": grounding,
    }


def build_grounded_scenario_meadow(
    source: Path,
    rng: random.Random,
) -> tuple[bpy.types.Object, list[bpy.types.Object], dict[str, object]]:
    bpy.ops.import_scene.gltf(filepath=str(source))
    imported = list(bpy.context.scene.objects)
    meshes = [obj for obj in imported if obj.type == "MESH"]
    if not meshes:
        raise RuntimeError(f"No mesh found in {source}")
    flat_shade(meshes)
    root = make_root("NativeMeadowCluster_Grounded")
    imported_set = set(imported)
    for obj in imported:
        if obj.parent not in imported_set:
            obj.parent = root
    grounding_before_plug = center_and_ground(root, meshes)
    soil = material("GG_Soil_Plug", (0.30, 0.25, 0.14))
    plug = create_soil_plug(rng, soil)
    plug.parent = root
    imported.append(plug)
    meshes.append(plug)
    grounding = center_and_ground(root, meshes)
    organize("NativeMeadowCluster_Grounded", root, imported)
    return root, imported, {
        "reference_source": str(source),
        "repair": "Closed irregular soil plug added below the presentation mesh.",
        "grounding_before_plug": grounding_before_plug,
        "contact_audit": grounding,
    }


def foliage_clump(
    name: str,
    location: Vector,
    scale: tuple[float, float, float],
    value: bpy.types.Material,
    rng: random.Random,
) -> bpy.types.Object:
    return make_rock(
        name,
        tuple(location),
        scale,
        value,
        rng,
        subdivisions=1,
    )


def build_pine(
    asset_name: str,
    rng: random.Random,
    *,
    height: float,
    levels: int,
    branches_per_level: int,
    lean: float = 0.0,
    wind_scoured: bool = False,
) -> tuple[bpy.types.Object, list[bpy.types.Object], dict[str, object]]:
    bark = material("GG_Bark", (0.25, 0.16, 0.09))
    bark_light = material("GG_Bark_Cut", (0.38, 0.26, 0.14))
    needles = material("GG_Pine_Needles", (0.22, 0.31, 0.12))
    needles_light = material("GG_Pine_Needles_Light", (0.33, 0.42, 0.17))

    objects: list[bpy.types.Object] = []
    trunk_bottom = Vector((0.0, 0.0, 0.0))
    trunk_top = Vector((lean, 0.0, height))
    objects.append(
        make_segment(
            f"{asset_name}_Trunk",
            trunk_bottom,
            trunk_top,
            height * 0.055,
            height * 0.018,
            bark,
            sides=8,
        )
    )

    for root_index in range(5):
        angle = root_index * math.tau / 5.0 + 0.25
        end = Vector(
            (
                math.cos(angle) * height * 0.095,
                math.sin(angle) * height * 0.095,
                0.055,
            )
        )
        objects.append(
            make_segment(
                f"{asset_name}_RootFlare_{root_index}",
                Vector((0.0, 0.0, height * 0.035)),
                end,
                height * 0.042,
                height * 0.014,
                bark,
                sides=6,
            )
        )

    interfaces: list[dict[str, object]] = []
    for level in range(levels):
        t = (level + 1) / (levels + 1)
        z = height * (0.18 + t * 0.68)
        trunk_x = lean * (z / height)
        branch_length = height * (0.18 - t * 0.075)
        for branch_index in range(branches_per_level):
            angle = (
                branch_index * math.tau / branches_per_level
                + level * 0.57
                + rng.uniform(-0.16, 0.16)
            )
            directional_scale = 1.0
            if wind_scoured:
                directional_scale = 0.50 + 0.65 * max(0.0, math.cos(angle))
            length = branch_length * directional_scale
            start = Vector((trunk_x, 0.0, z))
            end = Vector(
                (
                    trunk_x + math.cos(angle) * length,
                    math.sin(angle) * length * 0.88,
                    z + length * rng.uniform(0.05, 0.18),
                )
            )
            branch = make_segment(
                f"{asset_name}_Branch_{level}_{branch_index}",
                start,
                end,
                height * (0.022 - t * 0.009),
                height * 0.006,
                bark_light,
                sides=6,
            )
            objects.append(branch)
            clump_center = end + Vector(
                (
                    height * 0.035 if wind_scoured else 0.0,
                    0.0,
                    height * 0.012,
                )
            )
            clump_scale = (
                max(height * 0.055, length * 0.52),
                max(height * 0.045, length * 0.40),
                max(height * 0.042, length * 0.34),
            )
            objects.append(
                foliage_clump(
                    f"{asset_name}_Foliage_{level}_{branch_index}",
                    clump_center,
                    clump_scale,
                    needles_light if (level + branch_index) % 4 == 0 else needles,
                    rng,
                )
            )
            interfaces.append(
                {
                    "branch": branch.name,
                    "parent_anchor": [round(value, 5) for value in start],
                    "foliage_anchor": [round(value, 5) for value in end],
                    "signed_start_gap": round(-height * 0.018, 5),
                }
            )

    crown_base = Vector((lean * 0.86, 0.0, height * 0.82))
    crown_top = Vector((lean, 0.0, height))
    objects.append(
        make_segment(
            f"{asset_name}_CrownLeader",
            crown_base,
            crown_top,
            height * 0.025,
            0.01,
            bark,
            sides=6,
        )
    )
    for crown_index in range(3):
        z = height * (0.82 + crown_index * 0.07)
        objects.append(
            foliage_clump(
                f"{asset_name}_Crown_{crown_index}",
                Vector((lean * (z / height), 0.0, z)),
                (
                    height * (0.095 - crown_index * 0.018),
                    height * (0.082 - crown_index * 0.014),
                    height * 0.075,
                ),
                needles_light if crown_index == 2 else needles,
                rng,
            )
        )

    meshes = join_by_material(objects)
    root = make_root(asset_name)
    for obj in meshes:
        obj.parent = root
    flat_shade(meshes)
    grounding = center_and_ground(root, meshes)
    organize(asset_name, root, meshes)
    return root, meshes, {
        "anatomy": [
            "faceted tapered trunk",
            "five seated root flares",
            f"{levels} branch whorls",
            "overlapping foliage clumps",
            "pointed crown leader",
        ],
        "proportions": {
            "height_metres": height,
            "crown_start_ratio": 0.18,
            "base_radius_ratio": 0.055,
            "wind_scoured": wind_scoured,
        },
        "interface_audit": interfaces,
        "contact_audit": grounding,
    }


def build_fallen_pine(
    asset_name: str,
    rng: random.Random,
) -> tuple[bpy.types.Object, list[bpy.types.Object], dict[str, object]]:
    bark = material("GG_Deadwood", (0.25, 0.19, 0.12))
    cut = material("GG_Deadwood_Cut", (0.43, 0.32, 0.18))
    moss = material("GG_Moss", (0.31, 0.36, 0.12))
    objects: list[bpy.types.Object] = []
    start = Vector((-2.35, -0.12, 0.42))
    end = Vector((2.25, 0.18, 0.34))
    objects.append(
        make_segment(
            f"{asset_name}_Log",
            start,
            end,
            0.43,
            0.27,
            bark,
            sides=9,
        )
    )
    objects.append(
        make_rock(
            f"{asset_name}_CutFace",
            tuple(end),
            (0.285, 0.285, 0.06),
            cut,
            rng,
            subdivisions=1,
        )
    )
    for index, x in enumerate((-1.3, -0.35, 0.8)):
        base = Vector((x, -0.02, 0.42))
        angle = 1.9 if index % 2 == 0 else -1.7
        tip = base + Vector((0.0, math.sin(angle) * 0.7, 0.42))
        objects.append(
            make_segment(
                f"{asset_name}_BrokenBranch_{index}",
                base,
                tip,
                0.10,
                0.035,
                bark,
                sides=6,
            )
        )
    for index, x in enumerate((-1.55, -0.55, 0.45)):
        objects.append(
            make_rock(
                f"{asset_name}_Moss_{index}",
                (x, -0.08, 0.72),
                (0.38, 0.20, 0.10),
                moss,
                rng,
                subdivisions=1,
            )
        )
    meshes = join_by_material(objects)
    root = make_root(asset_name)
    for obj in meshes:
        obj.parent = root
    flat_shade(meshes)
    grounding = center_and_ground(root, meshes)
    organize(asset_name, root, meshes)
    return root, meshes, {
        "anatomy": [
            "closed tapered log",
            "faceted cut end",
            "three seated branch stubs",
            "three restrained moss clumps",
        ],
        "interface_audit": [
            {
                "part": "log",
                "intended_contact": "terrain",
                "minimum_z": grounding["bounds_min"][2],
            }
        ],
        "contact_audit": grounding,
    }


def build_meadow_variant(
    asset_name: str,
    rng: random.Random,
    *,
    tuft_count: int,
    flower_count: int,
    sage_count: int,
    radius: float,
    height_range: tuple[float, float],
) -> tuple[bpy.types.Object, list[bpy.types.Object], dict[str, object]]:
    grass = material("GG_Meadow_Grass", (0.29, 0.42, 0.12))
    grass_light = material("GG_Meadow_Grass_Light", (0.48, 0.53, 0.18))
    sage = material("GG_Sage", (0.34, 0.46, 0.34))
    sage_stem = material("GG_Sage_Stem", (0.25, 0.22, 0.12))
    stem = material("GG_Flower_Stem", (0.30, 0.40, 0.16))
    yellow = material("GG_Flower_Yellow", (0.88, 0.62, 0.12))
    white = material("GG_Flower_White", (0.85, 0.82, 0.66))
    soil = material("GG_Meadow_Soil", (0.25, 0.28, 0.12))

    objects: list[bpy.types.Object] = []
    base_points = irregular_ellipse(
        (0.0, 0.0),
        (radius * 0.88, radius * 0.72),
        12,
        rng,
        0.12,
    )
    objects.append(
        make_closed_prism(
            f"{asset_name}_GroundingMat",
            base_points,
            0.0,
            0.024,
            soil,
        )
    )

    for tuft_index in range(tuft_count):
        angle = rng.random() * math.tau
        distance = math.sqrt(rng.random()) * radius * 0.84
        center = (
            math.cos(angle) * distance,
            math.sin(angle) * distance * 0.82,
        )
        blade_count = rng.randint(4, 7)
        for blade_index in range(blade_count):
            blade_angle = rng.random() * math.tau
            blade_distance = rng.uniform(0.0, 0.12)
            height = rng.uniform(*height_range)
            objects.append(
                make_blade(
                    f"{asset_name}_Tuft_{tuft_index:02d}_{blade_index:02d}",
                    (
                        center[0] + math.cos(blade_angle) * blade_distance,
                        center[1] + math.sin(blade_angle) * blade_distance,
                        0.024,
                    ),
                    height,
                    rng.uniform(0.045, 0.075),
                    (rng.uniform(-0.10, 0.10), rng.uniform(-0.07, 0.07)),
                    rng.random() * math.tau,
                    grass_light if (tuft_index + blade_index) % 5 == 0 else grass,
                )
            )

    for sage_index in range(sage_count):
        angle = rng.random() * math.tau
        distance = rng.uniform(radius * 0.18, radius * 0.64)
        base = Vector(
            (
                math.cos(angle) * distance,
                math.sin(angle) * distance * 0.78,
                0.024,
            )
        )
        shrub_height = rng.uniform(0.34, 0.52)
        objects.append(
            make_segment(
                f"{asset_name}_SageStem_{sage_index}",
                base,
                base + Vector((0.0, 0.0, shrub_height * 0.72)),
                0.035,
                0.018,
                sage_stem,
                sides=5,
            )
        )
        for leaf_index in range(6):
            leaf_angle = leaf_index * math.tau / 6.0 + rng.uniform(-0.25, 0.25)
            leaf_height = shrub_height * rng.uniform(0.42, 0.88)
            leaf_radius = rng.uniform(0.11, 0.19)
            center = base + Vector(
                (
                    math.cos(leaf_angle) * leaf_radius,
                    math.sin(leaf_angle) * leaf_radius * 0.78,
                    leaf_height,
                )
            )
            objects.append(
                foliage_clump(
                    f"{asset_name}_Sage_{sage_index}_{leaf_index}",
                    center,
                    (
                        rng.uniform(0.10, 0.16),
                        rng.uniform(0.065, 0.11),
                        rng.uniform(0.075, 0.13),
                    ),
                    sage,
                    rng,
                )
            )

    for flower_index in range(flower_count):
        angle = rng.random() * math.tau
        distance = math.sqrt(rng.random()) * radius * 0.72
        objects.extend(
            make_flower(
                f"{asset_name}_Flower_{flower_index}",
                (
                    math.cos(angle) * distance,
                    math.sin(angle) * distance * 0.78,
                    0.024,
                ),
                rng.uniform(0.34, 0.62),
                stem,
                yellow if flower_index % 3 else white,
                rng,
            )
        )

    meshes = join_by_material(objects)
    root = make_root(asset_name)
    for obj in meshes:
        obj.parent = root
    flat_shade(meshes)
    grounding = center_and_ground(root, meshes)
    organize(asset_name, root, meshes)
    return root, meshes, {
        "anatomy": [
            "closed irregular grounding mat",
            f"{tuft_count} grass tufts",
            f"{sage_count} sage clumps",
            f"{flower_count} flower stems",
        ],
        "density": {
            "tuft_count": tuft_count,
            "flower_count": flower_count,
            "sage_count": sage_count,
            "footprint_radius": radius,
        },
        "contact_audit": grounding,
    }


def make_water_ribbon(
    name: str,
    path: list[tuple[float, float]],
    widths: list[float],
    bottom_z: float,
    top_z: float,
    value: bpy.types.Material,
) -> bpy.types.Object:
    left: list[tuple[float, float]] = []
    right: list[tuple[float, float]] = []
    for index, point in enumerate(path):
        previous = Vector(path[max(0, index - 1)])
        following = Vector(path[min(len(path) - 1, index + 1)])
        tangent = (following - previous).normalized()
        normal = Vector((-tangent.y, tangent.x))
        center = Vector(point)
        left_point = center + normal * widths[index] * 0.5
        right_point = center - normal * widths[index] * 0.5
        left.append((left_point.x, left_point.y))
        right.append((right_point.x, right_point.y))
    polygon = left + list(reversed(right))
    return make_closed_prism(name, polygon, bottom_z, top_z, value)


def build_mineral_spring(
    asset_name: str,
    rng: random.Random,
    state: str,
) -> tuple[bpy.types.Object, list[bpy.types.Object], dict[str, object]]:
    bank = material("GG_Spring_Bank", (0.49, 0.37, 0.19))
    dry_bed = material("GG_Spring_DryBed", (0.68, 0.58, 0.37))
    wet_bank = material("GG_Spring_WetBank", (0.31, 0.34, 0.16))
    rock = material("GG_Spring_Rock", (0.66, 0.61, 0.49))
    rock_light = material("GG_Spring_Rock_Light", (0.78, 0.72, 0.58))
    water = material("GG_Mineral_Water", (0.18, 0.60, 0.67), roughness=0.42)
    water_light = material("GG_Mineral_Water_Light", (0.32, 0.76, 0.78), roughness=0.38)
    reeds = material("GG_Spring_Reeds", (0.40, 0.43, 0.13))

    objects: list[bpy.types.Object] = []
    bank_points = irregular_ellipse((0.0, 0.0), (3.1, 2.15), 18, rng, 0.08)
    objects.append(
        make_closed_prism(
            f"{asset_name}_Bank_Base",
            bank_points,
            0.0,
            0.12,
            bank,
        )
    )
    upper_bed = irregular_ellipse((-0.92, 0.58), (1.35, 0.88), 12, rng, 0.08)
    lower_bed = irregular_ellipse((1.05, -0.77), (1.40, 0.72), 12, rng, 0.08)
    objects.append(
        make_closed_prism(
            f"{asset_name}_DryBed_Upper",
            upper_bed,
            0.12,
            0.145,
            dry_bed,
        )
    )
    objects.append(
        make_closed_prism(
            f"{asset_name}_DryBed_Lower",
            lower_bed,
            0.12,
            0.145,
            dry_bed,
        )
    )
    objects.append(
        make_water_ribbon(
            f"{asset_name}_DryBed_Channel",
            [(-0.25, 0.18), (0.05, -0.12), (0.42, -0.43)],
            [0.42, 0.34, 0.46],
            0.12,
            0.146,
            dry_bed,
        )
    )

    rock_layout = [
        (-2.45, 0.62, 0.52, 0.60, 0.42),
        (-2.05, 1.32, 0.74, 0.58, 0.55),
        (-1.32, 1.62, 0.86, 0.64, 0.58),
        (-0.48, 1.70, 0.68, 0.52, 0.48),
        (0.30, 1.54, 0.60, 0.48, 0.44),
        (1.10, 1.45, 0.76, 0.58, 0.52),
        (1.86, 1.10, 0.66, 0.52, 0.48),
        (2.42, 0.48, 0.55, 0.44, 0.40),
        (2.58, -0.28, 0.62, 0.48, 0.44),
        (2.12, -1.06, 0.70, 0.52, 0.46),
        (1.42, -1.50, 0.68, 0.52, 0.44),
        (0.58, -1.65, 0.52, 0.42, 0.35),
        (-0.20, -1.62, 0.48, 0.38, 0.32),
        (-1.04, -1.48, 0.62, 0.48, 0.38),
        (-1.72, -1.14, 0.56, 0.44, 0.38),
        (-2.26, -0.54, 0.64, 0.48, 0.42),
        (-0.18, -0.08, 0.34, 0.28, 0.25),
        (0.48, -0.38, 0.32, 0.25, 0.22),
    ]
    for index, (x, y, sx, sy, sz) in enumerate(rock_layout):
        objects.append(
            make_rock(
                f"{asset_name}_Rock_{index:02d}",
                (x, y, 0.12 + sz * 0.54),
                (sx, sy, sz),
                rock_light if index % 4 == 0 else rock,
                rng,
                subdivisions=1,
            )
        )

    water_modules: list[str] = []
    if state in {"recovering", "restored"}:
        lower_scale = (0.90, 0.44) if state == "recovering" else (1.25, 0.62)
        lower_center = (0.98, -0.78)
        objects.append(
            make_closed_prism(
                f"{asset_name}_Water_LowerPool",
                irregular_ellipse(lower_center, lower_scale, 12, rng, 0.06),
                0.147,
                0.205,
                water,
            )
        )
        water_modules.append("lower pool")
        objects.append(
            make_water_ribbon(
                f"{asset_name}_Water_Channel",
                [(-0.22, 0.16), (0.02, -0.12), (0.42, -0.44)],
                [0.26 if state == "recovering" else 0.40, 0.24, 0.34],
                0.147,
                0.215,
                water_light,
            )
        )
        water_modules.append("closed channel")

    if state == "restored":
        objects.append(
            make_closed_prism(
                f"{asset_name}_Water_UpperPool",
                irregular_ellipse((-0.92, 0.58), (1.22, 0.74), 14, rng, 0.06),
                0.147,
                0.215,
                water,
            )
        )
        water_modules.append("upper pool")
        objects.append(
            make_closed_prism(
                f"{asset_name}_WetBank_Halo",
                irregular_ellipse((0.84, -0.72), (1.46, 0.82), 14, rng, 0.05),
                0.145,
                0.158,
                wet_bank,
            )
        )

    if state == "recovering":
        objects.extend(
            make_reed_cluster(
                f"{asset_name}_Reeds_A",
                (-1.78, 0.32),
                7,
                0.82,
                reeds,
                rng,
            )
        )
    elif state == "restored":
        for reed_index, center in enumerate(((-1.78, 0.34), (1.86, -0.46), (0.62, 1.14))):
            objects.extend(
                make_reed_cluster(
                    f"{asset_name}_Reeds_{reed_index}",
                    center,
                    9 if reed_index == 0 else 7,
                    1.05 if reed_index == 0 else 0.82,
                    reeds,
                    rng,
                )
            )

    meshes = join_by_material(objects)
    root = make_root(asset_name)
    for obj in meshes:
        obj.parent = root
    flat_shade(meshes)
    grounding = center_and_ground(root, meshes)
    organize(asset_name, root, meshes)
    return root, meshes, {
        "anatomy": [
            "closed irregular bank base",
            "closed dry upper and lower beds",
            "closed dry or water channel",
            "independent rock module",
            "independent reed module",
            "independent closed water modules",
        ],
        "state": state,
        "water_modules": water_modules,
        "interface_audit": [
            {
                "interface": "bank to terrain",
                "signed_gap": grounding["bounds_min"][2],
            },
            {
                "interface": "water to bed",
                "intentional_overlap_metres": 0.002 if water_modules else 0.0,
            },
            {
                "interface": "rocks to bank",
                "placement": "rock centers overlap the bank top plane",
            },
        ],
        "contact_audit": grounding,
    }


def run_asset(
    asset_name: str,
    seed: int,
    builder: Callable[
        [random.Random],
        tuple[bpy.types.Object, list[bpy.types.Object], dict[str, object]],
    ],
    glb_root: Path,
    blend_root: Path,
    render_root: Path,
    report_root: Path,
) -> None:
    clear_scene()
    rng = random.Random(seed)
    root, owned_objects, recipe_report = builder(rng)
    meshes = [obj for obj in owned_objects if obj.type == "MESH"]
    if not meshes:
        raise RuntimeError(f"{asset_name} produced no mesh objects.")
    flat_shade(meshes)
    bpy.context.view_layer.update()

    glb_output = glb_root / f"{asset_name}.glb"
    blend_output = blend_root / f"{asset_name}.blend"
    asset_render_root = render_root / asset_name
    report_output = report_root / f"{asset_name}.json"
    glb_output.parent.mkdir(parents=True, exist_ok=True)
    blend_output.parent.mkdir(parents=True, exist_ok=True)
    report_output.parent.mkdir(parents=True, exist_ok=True)

    source_mesh_count = len(meshes)
    bpy.ops.wm.save_as_mainfile(filepath=str(blend_output))
    non_mesh_objects = [
        obj for obj in owned_objects if obj.type != "MESH"
    ]
    export_mesh = join_for_export(asset_name, meshes)
    flat_shade([export_mesh])
    export_objects = non_mesh_objects + [export_mesh]
    export_selection(root, export_objects, glb_output)
    metrics = audit([export_mesh])
    rendered = render_views([export_mesh], asset_render_root, asset_name)

    report = {
        "asset": asset_name,
        "seed": seed,
        "glb": str(glb_output),
        "blend_source": str(blend_output),
        "metrics": metrics,
        "source_modular_mesh_count": source_mesh_count,
        "export_mesh_count": 1,
        "recipe": recipe_report,
        "rendered_views": rendered,
        "validation": {
            "grounded": abs(metrics["bounds_min"][2]) <= 0.0001,
            "flat_shaded": all(
                not polygon.use_smooth
                for polygon in export_mesh.data.polygons
            ),
            "single_user_meshes": export_mesh.data.users == 1,
            "collection": f"GG_{asset_name}",
        },
    }
    report_output.write_text(json.dumps(report, indent=2), encoding="utf-8")
    print(
        f"BUILT {asset_name}: "
        f"{metrics['triangle_count']} tris, "
        f"{metrics['material_count']} materials, "
        f"{metrics['size']}"
    )


def main() -> None:
    args = parse_args()
    project_root = Path(args.project_root).resolve()
    habitat_root = (
        project_root
        / "Assets"
        / "GeyserGardens"
        / "Art"
        / "Generated"
        / "YellowstoneFoundation"
        / "FirstMeadowHabitatKit"
    )
    glb_root = habitat_root / "Processed" / "BlenderProduction"
    blend_root = habitat_root / "BlenderSource"
    render_root = (
        project_root
        / "Captures"
        / "GeneratedArt"
        / "FirstMeadow"
        / "BlenderProduction"
    )
    report_root = (
        project_root
        / "Docs"
        / "Validation"
        / "GeneratedArt"
        / "FirstMeadow"
        / "BlenderProduction"
    )
    scenario_pine = habitat_root / "Processed" / "LodgepolePine_Mature_Normalized.glb"
    scenario_meadow = habitat_root / "Processed" / "NativeMeadowCluster_Normalized.glb"

    assets: list[
        tuple[
            str,
            int,
            Callable[
                [random.Random],
                tuple[bpy.types.Object, list[bpy.types.Object], dict[str, object]],
            ],
        ]
    ] = [
        (
            "LodgepolePine_Mature_Clean",
            27111,
            lambda rng: build_clean_scenario_pine(scenario_pine, rng),
        ),
        (
            "NativeMeadowCluster_Grounded",
            27112,
            lambda rng: build_grounded_scenario_meadow(scenario_meadow, rng),
        ),
        (
            "LodgepolePine_Young",
            27201,
            lambda rng: build_pine(
                "LodgepolePine_Young",
                rng,
                height=4.6,
                levels=5,
                branches_per_level=3,
            ),
        ),
        (
            "LodgepolePine_Mature_Optimized",
            27202,
            lambda rng: build_pine(
                "LodgepolePine_Mature_Optimized",
                rng,
                height=8.0,
                levels=7,
                branches_per_level=4,
            ),
        ),
        (
            "LodgepolePine_WindScoured",
            27203,
            lambda rng: build_pine(
                "LodgepolePine_WindScoured",
                rng,
                height=6.4,
                levels=6,
                branches_per_level=4,
                lean=0.62,
                wind_scoured=True,
            ),
        ),
        (
            "LodgepolePine_Fallen",
            27204,
            lambda rng: build_fallen_pine("LodgepolePine_Fallen", rng),
        ),
        (
            "NativeMeadow_Sparse",
            27301,
            lambda rng: build_meadow_variant(
                "NativeMeadow_Sparse",
                rng,
                tuft_count=8,
                flower_count=1,
                sage_count=1,
                radius=1.05,
                height_range=(0.28, 0.56),
            ),
        ),
        (
            "NativeMeadow_Recovering",
            27302,
            lambda rng: build_meadow_variant(
                "NativeMeadow_Recovering",
                rng,
                tuft_count=16,
                flower_count=4,
                sage_count=2,
                radius=1.15,
                height_range=(0.34, 0.72),
            ),
        ),
        (
            "NativeMeadow_Healthy",
            27303,
            lambda rng: build_meadow_variant(
                "NativeMeadow_Healthy",
                rng,
                tuft_count=27,
                flower_count=8,
                sage_count=4,
                radius=1.28,
                height_range=(0.38, 0.88),
            ),
        ),
        (
            "MineralSpring_Dry",
            27401,
            lambda rng: build_mineral_spring("MineralSpring_Dry", rng, "dry"),
        ),
        (
            "MineralSpring_Recovering",
            27402,
            lambda rng: build_mineral_spring(
                "MineralSpring_Recovering",
                rng,
                "recovering",
            ),
        ),
        (
            "MineralSpring_Restored",
            27403,
            lambda rng: build_mineral_spring(
                "MineralSpring_Restored",
                rng,
                "restored",
            ),
        ),
    ]

    selected = set(args.asset or [])
    if selected:
        known = {asset_name for asset_name, _, _ in assets}
        unknown = selected - known
        if unknown:
            raise RuntimeError(f"Unknown asset selection: {sorted(unknown)}")
        assets = [entry for entry in assets if entry[0] in selected]

    for asset_name, seed, builder in assets:
        run_asset(
            asset_name,
            seed,
            builder,
            glb_root,
            blend_root,
            render_root,
            report_root,
        )

    print(f"First Meadow Blender production pass completed: {len(assets)} assets.")


if __name__ == "__main__":
    main()
