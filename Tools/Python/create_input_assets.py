"""Create the Enhanced Input actions and mapping contexts.

Run with (quotes around the ExecCmds value are required):
    UnrealEditor.exe JapanDrive.uproject -NullRHI -unattended -nop4 -nosplash ^
        -ExecCmds="py C:/Projects/JapanDrive/Tools/Python/create_input_assets.py"

Safe to re-run: existing assets are loaded and their mappings rewritten.
"""

import unreal

INPUT_DIR = "/Game/JapanDrive/Input"

ACTIONS = {
    "IA_Throttle": unreal.InputActionValueType.AXIS1D,
    "IA_Brake": unreal.InputActionValueType.AXIS1D,
    "IA_Steer": unreal.InputActionValueType.AXIS1D,
    "IA_Handbrake": unreal.InputActionValueType.BOOLEAN,
    "IA_GearUp": unreal.InputActionValueType.BOOLEAN,
    "IA_GearDown": unreal.InputActionValueType.BOOLEAN,
    "IA_Look": unreal.InputActionValueType.AXIS2D,
    "IA_RadioNext": unreal.InputActionValueType.BOOLEAN,
    "IA_RadioPrevious": unreal.InputActionValueType.BOOLEAN,
    "IA_Pause": unreal.InputActionValueType.BOOLEAN,
    "IA_Navigate": unreal.InputActionValueType.AXIS2D,
    "IA_Confirm": unreal.InputActionValueType.BOOLEAN,
    "IA_Back": unreal.InputActionValueType.BOOLEAN,
}

_asset_tools = unreal.AssetToolsHelpers.get_asset_tools()


def _asset_path(name):
    return f"{INPUT_DIR}/{name}"


def _load_or_create(name, asset_class, factory):
    if unreal.EditorAssetLibrary.does_asset_exist(_asset_path(name)):
        return unreal.EditorAssetLibrary.load_asset(_asset_path(name))
    asset = _asset_tools.create_asset(name, INPUT_DIR, asset_class, factory)
    if asset is None:
        raise RuntimeError(f"Failed to create {name}")
    return asset


def _make_action(name, value_type):
    action = _load_or_create(name, unreal.InputAction, unreal.InputAction_Factory())
    action.set_editor_property("value_type", value_type)
    unreal.EditorAssetLibrary.save_loaded_asset(action)
    return action


def _key(name):
    key = unreal.Key()
    key.set_editor_property("key_name", name)
    return key


def _scalar(value):
    modifier = unreal.new_object(unreal.InputModifierScalar)
    vector = unreal.Vector()
    vector.set_editor_property("x", value)
    vector.set_editor_property("y", value)
    vector.set_editor_property("z", value)
    modifier.set_editor_property("scalar", vector)
    return modifier


def _negate():
    return unreal.new_object(unreal.InputModifierNegate)


def _deadzone(lower, upper, zone_type):
    modifier = unreal.new_object(unreal.InputModifierDeadZone)
    modifier.set_editor_property("lower_threshold", lower)
    modifier.set_editor_property("upper_threshold", upper)
    modifier.set_editor_property("type", zone_type)
    return modifier


def _swizzle_yxz():
    modifier = unreal.new_object(unreal.InputModifierSwizzleAxis)
    modifier.set_editor_property("order", unreal.InputAxisSwizzle.YXZ)
    return modifier


def _mapping(action, key_name, modifiers=None):
    mapping = unreal.EnhancedActionKeyMapping()
    mapping.set_editor_property("action", action)
    mapping.set_editor_property("key", _key(key_name))
    mapping.set_editor_property("triggers", [])
    mapping.set_editor_property("modifiers", modifiers or [])
    return mapping


def _context(name, mappings):
    context = _load_or_create(
        name, unreal.InputMappingContext, unreal.InputMappingContext_Factory()
    )
    data = unreal.InputMappingContextMappingData()
    data.set_editor_property("mappings", mappings)
    context.set_editor_property("default_key_mappings", data)
    unreal.EditorAssetLibrary.save_loaded_asset(context)
    return context


def main():
    actions = {name: _make_action(name, value_type) for name, value_type in ACTIONS.items()}

    keyboard = [
        _mapping(actions["IA_Steer"], "A", [_negate()]),
        _mapping(actions["IA_Steer"], "D"),
        _mapping(actions["IA_Throttle"], "W"),
        _mapping(actions["IA_Brake"], "S"),
        _mapping(actions["IA_Handbrake"], "SpaceBar"),
        _mapping(actions["IA_GearUp"], "E"),
        _mapping(actions["IA_GearDown"], "Q"),
        _mapping(actions["IA_Look"], "Mouse2D"),
        _mapping(actions["IA_RadioNext"], "RightArrow"),
        _mapping(actions["IA_RadioPrevious"], "LeftArrow"),
        _mapping(actions["IA_Pause"], "Escape"),
    ]

    def wheel_like(steer_deadzone_lower, steer_scalar):
        return [
            _mapping(
                actions["IA_Steer"],
                "Gamepad_LeftX",
                [_deadzone(steer_deadzone_lower, 1.0, unreal.DeadZoneType.AXIAL), _scalar(steer_scalar)],
            ),
            _mapping(actions["IA_Throttle"], "Gamepad_RightTriggerAxis"),
            _mapping(actions["IA_Brake"], "Gamepad_LeftTriggerAxis"),
            _mapping(actions["IA_Handbrake"], "Gamepad_FaceButton_Left"),
            _mapping(actions["IA_GearUp"], "Gamepad_RightShoulder"),
            _mapping(actions["IA_GearDown"], "Gamepad_LeftShoulder"),
            _mapping(
                actions["IA_Look"],
                "Gamepad_Right2D",
                [_deadzone(0.15, 1.0, unreal.DeadZoneType.RADIAL)],
            ),
            _mapping(actions["IA_RadioNext"], "Gamepad_DPad_Right"),
            _mapping(actions["IA_RadioPrevious"], "Gamepad_DPad_Left"),
            _mapping(actions["IA_Pause"], "Gamepad_Special_Right"),
        ]

    gamepad = wheel_like(0.15, 1.0)
    wheel = wheel_like(0.02, 0.8)

    menu = [
        _mapping(
            actions["IA_Navigate"],
            "W",
            [_swizzle_yxz()],
        ),
        _mapping(
            actions["IA_Navigate"],
            "S",
            [_swizzle_yxz(), _negate()],
        ),
        _mapping(actions["IA_Navigate"], "A", [_negate()]),
        _mapping(actions["IA_Navigate"], "D"),
        _mapping(actions["IA_Navigate"], "Gamepad_Left2D"),
        _mapping(actions["IA_Confirm"], "Enter"),
        _mapping(actions["IA_Confirm"], "Gamepad_FaceButton_Bottom"),
        _mapping(actions["IA_Back"], "BackSpace"),
        _mapping(actions["IA_Back"], "Gamepad_FaceButton_Right"),
        _mapping(actions["IA_Pause"], "Escape"),
        _mapping(actions["IA_Pause"], "Gamepad_Special_Right"),
    ]

    _context("IMC_Driving_KeyboardMouse", keyboard)
    _context("IMC_Driving_Gamepad", gamepad)
    _context("IMC_Driving_Wheel", wheel)
    _context("IMC_Menu", menu)
    unreal.log("JapanDrive input assets ready")


main()
