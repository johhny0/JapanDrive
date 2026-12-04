using JapanDrive.Core.Logging;
using UnrealSharp.Attributes;
using UnrealSharp.UnrealSharpCore;

namespace JapanDrive.Subsystems;

/// <summary>
/// Owns services scoped to one world (a play session, PIE world or editor world).
/// The UCS* hooks are BlueprintEvents, so the overrides must not call base.
/// </summary>
[UClass]
public partial class UJapanDriveWorldSubsystem : UCSWorldSubsystem
{
    public override void Initialize(FSubsystemCollectionBaseRef collection)
    {
        JdLog.Info("Subsystem", "World subsystem initialised", ("world", World?.Name.ToString()));
    }

    public override void OnWorldBeginPlay()
    {
        JdLog.Info("Subsystem", "World began play", ("world", World?.Name.ToString()));
    }

    public override void Deinitialize()
    {
        JdLog.Info("Subsystem", "World subsystem deinitialised");
    }
}
