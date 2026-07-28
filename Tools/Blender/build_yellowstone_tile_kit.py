"""Build the first continuous-map Yellowstone tile-dressing kit.

The recipe exports dressing only: no hex slab, side wall, or terrain base.
Horizontal authoring is Blender X/Y and vertical is Z. All assets fit inside
the 8.5 m Unity hex radius and are centered/grounded before GLB export.

Run with Blender 5.1:

    blender --background --python-exit-code 1 \
        --python Tools/Blender/build_yellowstone_tile_kit.py -- \
        --project-root <Unity project root>
"""

from __future__ import annotations

import argparse
import math
import random
import sys
from pathlib import Path
from typing import Callable

import bpy
from mathutils import Vector


SCRIPT_DIR = Path(__file__).resolve().parent
if str(SCRIPT_DIR) not in sys.path:
    sys.path.insert(0, str(SCRIPT_DIR))

from build_first_meadow_asset_kit import (
    center_and_ground,
    flat_shade,
    join_by_material,
    make_blade,
    make_closed_prism,
    make_rock,
    make_root,
    make_segment,
    material,
    organize,
    run_asset,
)


AssetResult = tuple[bpy.types.Object, list[bpy.types.Object], dict[str, object]]
AssetBuilder = Callable[[random.Random], AssetResult]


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


def box(
    name: str,
    location: tuple[float, float, float],
    size: tuple[float, float, float],
    value: bpy.types.Material,
    rotation: tuple[float, float, float] = (0.0, 0.0, 0.0),
) -> bpy.types.Object:
    bpy.ops.mesh.primitive_cube_add(size=1.0, location=location, rotation=rotation)
    obj = bpy.context.object
    obj.name = name
    obj.dimensions = size
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    obj.data.materials.append(value)
    return obj


def cone(
    name: str,
    location: tuple[float, float, float],
    radius_bottom: float,
    radius_top: float,
    height: float,
    value: bpy.types.Material,
    vertices: int = 7,
) -> bpy.types.Object:
    bpy.ops.mesh.primitive_cone_add(
        vertices=vertices,
        radius1=radius_bottom,
        radius2=radius_top,
        depth=height,
        end_fill_type="NGON",
        location=location,
    )
    obj = bpy.context.object
    obj.name = name
    obj.data.materials.append(value)
    return obj


def finish(
    asset_name: str,
    objects: list[bpy.types.Object],
    story: str,
    features: list[str],
) -> AssetResult:
    meshes = join_by_material(objects)
    root = make_root(asset_name)
    for obj in meshes:
        obj.parent = root
    flat_shade(meshes)
    grounding = center_and_ground(root, meshes)
    organize(asset_name, root, meshes)
    size = grounding["size"]
    radius = math.sqrt((size[0] * 0.5) ** 2 + (size[1] * 0.5) ** 2)
    if radius > 7.45:
        raise RuntimeError(
            f"{asset_name} exceeds the safe dressing radius: {radius:.3f} m"
        )
    return root, meshes, {
        "land_story": story,
        "features": features,
        "tile_contract": {
            "unity_hex_radius_metres": 8.5,
            "maximum_dressing_radius_metres": 7.45,
            "measured_dressing_radius_metres": round(radius, 4),
            "terrain_slab_included": False,
            "grounded": True,
        },
        "contact_audit": grounding,
    }


def grass_cluster(
    prefix: str,
    center: tuple[float, float],
    radius: float,
    count: int,
    rng: random.Random,
    dark: bpy.types.Material,
    light: bpy.types.Material,
) -> list[bpy.types.Object]:
    result: list[bpy.types.Object] = []
    for index in range(count):
        angle = rng.random() * math.tau
        distance = radius * math.sqrt(rng.random())
        location = (
            center[0] + math.cos(angle) * distance,
            center[1] + math.sin(angle) * distance,
            0.0,
        )
        result.append(
            make_blade(
                f"{prefix}_Blade_{index:02d}",
                location,
                rng.uniform(0.35, 0.92),
                rng.uniform(0.07, 0.13),
                (rng.uniform(-0.14, 0.14), rng.uniform(-0.11, 0.11)),
                rng.random() * math.tau,
                light if index % 5 == 0 else dark,
            )
        )
    return result


