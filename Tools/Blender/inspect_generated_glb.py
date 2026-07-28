"""Normalize and visually audit a generated GLB with Blender.

Run with Blender:

    blender --background --python-exit-code 1 \
        --python inspect_generated_glb.py -- \
        --source <asset.glb> --output <normalized.glb> \
        --report <report.json> --renders <render-folder> \
        --target-height 8

The raw source is never modified. The normalized copy is centered on X/Y,
grounded at Z=0, scaled to the requested real-world height, flat shaded, and
rendered from an isometric view plus the six orthographic sides.
"""

from __future__ import annotations

import argparse
import json
import math
import sys
from pathlib import Path

import bpy
from mathutils import Vector


def parse_args() -> argparse.Namespace:
    arguments = sys.argv[sys.argv.index("--") + 1 :] if "--" in sys.argv else []
    parser = argparse.ArgumentParser()
    parser.add_argument("--source", required=True)
    parser.add_argument("--output", required=True)
    parser.add_argument("--report", required=True)
    parser.add_argument("--renders", required=True)
    parser.add_argument("--target-height", required=True, type=float)
    return parser.parse_args(arguments)


def clear_scene() -> None:
    bpy.ops.object.select_all(action="SELECT")
    bpy.ops.object.delete(use_global=False)
    for datablocks in (
        bpy.data.meshes,
        bpy.data.curves,
        bpy.data.materials,
        bpy.data.cameras,
        bpy.data.lights,
    ):
        for datablock in list(datablocks):
            if datablock.users == 0:
                datablocks.remove(datablock)


def mesh_objects() -> list[bpy.types.Object]:
    return [obj for obj in bpy.context.scene.objects if obj.type == "MESH"]


def world_bounds(objects: list[bpy.types.Object]) -> tuple[Vector, Vector]:
    corners = [
        obj.matrix_world @ Vector(corner)
        for obj in objects
        for corner in obj.bound_box
    ]
    minimum = Vector(
        (
            min(point.x for point in corners),
            min(point.y for point in corners),
            min(point.z for point in corners),
        )
    )
    maximum = Vector(
        (
            max(point.x for point in corners),
            max(point.y for point in corners),
            max(point.z for point in corners),
        )
    )
    return minimum, maximum


def create_root(imported: list[bpy.types.Object]) -> bpy.types.Object:
    root = bpy.data.objects.new("GG_AssetRoot", None)
    bpy.context.scene.collection.objects.link(root)
    imported_set = set(imported)
    for obj in imported:
        if obj.parent not in imported_set:
            obj.parent = root
    return root


def normalize(
    root: bpy.types.Object,
    meshes: list[bpy.types.Object],
    target_height: float,
) -> dict[str, list[float] | float]:
    minimum, maximum = world_bounds(meshes)
    size = maximum - minimum
    if size.z <= 0:
        raise RuntimeError("Imported mesh has no measurable height.")

    scale = target_height / size.z
    root.scale = (scale, scale, scale)
    bpy.context.view_layer.update()

    minimum, maximum = world_bounds(meshes)
    center = (minimum + maximum) * 0.5
    root.location += Vector((-center.x, -center.y, -minimum.z))
    bpy.context.view_layer.update()

    normalized_minimum, normalized_maximum = world_bounds(meshes)
    normalized_size = normalized_maximum - normalized_minimum
    return {
        "scale_factor": scale,
        "bounds_min": list(normalized_minimum),
        "bounds_max": list(normalized_maximum),
        "size_metres": list(normalized_size),
    }


def look_at(camera: bpy.types.Object, target: Vector) -> None:
    camera.rotation_euler = (target - camera.location).to_track_quat("-Z", "Y").to_euler()


def add_area_light(name: str, location: tuple[float, float, float], energy: float) -> None:
    data = bpy.data.lights.new(name, type="AREA")
    data.energy = energy
    data.shape = "DISK"
    data.size = 7.0
    light = bpy.data.objects.new(name, data)
    bpy.context.scene.collection.objects.link(light)
    light.location = location
    look_at(light, Vector((0.0, 0.0, 1.0)))


