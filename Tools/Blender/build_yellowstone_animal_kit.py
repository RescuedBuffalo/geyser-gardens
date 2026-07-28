"""Build the durable Yellowstone low-poly wildlife source kit.

Run with:
  blender --background --python Tools/Blender/build_yellowstone_animal_kit.py

The Unity runtime uses a matching lightweight procedural kit today. These
authored GLBs and the .blend file are the refinement-ready source of truth for
future rigging, animation, LOD, and texture passes.
"""

from pathlib import Path
import math

import bpy
from mathutils import Vector


PROJECT_ROOT = Path(__file__).resolve().parents[2]
SOURCE_DIR = PROJECT_ROOT / "Assets" / "GeyserGardens" / "ArtSource" / "Wildlife"
EXPORT_DIR = SOURCE_DIR / "Exports"
PREVIEW_PATH = (
    PROJECT_ROOT
    / "Docs"
    / "Validation"
    / "GeneratedArt"
    / "AnimalKit_Blender_Preview.png"
)


def reset_scene():
    bpy.ops.object.select_all(action="SELECT")
    bpy.ops.object.delete(use_global=False)
    for collection in list(bpy.data.collections):
        if collection.name != "Collection":
            bpy.data.collections.remove(collection)


def material(name, color, roughness=0.88):
    mat = bpy.data.materials.new(name)
    mat.diffuse_color = (*color, 1.0)
    mat.use_nodes = True
    bsdf = mat.node_tree.nodes.get("Principled BSDF")
    bsdf.inputs["Base Color"].default_value = (*color, 1.0)
    bsdf.inputs["Roughness"].default_value = roughness
    return mat


MATS = {}


def build_materials():
    MATS.update(
        {
            "bison": material("Bison Umber", (0.18, 0.075, 0.035)),
            "wool": material("Dark Wool", (0.075, 0.035, 0.022)),
            "elk": material("Elk Tawny", (0.35, 0.16, 0.055)),
            "fox": material("Fox Red", (0.78, 0.16, 0.025)),
            "black": material("Basalt Black", (0.018, 0.022, 0.025)),
            "cream": material("Bone Cream", (0.74, 0.62, 0.42)),
            "white": material("Warm Feather", (0.75, 0.72, 0.61)),
            "goose": material("Goose Brown", (0.22, 0.18, 0.14)),
            "orange": material("Bill Orange", (0.95, 0.26, 0.025)),
            "ground": material("Sage Ground", (0.23, 0.31, 0.16)),
        }
    )


def attach(obj, parent, name, location, scale, mat, rotation=(0, 0, 0)):
    obj.name = name
    obj.parent = parent
    obj.location = location
    obj.scale = scale
    obj.rotation_euler = tuple(math.radians(value) for value in rotation)
    obj.data.materials.append(mat)
    for polygon in obj.data.polygons:
        polygon.use_smooth = False
    return obj


def ico(parent, name, location, scale, mat, subdivisions=1):
    bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=subdivisions, radius=1.0)
    return attach(
        bpy.context.object,
        parent,
        name,
        location,
        scale,
        mat,
    )


def cone(
    parent,
    name,
    location,
    scale,
    mat,
    rotation=(0, 0, 0),
    radius_top=0.0,
):
    bpy.ops.mesh.primitive_cone_add(
        vertices=6,
        radius1=1.0,
        radius2=radius_top,
        depth=2.0,
    )
    return attach(
        bpy.context.object,
        parent,
        name,
        location,
        scale,
        mat,
        rotation,
    )


def cube(parent, name, location, scale, mat, rotation=(0, 0, 0)):
    bpy.ops.mesh.primitive_cube_add(size=1.0)
    return attach(
        bpy.context.object,
        parent,
        name,
        location,
        scale,
        mat,
        rotation,
    )


def root(name, location):
    empty = bpy.data.objects.new(name, None)
    bpy.context.collection.objects.link(empty)
    empty.location = location
    return empty