def add_pine(
    objects: list[bpy.types.Object],
    prefix: str,
    location: tuple[float, float],
    height: float,
    rng: random.Random,
    bark: bpy.types.Material,
    needles: bpy.types.Material,
    needles_light: bpy.types.Material,
) -> None:
    x, y = location
    objects.append(
        cone(
            f"{prefix}_Trunk",
            (x, y, height * 0.36),
            height * 0.07,
            height * 0.035,
            height * 0.72,
            bark,
            vertices=7,
        )
    )
    for level in range(4):
        t = level / 3.0
        crown_height = height * (0.42 + t * 0.18)
        z = height * (0.40 + t * 0.17)
        radius = height * (0.24 - t * 0.045)
        objects.append(
            cone(
                f"{prefix}_Crown_{level}",
                (
                    x + rng.uniform(-0.08, 0.08),
                    y + rng.uniform(-0.08, 0.08),
                    z,
                ),
                radius,
                radius * 0.08,
                crown_height,
                needles_light if level == 3 else needles,
                vertices=8,
            )
        )


def add_shrubs(
    objects: list[bpy.types.Object],
    points: list[tuple[float, float]],
    rng: random.Random,
    value: bpy.types.Material,
    prefix: str,
) -> None:
    for index, (x, y) in enumerate(points):
        objects.append(
            make_rock(
                f"{prefix}_{index:02d}",
                (x, y, 0.28),
                (
                    rng.uniform(0.45, 0.78),
                    rng.uniform(0.38, 0.67),
                    rng.uniform(0.24, 0.48),
                ),
                value,
                rng,
                subdivisions=1,
            )
        )


def add_stepping_path(
    objects: list[bpy.types.Object],
    points: list[tuple[float, float]],
    value: bpy.types.Material,
    prefix: str,
) -> None:
    for index, (x, y) in enumerate(points):
        rotation = (0.0, 0.0, (index % 3 - 1) * 0.13)
        objects.append(
            box(
                f"{prefix}_{index:02d}",
                (x, y, 0.08),
                (1.25, 0.88, 0.16),
                value,
                rotation,
            )
        )


def build_meadow(rng: random.Random) -> AssetResult:
    grass = material("GG_Tile_Grass", (0.30, 0.45, 0.17))
    grass_light = material("GG_Tile_GrassLight", (0.52, 0.60, 0.25))
    sage = material("GG_Tile_Sage", (0.42, 0.53, 0.39))
    flower = material("GG_Tile_Flower", (0.91, 0.69, 0.18))
    stone = material("GG_Tile_Stone", (0.46, 0.43, 0.35))
    deadwood = material("GG_Tile_Deadwood", (0.31, 0.22, 0.13))
    objects: list[bpy.types.Object] = []
    clusters = [(-3.9, -1.3, 1.25, 14), (-0.6, 2.8, 1.5, 18), (3.4, 0.8, 1.6, 20)]
    for index, (x, y, radius, count) in enumerate(clusters):
        objects.extend(
            grass_cluster(
                f"Meadow_{index}",
                (x, y),
                radius,
                count,
                rng,
                grass,
                grass_light,
            )
        )
    add_shrubs(
        objects,
        [(-4.4, 2.5), (0.2, -2.9), (4.2, -2.1), (2.0, 3.8)],
        rng,
        sage,
        "Sage",
    )
    for index, (x, y) in enumerate([(-2.2, 1.8), (1.2, 2.5), (3.6, 1.6), (-0.4, -3.5)]):
        objects.append(
            cone(
                f"Flower_{index}",
                (x, y, 0.48),
                0.16,
                0.02,
                0.28,
                flower,
                vertices=6,
            )
        )
    objects.append(
        make_segment(
            "Weathered_Log",
            Vector((-1.6, -1.5, 0.25)),
            Vector((1.2, -1.0, 0.22)),
            0.24,
            0.16,
            deadwood,
            sides=7,
        )
    )
    for index, point in enumerate([(-5.1, -0.2), (4.9, 2.8), (2.8, -3.5)]):
        objects.append(
            make_rock(
                f"Meadow_Rock_{index}",
                (point[0], point[1], 0.22),
                (0.55, 0.42, 0.31),
                stone,
                rng,
                subdivisions=1,
            )
        )
    return finish(
        "Tile_MeadowNatural",
        objects,
        "Open sage meadow with forage pockets, flowers, stone, and deadwood.",
        ["three forage clusters", "four sage shrubs", "weathered log", "three rocks"],
    )


