namespace JapanDrive.Vehicles;

public enum VehicleRole
{
    Drift,
    Race,
    HighPower
}

public enum Drivetrain
{
    RearWheelDrive,
    AllWheelDrive
}

/// <summary>
/// Data-only vehicle definition. The Unreal-facing vehicle pawn reads this; the
/// handling code can test against it without loading the engine.
/// </summary>
public sealed record VehicleProfile(
    string Id,
    string DisplayName,
    VehicleRole Role,
    Drivetrain Drivetrain,
    int PowerHp,
    int MassKg)
{
    public double PowerToWeightHpPerTonne => PowerHp / (MassKg / 1000.0);
}
