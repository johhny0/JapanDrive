"""Create the initial World Partition level for the Yokohama slice.

Run with (the quotes around the ExecCmds value are required):
    UnrealEditor.exe JapanDrive.uproject -NullRHI -unattended -nop4 -nosplash ^
        -ExecCmds="py C:/Projects/JapanDrive/Tools/Python/create_yokohama_map.py"

The script is safe to re-run: it loads the map if it exists and only adds the
foundation actors that are missing.
"""

import unreal

LEVEL_PATH = "/Game/JapanDrive/Maps/L_Yokohama"
GROUND_MESH = "/Engine/BasicShapes/Plane.Plane"


def _find_actor(actor_subsystem, label):
    for actor in actor_subsystem.get_all_level_actors():
        if actor.get_actor_label() == label:
            return actor
    return None


def _spawn_if_missing(actor_subsystem, actor_class, label, location, rotation=None, scale=None):
    actor = _find_actor(actor_subsystem, label)
    if actor is not None:
        unreal.log(f"Keeping existing actor: {label}")
        return actor

    actor = actor_subsystem.spawn_actor_from_class(
        actor_class,
        location,
        rotation if rotation is not None else unreal.Rotator(0.0, 0.0, 0.0),
    )
    if actor is None:
        raise RuntimeError(f"Failed to spawn {label}")

    actor.set_actor_label(label)
    if scale is not None:
        actor.set_actor_scale3d(scale)
    unreal.log(f"Spawned {label} ({actor.get_class().get_name()})")
    return actor


def main():
    level_editor = unreal.get_editor_subsystem(unreal.LevelEditorSubsystem)
    actor_subsystem = unreal.get_editor_subsystem(unreal.EditorActorSubsystem)

    if unreal.EditorAssetLibrary.does_asset_exist(LEVEL_PATH):
        unreal.log(f"Loading existing level: {LEVEL_PATH}")
        if not level_editor.load_level(LEVEL_PATH):
            raise RuntimeError(f"Failed to load level: {LEVEL_PATH}")
    else:
        unreal.log(f"Creating partitioned level: {LEVEL_PATH}")
        if not level_editor.new_level(LEVEL_PATH, True):
            raise RuntimeError(f"Failed to create partitioned level: {LEVEL_PATH}")

    _spawn_if_missing(
        actor_subsystem,
        unreal.DirectionalLight,
        "Sun",
        unreal.Vector(0.0, 0.0, 5000.0),
        unreal.Rotator(-45.0, -30.0, 0.0),
    )
    _spawn_if_missing(actor_subsystem, unreal.SkyLight, "SkyLight", unreal.Vector(0.0, 0.0, 2000.0))
    _spawn_if_missing(actor_subsystem, unreal.SkyAtmosphere, "SkyAtmosphere", unreal.Vector(0.0, 0.0, 0.0))
    _spawn_if_missing(
        actor_subsystem,
        unreal.ExponentialHeightFog,
        "HeightFog",
        unreal.Vector(0.0, 0.0, 0.0),
    )
    _spawn_if_missing(
        actor_subsystem,
        unreal.PlayerStart,
        "PlayerStart_Yokohama",
        unreal.Vector(0.0, 0.0, 100.0),
    )

    ground = _spawn_if_missing(
        actor_subsystem,
        unreal.StaticMeshActor,
        "GreyboxGround",
        unreal.Vector(0.0, 0.0, -10.0),
        scale=unreal.Vector(100.0, 100.0, 1.0),
    )
    mesh_component = ground.get_editor_property("static_mesh_component")
    mesh = unreal.load_asset(GROUND_MESH)
    if mesh is None:
        raise RuntimeError(f"Failed to load {GROUND_MESH}")
    mesh_component.set_static_mesh(mesh)

    if not level_editor.save_current_level():
        raise RuntimeError(f"Failed to save level: {LEVEL_PATH}")

    unreal.log(f"SAVED partitioned level: {LEVEL_PATH}")


try:
    main()
except Exception as exc:
    unreal.log_error(f"Yokohama map setup failed: {exc}")