def build_pine_grove(rng: random.Random) -> AssetResult:
    bark = material("GG_Tile_Bark", (0.27, 0.17, 0.09))
    needles = material("GG_Tile_Pine", (0.20, 0.33, 0.14))
    needles_light = material("GG_Tile_PineLight", (0.34, 0.45, 0.19))
    understory = material("GG_Tile_Understory", (0.39, 0.48, 0.23))
    stone = material("GG_Tile_Stone", (0.46, 0.43, 0.35))
    objects: list[bpy.types.Object] = []
    trees = [(-3.8, 2.1, 5.8), (-0.8, 3.8, 4.7), (2.8, 2.0, 6.4), (3.9, -2.2, 5.1), (-2.0, -2.8, 4.3)]
    for index, (x, y, height) in enumerate(trees):
        add_pine(
            objects,
            f"Pine_{index}",
            (x, y),
            height,
            rng,
            bark,
            needles,
            needles_light,
        )
    add_shrubs(
        objects,
        [(-4.2, -0.8), (-0.2, 0.3), (2.0, -3.8), (4.6, 0.2), (0.8, 4.8)],
        rng,
        understory,
        "Understory",
    )
    for index, point in enumerate([(-4.7, -3.1), (1.6, 1.0), (4.8, 3.1)]):
        objects.append(
            make_rock(
                f"Forest_Rock_{index}",
                (point[0], point[1], 0.30),
                (0.75, 0.55, 0.45),
                stone,
                rng,
                subdivisions=1,
            )
        )
    return finish(
        "Tile_PineGroveNatural",
        objects,
        "An airy lodgepole grove with readable trunks and a walkable understory.",
        ["five varied pines", "five understory shrubs", "three glacial stones"],
    )


def build_thermal(rng: random.Random) -> AssetResult:
    mineral = material("GG_Tile_Mineral", (0.80, 0.68, 0.43))
    mineral_light = material("GG_Tile_MineralLight", (0.91, 0.82, 0.60))
    water = material("GG_Tile_ThermalWater", (0.19, 0.68, 0.72), roughness=0.38)
    stone = material("GG_Tile_ThermalStone", (0.52, 0.48, 0.41))
    reed = material("GG_Tile_Reed", (0.43, 0.49, 0.19))
    objects: list[bpy.types.Object] = []
    bank_points = [
        (math.cos(i * math.tau / 12.0) * (5.3 + rng.uniform(-0.35, 0.35)),
         math.sin(i * math.tau / 12.0) * (3.8 + rng.uniform(-0.28, 0.28)))
        for i in range(12)
    ]
    water_points = [(x * 0.78, y * 0.74) for x, y in bank_points]
    objects.append(make_closed_prism("Mineral_Bank", bank_points, 0.0, 0.20, mineral))
    objects.append(make_closed_prism("Mineral_Rim", [(x * 0.90, y * 0.87) for x, y in bank_points], 0.19, 0.30, mineral_light))
    objects.append(make_closed_prism("Thermal_Water", water_points, 0.295, 0.34, water))
    for index in range(12):
        angle = index * math.tau / 12.0 + rng.uniform(-0.10, 0.10)
        radius = rng.uniform(4.4, 5.8)
        objects.append(
            make_rock(
                f"Thermal_Rock_{index}",
                (math.cos(angle) * radius, math.sin(angle) * radius * 0.72, 0.28),
                (rng.uniform(0.38, 0.72), rng.uniform(0.32, 0.58), rng.uniform(0.28, 0.52)),
                stone,
                rng,
                subdivisions=1,
            )
        )
    for index, (x, y) in enumerate([(-4.8, 2.5), (-5.2, 1.6), (4.6, -1.8), (5.0, -2.6)]):
        objects.append(
            cone(
                f"Thermal_Reed_{index}",
                (x, y, 0.42),
                0.16,
                0.02,
                0.65,
                reed,
                vertices=5,
            )
        )
    return finish(
        "Tile_ThermalNatural",
        objects,
        "A bright mineral spring with a broken stone rim and restrained wetland growth.",
        ["irregular mineral bank", "turquoise pool", "twelve rim stones", "four reed clumps"],
    )