def render_views(
    meshes: list[bpy.types.Object],
    render_folder: Path,
    asset_name: str,
) -> list[str]:
    render_folder.mkdir(parents=True, exist_ok=True)
    minimum, maximum = world_bounds(meshes)
    size = maximum - minimum
    center = (minimum + maximum) * 0.5
    radius = max(size) * 1.8

    camera_data = bpy.data.cameras.new("AuditCamera")
    camera_data.type = "ORTHO"
    camera_data.ortho_scale = max(size.x, size.y, size.z) * 1.25
    camera = bpy.data.objects.new("AuditCamera", camera_data)
    bpy.context.scene.collection.objects.link(camera)
    bpy.context.scene.camera = camera

    add_area_light("Key", (radius, -radius, radius * 1.4), 1200.0)
    add_area_light("Fill", (-radius, -radius * 0.4, radius), 700.0)
    add_area_light("Rim", (0.0, radius, radius * 1.2), 900.0)

    scene = bpy.context.scene
    scene.render.engine = "BLENDER_EEVEE"
    scene.render.resolution_x = 640
    scene.render.resolution_y = 640
    scene.render.resolution_percentage = 100
    scene.render.image_settings.file_format = "PNG"
    scene.render.film_transparent = False
    scene.world.color = (0.055, 0.055, 0.055)

    directions = {
        "iso": Vector((1.4, -1.6, 1.15)),
        "front": Vector((0.0, -1.0, 0.0)),
        "back": Vector((0.0, 1.0, 0.0)),
        "left": Vector((-1.0, 0.0, 0.0)),
        "right": Vector((1.0, 0.0, 0.0)),
        "top": Vector((0.0, 0.0, 1.0)),
        "bottom": Vector((0.0, 0.0, -1.0)),
    }

    rendered: list[str] = []
    for view_name, direction in directions.items():
        camera.location = center + direction.normalized() * radius
        look_at(camera, center)
        output = render_folder / f"{asset_name}_{view_name}.png"
        scene.render.filepath = str(output)
        bpy.ops.render.render(write_still=True)
        rendered.append(str(output))
    return rendered


def audit(meshes: list[bpy.types.Object]) -> dict[str, object]:
    for obj in meshes:
        obj.data.calc_loop_triangles()
    minimum, maximum = world_bounds(meshes)
    materials = sorted(
        {
            slot.material.name
            for obj in meshes
            for slot in obj.material_slots
            if slot.material is not None
        }
    )
    return {
        "mesh_count": len(meshes),
        "vertex_count": sum(len(obj.data.vertices) for obj in meshes),
        "triangle_count": sum(len(obj.data.loop_triangles) for obj in meshes),
        "polygon_count": sum(len(obj.data.polygons) for obj in meshes),
        "material_count": len(materials),
        "materials": materials,
        "bounds_min": list(minimum),
        "bounds_max": list(maximum),
        "size": list(maximum - minimum),
        "objects": [
            {
                "name": obj.name,
                "vertices": len(obj.data.vertices),
                "polygons": len(obj.data.polygons),
                "material_slots": len(obj.material_slots),
            }
            for obj in meshes
        ],
    }


def main() -> None:
    args = parse_args()
    source = Path(args.source).resolve()
    output = Path(args.output).resolve()
    report = Path(args.report).resolve()
    renders = Path(args.renders).resolve()
    output.parent.mkdir(parents=True, exist_ok=True)
    report.parent.mkdir(parents=True, exist_ok=True)

    clear_scene()
    bpy.ops.import_scene.gltf(filepath=str(source))
    imported = list(bpy.context.scene.objects)
    meshes = mesh_objects()
    if not meshes:
        raise RuntimeError(f"No mesh objects imported from {source}")

    before = audit(meshes)
    root = create_root(imported)
    normalization = normalize(root, meshes, args.target_height)

    for obj in meshes:
        for polygon in obj.data.polygons:
            polygon.use_smooth = False

    bpy.context.view_layer.objects.active = root
    bpy.ops.object.select_all(action="DESELECT")
    root.select_set(True)
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    bpy.context.view_layer.update()

    after = audit(meshes)
    rendered = render_views(meshes, renders, output.stem)

    bpy.ops.object.select_all(action="DESELECT")
    root.select_set(True)
    for obj in imported:
        obj.select_set(True)
    bpy.ops.export_scene.gltf(
        filepath=str(output),
        export_format="GLB",
        export_apply=True,
        use_selection=True,
    )

    report.write_text(
        json.dumps(
            {
                "source": str(source),
                "normalized_output": str(output),
                "target_height_metres": args.target_height,
                "before": before,
                "normalization": normalization,
                "after": after,
                "rendered_views": rendered,
            },
            indent=2,
        ),
        encoding="utf-8",
    )
    print(f"Normalized {source.name} -> {output.name}")
    print(json.dumps(after, indent=2))


if __name__ == "__main__":
    main()
