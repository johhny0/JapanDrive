"""Create a Blueprint subclass of the C# spike actor and place it in the map.

Run with:
    UnrealEditor.exe JapanDrive.uproject -NullRHI -unattended ^
        -ExecCmds="py C:/Projects/JapanDrive/Tools/Python/create_spike_blueprint.py"
"""

import unreal

LEVEL_PATH = "/Game/Maps/L_Spike"
BLUEPRINT_PATH = "/Game/Spikes/BP_SpikeActor"
ACTOR_CLASS_PATHS = (
    "/Script/UnrealSharp.SpikeActor_C",
    "/Script/JapanDrive.SpikeActor_C",
)
ACTOR_LABEL = "CSharpSpikeActorBP"
MAX_ATTEMPTS = 1800

_handle = None
_attempts = 0


def _find_actor_class():
    for path in ACTOR_CLASS_PATHS:
        actor_class = unreal.load_class(None, path)
        if actor_class is not None:
            return actor_class
    return None


def _log_pins(label, pins):
    for pin in pins:
        unreal.log(
            f"{label} pin name={unreal.BlueprintGraphPinLibrary.get_pin_name(pin)} "
            f"direction={unreal.BlueprintGraphPinLibrary.get_pin_direction(pin)} "
            f"type={unreal.BlueprintGraphPinLibrary.get_pin_type_display_string(pin)}"
        )


def _build_blueprint(actor_class):
    unreal.EditorAssetLibrary.make_directory("/Game/Spikes")

    bp = unreal.load_asset(BLUEPRINT_PATH)
    if bp is None:
        bp = unreal.BlueprintEditorLibrary.create_blueprint_asset_with_parent(
            BLUEPRINT_PATH, actor_class
        )
    if bp is None:
        raise RuntimeError(f"Failed to create or load {BLUEPRINT_PATH}")

    if not unreal.BlueprintEditorLibrary.compile_blueprint(bp):
        raise RuntimeError("Blueprint did not compile after create")

    events = unreal.BlueprintEditorLibrary.list_events(bp)
    for event in events:
        unreal.log(f"BP event available: {event.get_editor_property('name')}")

    event_node = unreal.BlueprintEditorLibrary.add_event_override(
        bp, "OnSpikeEvent", unreal.IntPoint(0, 0)
    )
    if event_node is None:
        raise RuntimeError("Failed to add OnSpikeEvent override")

    graph_editor = unreal.BlueprintGraphEditor.get_graph_editor_by_name(bp, "EventGraph")
    if graph_editor is None:
        raise RuntimeError("Failed to open the Blueprint event graph")

    print_node = graph_editor.add_call_function_node(
        "/Script/Engine.KismetSystemLibrary:PrintString"
    )
    if print_node is None:
        raise RuntimeError("Failed to add PrintString node")

    _log_pins("event output", unreal.BlueprintEditorLibrary.list_output_pins(event_node))
    _log_pins("print input", unreal.BlueprintEditorLibrary.list_input_pins(print_node))

    event_then = unreal.BlueprintEditorLibrary.find_then_pin(event_node)
    print_exec = unreal.BlueprintEditorLibrary.find_execute_pin(print_node)
    if not unreal.BlueprintGraphPinLibrary.try_create_connection(event_then, print_exec):
        raise RuntimeError("Failed to connect event exec to PrintString")

    message_pin = None
    for name in ("Message", "message", "InString"):
        pin = unreal.BlueprintEditorLibrary.find_output_pin(event_node, name)
        if unreal.BlueprintGraphPinLibrary.is_valid(pin):
            message_pin = pin
            break

    string_pin = unreal.BlueprintEditorLibrary.find_input_pin(print_node, "InString")
    if not message_pin or not unreal.BlueprintGraphPinLibrary.is_valid(string_pin):
        raise RuntimeError("Failed to find event message or PrintString input pins")
    if not unreal.BlueprintGraphPinLibrary.try_create_connection(message_pin, string_pin):
        raise RuntimeError("Failed to connect OnSpikeEvent message to PrintString")

    if not unreal.BlueprintEditorLibrary.compile_blueprint(bp):
        raise RuntimeError("Blueprint did not compile after graph building")

    if not unreal.EditorAssetLibrary.save_asset(BLUEPRINT_PATH, only_if_is_dirty=False):
        raise RuntimeError(f"Failed to save {BLUEPRINT_PATH}")

    generated_class = unreal.BlueprintEditorLibrary.generated_class(bp)
    unreal.log(f"BP generated class: {generated_class.get_path_name()}")
    return generated_class


def _place_actor(actor_class):
    level_editor = unreal.get_editor_subsystem(unreal.LevelEditorSubsystem)
    actor_subsystem = unreal.get_editor_subsystem(unreal.EditorActorSubsystem)

    if unreal.EditorAssetLibrary.does_asset_exist(LEVEL_PATH):
        unreal.log(f"Loading existing level: {LEVEL_PATH}")
        if not level_editor.load_level(LEVEL_PATH):
            raise RuntimeError(f"Failed to load level: {LEVEL_PATH}")
    else:
        raise RuntimeError(f"Missing level: {LEVEL_PATH}")

    for actor in actor_subsystem.get_all_level_actors():
        if actor.get_actor_label() in (ACTOR_LABEL, "CSharpSpikeActor"):
            unreal.log(f"Removing previous {actor.get_actor_label()}")
            actor_subsystem.destroy_actor(actor)

    actor = actor_subsystem.spawn_actor_from_class(
        actor_class,
        unreal.Vector(500.0, 0.0, 100.0),
        unreal.Rotator(0.0, 0.0, 0.0),
    )
    if actor is None:
        raise RuntimeError("Failed to spawn the Blueprint spike actor")

    actor.set_actor_label(ACTOR_LABEL)
    unreal.log(
        f"SPAWNED name={actor.get_name()} class={actor.get_class().get_name()} "
        f"location={actor.get_actor_location()}"
    )

    if not level_editor.save_current_level():
        raise RuntimeError(f"Failed to save level: {LEVEL_PATH}")

    unreal.log(f"SAVED {LEVEL_PATH}")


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
        bp_class = _build_blueprint(actor_class)
        _place_actor(bp_class)
    except Exception as exc:
        unreal.log_error(f"Spike Blueprint setup failed: {exc}")


unreal.log("Spike Blueprint setup script started")
_handle = unreal.register_slate_post_tick_callback(_tick)