def build_station(rng: random.Random) -> AssetResult:
    wood = material("GG_Tile_Wood", (0.35, 0.22, 0.12))
    wood_light = material("GG_Tile_WoodLight", (0.57, 0.39, 0.20))
    roof = material("GG_Tile_Roof", (0.23, 0.27, 0.22))
    metal = material("GG_Tile_Metal", (0.27, 0.36, 0.38))
    glass = material("GG_Tile_Solar", (0.16, 0.39, 0.48), roughness=0.42)
    path = material("GG_Tile_Path", (0.58, 0.47, 0.31))
    grass = material("GG_Tile_Grass", (0.30, 0.45, 0.17))
    grass_light = material("GG_Tile_GrassLight", (0.52, 0.60, 0.25))
    objects: list[bpy.types.Object] = []
    objects.append(box("Station_Cabin", (0.3, 0.6, 1.35), (5.2, 3.8, 2.7), wood))
    objects.append(box("Station_Roof_A", (0.3, -0.45, 3.15), (5.9, 2.5, 0.28), roof, (0.32, 0.0, 0.0)))
    objects.append(box("Station_Roof_B", (0.3, 1.65, 3.15), (5.9, 2.5, 0.28), roof, (-0.32, 0.0, 0.0)))
    objects.append(box("Station_Door", (0.3, -1.34, 1.18), (1.05, 0.15, 2.2), wood_light))
    for side in (-1.0, 1.0):
        objects.append(box(f"Station_Window_{side}", (side * 1.55, -1.35, 1.65), (0.95, 0.12, 0.72), metal))
    objects.append(box("Solar_Post", (-3.3, 2.7, 1.2), (0.24, 0.24, 2.4), metal))
    objects.append(box("Solar_Panel", (-3.3, 2.65, 2.65), (2.2, 1.4, 0.14), glass, (0.18, 0.0, -0.10)))
    objects.append(box("Field_Table", (3.9, 1.7, 0.78), (2.1, 1.0, 0.18), wood_light))
    for x in (3.2, 4.6):
        objects.append(box(f"Table_Leg_{x}", (x, 1.7, 0.40), (0.18, 0.18, 0.8), wood))
    add_stepping_path(objects, [(0.2, -4.9), (0.2, -3.8), (0.25, -2.7), (0.3, -1.8)], path, "Station_Path")
    objects.extend(grass_cluster("Station_Native_1", (-4.2, -1.5), 1.0, 11, rng, grass, grass_light))
    objects.extend(grass_cluster("Station_Native_2", (4.3, -2.7), 1.1, 12, rng, grass, grass_light))
    return finish(
        "Tile_RangerFieldStation",
        objects,
        "A compact off-grid ranger field station that leaves most of the meadow intact.",
        ["timber cabin", "pitched dark roof", "solar panel", "field table", "native verge"],
    )


def build_trailhead(rng: random.Random) -> AssetResult:
    wood = material("GG_Tile_Wood", (0.35, 0.22, 0.12))
    wood_light = material("GG_Tile_WoodLight", (0.57, 0.39, 0.20))
    path = material("GG_Tile_Path", (0.58, 0.47, 0.31))
    screen = material("GG_Tile_Screen", (0.24, 0.31, 0.20))
    bark = material("GG_Tile_Bark", (0.27, 0.17, 0.09))
    needles = material("GG_Tile_Pine", (0.20, 0.33, 0.14))
    needles_light = material("GG_Tile_PineLight", (0.34, 0.45, 0.19))
    objects: list[bpy.types.Object] = []
    for index in range(8):
        x = -5.3 + index * 1.45
        y = -2.6 + math.sin(index * 0.55) * 0.65
        objects.append(box(f"Boardwalk_{index}", (x, y, 0.16), (1.55, 1.25, 0.22), path, (0.0, 0.0, math.cos(index * 0.55) * 0.10)))
    for index in range(5):
        x = -1.6 + index * 1.25
        y = 0.2 + index * 0.23
        objects.append(box(f"Screen_Post_{index}", (x, y, 1.25), (0.18, 0.18, 2.5), wood))
        if index < 4:
            objects.append(box(f"Screen_Panel_{index}", (x + 0.62, y + 0.12, 1.25), (1.05, 0.12, 1.75), screen, (0.0, 0.0, -0.18)))
    objects.append(box("Trailhead_Sign_Post", (-4.7, -0.6, 1.0), (0.22, 0.22, 2.0), wood))
    objects.append(box("Trailhead_Sign", (-4.7, -0.55, 1.85), (1.7, 0.18, 0.8), wood_light))
    for index, data in enumerate([(-4.0, 2.8, 4.7), (4.3, 2.5, 5.3), (4.6, -1.8, 4.1)]):
        add_pine(objects, f"Trailhead_Pine_{index}", (data[0], data[1]), data[2], rng, bark, needles, needles_light)
    return finish(
        "Tile_ScreenedTrailhead",
        objects,
        "A screened forest trailhead that guides people without dominating habitat.",
        ["curved timber walk", "wildlife screen", "trail sign", "three framing pines"],
    )


