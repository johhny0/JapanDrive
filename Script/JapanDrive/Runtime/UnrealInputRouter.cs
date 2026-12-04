using JapanDrive.Core.Logging;
using UnrealSharp.CoreUObject;
using UnrealSharp.Engine;
using UnrealSharp.EnhancedInput;

namespace JapanDrive.Runtime;

public enum JapanDriveInputMode
{
    Driving,
    Menu
}

public enum JapanDriveInputDevice
{
    KeyboardMouse,
    Gamepad,
    Wheel
}

/// <summary>
/// Owns the Enhanced Input mapping context for the local player and swaps it when
/// the active hardware changes. Assets live under /Game/JapanDrive/Input.
/// </summary>
public static class UnrealInputRouter
{
    private const string InputRoot = "/Game/JapanDrive/Input/";

    private static readonly Dictionary<JapanDriveInputDevice, string> DrivingContexts = new()
    {
        [JapanDriveInputDevice.KeyboardMouse] = "IMC_Driving_KeyboardMouse",
        [JapanDriveInputDevice.Gamepad] = "IMC_Driving_Gamepad",
        [JapanDriveInputDevice.Wheel] = "IMC_Driving_Wheel"
    };

    private static APlayerController? _playerController;
    private static UEnhancedInputLocalPlayerSubsystem? _input;
    private static UInputDeviceSubsystem? _deviceSubsystem;
    private static UInputMappingContext? _activeContext;
    private static JapanDriveInputDevice _device = JapanDriveInputDevice.KeyboardMouse;
    private static JapanDriveInputMode _mode = JapanDriveInputMode.Driving;
    private static float _pollTimer;

    public static JapanDriveInputDevice CurrentDevice => _device;

    public static JapanDriveInputMode CurrentMode => _mode;

    /// <summary>Must run once the local player exists, i.e. on world begin play.</summary>
    public static void Initialize()
    {
        if (_input is not null)
        {
            return;
        }

        _playerController = UGameplayStatics.GetPlayerController(0);
        if (_playerController is null)
        {
            JdLog.Warning("Input", "No local player controller; input contexts not applied");
            return;
        }

        _input = UObject.GetLocalPlayerSubsystem<UEnhancedInputLocalPlayerSubsystem>(_playerController);
        if (_input is null)
        {
            JdLog.Warning("Input", "Enhanced Input subsystem unavailable");
            return;
        }

        _deviceSubsystem = UObject.GetEngineSubsystem<UInputDeviceSubsystem>();
        _device = ReadDevice(_playerController.PlatformUserId);

        JdLog.Info("Input", "Input device detected", ("device", _device));
        ApplyContext();
    }

    /// <summary>
    /// Polls the most recently used device. UnrealSharp multicast delegates require
    /// UFunction handlers, so a half-second poll is the smaller solution.
    /// </summary>
    public static void Tick(float deltaSeconds)
    {
        if (_input is null || _deviceSubsystem is null || _playerController is null)
        {
            return;
        }

        _pollTimer += deltaSeconds;
        if (_pollTimer < 0.5f)
        {
            return;
        }

        _pollTimer = 0.0f;

        JapanDriveInputDevice device = ReadDevice(_playerController.PlatformUserId);
        if (device == _device)
        {
            return;
        }

        _device = device;
        JdLog.Info("Input", "Input device changed", ("device", device));
        ApplyContext();
    }

    public static void SetMode(JapanDriveInputMode mode)
    {
        if (_mode == mode)
        {
            return;
        }

        _mode = mode;
        ApplyContext();
    }

    public static void Shutdown()
    {
        if (_input is not null && _activeContext is not null)
        {
            _input.RemoveMappingContext(_activeContext);
        }

        _playerController = null;
        _input = null;
        _deviceSubsystem = null;
        _activeContext = null;
        _mode = JapanDriveInputMode.Driving;
        _device = JapanDriveInputDevice.KeyboardMouse;
        _pollTimer = 0.0f;
    }

    private static JapanDriveInputDevice ReadDevice(FPlatformUserId userId)
    {
        if (_deviceSubsystem is null)
        {
            return JapanDriveInputDevice.KeyboardMouse;
        }

        FHardwareDeviceIdentifier identifier = _deviceSubsystem.GetMostRecentlyUsedHardwareDevice(userId);
        return Classify(identifier.PrimaryDeviceType);
    }

    private static JapanDriveInputDevice Classify(EHardwareDevicePrimaryType type)
    {
        return type switch
        {
            EHardwareDevicePrimaryType.RacingWheel => JapanDriveInputDevice.Wheel,
            EHardwareDevicePrimaryType.Gamepad => JapanDriveInputDevice.Gamepad,
            _ => JapanDriveInputDevice.KeyboardMouse
        };
    }

    private static void ApplyContext()
    {
        if (_input is null)
        {
            return;
        }

        if (_activeContext is not null)
        {
            _input.RemoveMappingContext(_activeContext);
            _activeContext = null;
        }

        string assetName = _mode == JapanDriveInputMode.Menu
            ? "IMC_Menu"
            : DrivingContexts[_device];

        try
        {
            _activeContext = UObject.StaticLoadObject<UInputMappingContext>(
                $"{InputRoot}{assetName}.{assetName}");
        }
        catch (InvalidOperationException ex)
        {
            JdLog.Error("Input", "Mapping context missing", ("context", assetName), ("error", ex.Message));
            return;
        }

        _input.AddMappingContext(_activeContext, _mode == JapanDriveInputMode.Menu ? 10 : 0);

        JdLog.Info(
            "Input",
            "Mapping context applied",
            ("mode", _mode),
            ("device", _device),
            ("context", assetName));
    }
}