def build_bison(location):
    animal = root("Bison_Adult", location)
    ico(animal, "Torso", (-0.2, 0, 1.1), (1.45, 0.68, 0.72), MATS["bison"], 2)
    ico(animal, "RearFlank", (-1.0, 0, 1.08), (0.82, 0.62, 0.64), MATS["bison"])
    ico(animal, "ShoulderHump", (0.58, 0, 1.55), (0.85, 0.73, 0.82), MATS["wool"], 2)
    ico(animal, "Forehead", (1.35, 0, 1.22), (0.54, 0.46, 0.48), MATS["wool"])
    ico(animal, "Muzzle", (1.83, 0, 1.04), (0.45, 0.34, 0.28), MATS["bison"])
    ico(animal, "Nose", (2.14, 0, 1.02), (0.16, 0.24, 0.14), MATS["black"])
    for side in (-1, 1):
        ico(animal, f"Eye_{side}", (1.65, side * 0.39, 1.34), (0.06,) * 3, MATS["black"])
        cone(
            animal,
            f"Horn_{side}",
            (1.42, side * 0.55, 1.62),
            (0.11, 0.11, 0.28),
            MATS["cream"],
            (side * 55, 0, side * 18),
        )
        cone(
            animal,
            f"Ear_{side}",
            (1.18, side * 0.48, 1.56),
            (0.15, 0.12, 0.28),
            MATS["bison"],
            (side * 38, 0, 0),
        )
    for index, x in enumerate((-0.85, 0.68)):
        for side in (-1, 1):
            cone(
                animal,
                f"Leg_{index}_{side}",
                (x, side * 0.42, 0.5),
                (0.15, 0.15, 0.42),
                MATS["wool"] if index else MATS["bison"],
                radius_top=0.55,
            )
            ico(
                animal,
                f"Hoof_{index}_{side}",
                (x + 0.06, side * 0.42, 0.12),
                (0.22, 0.18, 0.12),
                MATS["black"],
            )
    for tuft in range(5):
        y = (tuft - 2) * 0.13
        cone(
            animal,
            f"Beard_{tuft}",
            (1.55, y, 0.72 - abs(y) * 0.25),
            (0.12, 0.12, 0.3),
            MATS["wool"],
            (0, 180, 0),
        )
    return animal


def build_elk(location):
    animal = root("Elk_Adult", location)
    ico(animal, "Torso", (-0.2, 0, 1.1), (1.1, 0.44, 0.57), MATS["elk"], 2)
    cone(
        animal,
        "Neck",
        (0.64, 0, 1.65),
        (0.28, 0.28, 0.72),
        MATS["wool"],
        (0, -20, 0),
        0.62,
    )
    ico(animal, "Head", (1.04, 0, 2.18), (0.45, 0.28, 0.3), MATS["elk"])
    ico(animal, "Muzzle", (1.4, 0, 2.08), (0.28, 0.21, 0.18), MATS["cream"])
    for side in (-1, 1):
        ico(animal, f"Eye_{side}", (1.24, side * 0.22, 2.28), (0.05,) * 3, MATS["black"])
        cone(
            animal,
            f"Ear_{side}",
            (0.9, side * 0.26, 2.45),
            (0.11, 0.09, 0.27),
            MATS["elk"],
            (side * 35, 0, 0),
        )
        beam = cone(
            animal,
            f"AntlerBeam_{side}",
            (0.92, side * 0.16, 2.85),
            (0.045, 0.045, 0.55),
            MATS["cream"],
            (side * 8, 0, side * -16),
            0.25,
        )
        for tine in range(3):
            cone(
                animal,
                f"AntlerTine_{side}_{tine}",
                (0.9 + tine * 0.05, side * (0.22 + tine * 0.04), 2.67 + tine * 0.25),
                (0.03, 0.03, 0.26 - tine * 0.02),
                MATS["cream"],
                (side * 34, 0, side * -18),
            )
    for x in (-0.68, 0.58):
        for side in (-1, 1):
            cone(
                animal,
                f"Leg_{x}_{side}",
                (x, side * 0.24, 0.52),
                (0.08, 0.08, 0.48),
                MATS["black"],
                radius_top=0.52,
            )
    return animal


def build_fox(location):
    animal = root("RedFox_Adult", location)
    ico(animal, "Torso", (-0.15, 0, 0.62), (0.78, 0.3, 0.36), MATS["fox"], 2)
    ico(animal, "Chest", (0.42, 0, 0.69), (0.34, 0.32, 0.4), MATS["cream"])
    ico(animal, "Head", (0.82, 0, 0.88), (0.4, 0.31, 0.35), MATS["fox"])
    cone(animal, "Muzzle", (1.18, 0, 0.8), (0.18, 0.18, 0.34), MATS["cream"], (0, 90, 0), 0.35)
    ico(animal, "Nose", (1.47, 0, 0.8), (0.09,) * 3, MATS["black"])
    for side in (-1, 1):
        cone(animal, f"Ear_{side}", (0.65, side * 0.22, 1.24), (0.15, 0.13, 0.3), MATS["black"])
        ico(animal, f"Eye_{side}", (1.02, side * 0.25, 0.95), (0.05,) * 3, MATS["black"])
    for segment in range(4):
        ico(
            animal,
            f"Tail_{segment}",
            (-0.88 - segment * 0.34, 0, 0.68 + segment * 0.08),
            (0.38 - segment * 0.035, 0.24, 0.25),
            MATS["cream"] if segment == 3 else MATS["fox"],
        )
    for x in (-0.45, 0.4):
        for side in (-1, 1):
            cone(
                animal,
                f"Leg_{x}_{side}",
                (x, side * 0.18, 0.28),
                (0.065, 0.065, 0.25),
                MATS["black"],
                radius_top=0.5,
            )
    return animal