def build_viewing_shelter(rng: random.Random) -> AssetResult:
    wood = material("GG_Tile_Wood", (0.35, 0.22, 0.12))
    wood_light = material("GG_Tile_WoodLight", (0.57, 0.39, 0.20))
    roof = material("GG_Tile_Roof", (0.23, 0.27, 0.22))
    path = material("GG_Tile_Path", (0.58, 0.47, 0.31))
    grass = material("GG_Tile_Grass", (0.30, 0.45, 0.17))
    grass_light = material("GG_Tile_GrassLight", (0.52, 0.60, 0.25))
    sage = material("GG_Tile_Sage", (0.42, 0.53, 0.39))
    objects: list[bpy.types.Object] = []
    for x in (-2.4, 2.4):
        for y in (-1.2, 1.2):
            objects.append(box(f"Shelter_Post_{x}_{y}", (x, y, 1.4), (0.24, 0.24, 2.8), wood))
    objects.append(box("Shelter_Roof", (0.0, 0.0, 3.05), (5.8, 3.5, 0.32), roof, (0.0, 0.08, 0.0)))
    objects.append(box("Shelter_Back", (0.0, 1.32, 1.55), (5.1, 0.20, 1.9), wood_light))
    objects.append(box("Shelter_View_Rail", (0.0, -1.30, 1.05), (4.9, 0.18, 0.28), wood))
    objects.append(box("Shelter_Bench", (0.0, 0.35, 0.62), (4.0, 0.65, 0.22), wood_light))
    for x in (-1.6, 1.6):
        objects.append(box(f"Shelter_Bench_Leg_{x}", (x, 0.35, 0.32), (0.18, 0.18, 0.62), wood))
    add_stepping_path(objects, [(0.0, -5.4), (0.0, -4.3), (0.0, -3.2), (0.0, -2.15)], path, "Shelter_Path")
    objects.extend(grass_cluster("Shelter_Meadow_1", (-4.1, 1.0), 1.15, 13, rng, grass, grass_light))
    objects.extend(grass_cluster("Shelter_Meadow_2", (4.0, -1.6), 1.1, 12, rng, grass, grass_light))
    add_shrubs(objects, [(-4.3, -2.5), (4.5, 2.6), (-2.8, 3.4)], rng, sage, "Shelter_Sage")
    return finish(
        "Tile_QuietViewingShelter",
        objects,
        "A low, open-sided viewing shelter embedded in meadow vegetation.",
        ["four-post shelter", "low dark roof", "bench and rail", "stepping path", "native meadow edge"],
    )


def main() -> None:
    args = parse_args()
    project_root = Path(args.project_root).resolve()
    kit_root = (
        project_root
        / "Assets"
        / "GeyserGardens"
        / "Art"
        / "Generated"
        / "YellowstoneTileKit"
    )
    glb_root = kit_root / "Processed" / "BlenderProduction"
    blend_root = kit_root / "BlenderSource"
    render_root = (
        project_root
        / "Captures"
        / "GeneratedArt"
        / "YellowstoneTileKit"
        / "BlenderProduction"
    )
    report_root = (
        project_root
        / "Docs"
        / "Validation"
        / "GeneratedArt"
        / "YellowstoneTileKit"
        / "BlenderProduction"
    )
    assets: list[tuple[str, int, AssetBuilder]] = [
        ("Tile_MeadowNatural", 30101, build_meadow),
        ("Tile_PineGroveNatural", 30102, build_pine_grove),
        ("Tile_ThermalNatural", 30103, build_thermal),
        ("Tile_RangerFieldStation", 30201, build_station),
        ("Tile_ScreenedTrailhead", 30202, build_trailhead),
        ("Tile_QuietViewingShelter", 30203, build_viewing_shelter),
    ]
    selected = set(args.asset or [])
    if selected:
        known = {name for name, _, _ in assets}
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
    print(f"Yellowstone tile production pass completed: {len(assets)} assets.")


if __name__ == "__main__":
    main()
