"""Create the Phase 0 spike map and place the C# spike actor in it.

The C# classes become available a few seconds after the editor starts, so this
script keeps retrying on the slate tick until UnrealSharp has loaded the class.

Run with (the quotes around the ExecCmds value are required):
    UnrealEditor.exe JapanDrive.uproject -NullRHI -unattended ^
        -ExecCmds="py C:/Projects/JapanDrive/Tools/Python/create_spike_map.py"
"""

import unreal

LEVEL_PATH = "/Game/Maps/L_Spike"
# UnrealSharp creates the generated UClass in the UnrealSharp package. The
# /Script/JapanDrive.SpikeActor object exists, but it is the CSBlueprint, not a
# spawnable UClass.
ACTOR_CLASS_PATHS = (
    "/Script/UnrealSharp.SpikeActor_C",
    "/Script/JapanDrive.SpikeActor_C",
)
ACTOR_LABEL = "CSharpSpikeActor"
MAX_ATTEMPTS = 1800  # roughly 30 seconds at 60 fps

_handle = None
_attempts = 0


def _place_actor(actor_class):
    level_editor = unreal.get_editor_subsystem(unreal.LevelEditorSubsystem)
    actor_subsystem = unreal.get_editor_subsystem(unreal.EditorActorSubsystem)

    if unreal.EditorAssetLibrary.does_asset_exist(LEVEL_PATH):
        unreal.log(f"Loading existing level: {LEVEL_PATH}")
        if not level_editor.load_level(LEVEL_PATH):
            raise RuntimeError(f"Failed to load level: {LEVEL_PATH}")
    else:
        unreal.log(f"Creating level: {LEVEL_PATH}")
        if not level_editor.new_level(LEVEL_PATH):
            raise RuntimeError(f"Failed to create level: {LEVEL_PATH}")

    # Remove a previous spike actor so the script can be re-run safely.
    for actor in actor_subsystem.get_all_level_actors():
        if actor.get_actor_label() == ACTOR_LABEL:
            unreal.log(f"Removing previous {ACTOR_LABEL}")
            actor_subsystem.destroy_actor(actor)

    actor = actor_subsystem.spawn_actor_from_class(
        actor_class,
        unreal.Vector(0.0, 0.0, 100.0),
        unreal.Rotator(0.0, 0.0, 0.0),
    )
    if actor is None:
        raise RuntimeError("Failed to spawn the C# spike actor")

    actor.set_actor_label(ACTOR_LABEL)
    unreal.log(
        f"SPAWNED name={actor.get_name()} class={actor.get_class().get_name()} "
        f"location={actor.get_actor_location()}"
    )

    if not level_editor.save_current_level():
        raise RuntimeError(f"Failed to save level: {LEVEL_PATH}")

    unreal.log(f"SAVED {LEVEL_PATH}")


def _find_actor_class():
    for path in ACTOR_CLASS_PATHS:
        actor_class = unreal.load_class(None, path)
        if actor_class is not None:
            unreal.log(f"Found spike actor class at {path}")
            return actor_class
    return None


def _tick(delta_seconds):
    global _handle, _attempts
    _attempts += 1

    actor_class = _find_actor_class()
    if actor_class is None:
        if _attempts % 120 == 0:
            unreal.log(f"Waiting for spike actor class (attempt {_attempts})")
        if _attempts >= MAX_ATTEMPTS:
            unreal.unregister_slate_post_tick_callback(_handle)
            _handle = None
            unreal.log_error("Timed out waiting for the spike actor class")
        return

    unreal.unregister_slate_post_tick_callback(_handle)
    _handle = None

    try:
        _place_actor(actor_class)
    except Exception as exc:
        unreal.log_error(f"Spike map setup failed: {exc}")


unreal.log("Spike map setup script started; waiting for UnrealSharp classes")
_handle = unreal.register_slate_post_tick_callback(_tick)