def build_goose(location):
    animal = root("CanadaGoose_Adult", location)
    ico(animal, "Body", (-0.1, 0, 0.5), (0.66, 0.38, 0.42), MATS["goose"], 2)
    ico(animal, "Breast", (0.34, 0, 0.48), (0.42, 0.36, 0.4), MATS["white"])
    cone(animal, "Neck", (0.52, 0, 0.9), (0.14, 0.14, 0.56), MATS["black"], (0, -22, 0), 0.62)
    ico(animal, "Head", (0.72, 0, 1.35), (0.26, 0.24, 0.25), MATS["black"])
    ico(animal, "Cheek", (0.82, -0.22, 1.34), (0.16, 0.06, 0.1), MATS["white"])
    cone(animal, "Bill", (1.0, 0, 1.31), (0.12, 0.12, 0.28), MATS["orange"], (0, 90, 0), 0.22)
    for side in (-1, 1):
        ico(animal, f"Wing_{side}", (-0.18, side * 0.34, 0.55), (0.54, 0.12, 0.32), MATS["goose"])
        cone(
            animal,
            f"Leg_{side}",
            (0.02, side * 0.16, 0.12),
            (0.045, 0.045, 0.22),
            MATS["orange"],
            radius_top=0.55,
        )
    return animal


def descendants(obj):
    found = [obj]
    for child in obj.children:
        found.extend(descendants(child))
    return found


def export_root(animal):
    bpy.ops.object.select_all(action="DESELECT")
    for obj in descendants(animal):
        obj.select_set(True)
    bpy.context.view_layer.objects.active = animal
    bpy.ops.export_scene.gltf(
        filepath=str(EXPORT_DIR / f"{animal.name}.glb"),
        export_format="GLB",
        use_selection=True,
        export_apply=True,
        export_materials="EXPORT",
        export_yup=True,
    )


def aim_camera(camera, target):
    direction = Vector(target) - camera.location
    camera.rotation_euler = direction.to_track_quat("-Z", "Y").to_euler()


def main():
    SOURCE_DIR.mkdir(parents=True, exist_ok=True)
    EXPORT_DIR.mkdir(parents=True, exist_ok=True)
    PREVIEW_PATH.parent.mkdir(parents=True, exist_ok=True)
    reset_scene()
    build_materials()

    animals = [
        build_bison((-4.4, 1.9, 0)),
        build_elk((2.6, 2.0, 0)),
        build_fox((-2.7, -2.5, 0)),
        build_goose((3.2, -2.4, 0)),
    ]

    bpy.ops.mesh.primitive_plane_add(size=24, location=(0, 0, -0.02))
    ground = bpy.context.object
    ground.name = "Preview Ground"
    ground.data.materials.append(MATS["ground"])

    bpy.ops.object.light_add(type="AREA", location=(-3, -4, 10))
    key = bpy.context.object
    key.name = "Soft Morning Key"
    key.data.energy = 1300
    key.data.shape = "DISK"
    key.data.size = 8
    bpy.ops.object.light_add(type="AREA", location=(7, 2, 5))
    fill = bpy.context.object
    fill.name = "Warm Fill"
    fill.data.energy = 650
    fill.data.size = 6

    bpy.ops.object.camera_add(location=(12, -19, 10))
    camera = bpy.context.object
    camera.name = "Animal Kit Preview Camera"
    aim_camera(camera, (0, 0, 1.2))
    camera.data.lens = 55
    bpy.context.scene.camera = camera
    scene = bpy.context.scene
    scene.render.engine = "BLENDER_EEVEE"
    scene.render.resolution_x = 1280
    scene.render.resolution_y = 720
    scene.render.resolution_percentage = 100
    scene.render.image_settings.file_format = "PNG"
    scene.render.filepath = str(PREVIEW_PATH)
    scene.world.color = (0.055, 0.075, 0.045)
    scene.view_settings.look = "AgX - Medium High Contrast"
    bpy.ops.wm.save_as_mainfile(filepath=str(SOURCE_DIR / "YellowstoneAnimalKit.blend"))
    for animal in animals:
        export_root(animal)
    bpy.ops.render.render(write_still=True)
    print(f"Saved Yellowstone animal kit to {SOURCE_DIR}")
    print(f"Saved preview to {PREVIEW_PATH}")


if __name__ == "__main__":
    main()
