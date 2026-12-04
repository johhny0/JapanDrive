using JapanDrive.Core.Logging;
using UnrealSharp.Attributes;
using UnrealSharp.UnrealSharpCore;

namespace JapanDrive.Subsystems;

/// <summary>
/// Owns process-wide services for the lifetime of the game instance.
/// UnrealSharp exposes the subsystem hooks as BlueprintEvents, so the overrides
/// must not call base (that would re-enter the managed implementation).
/// </summary>
[UClass]
public partial class UJapanDriveGameInstanceSubsystem : UCSGameInstanceSubsystem
{
    public override void Initialize(FSubsystemCollectionBaseRef collection)
    {
        JapanDriveBootstrap.Initialize();
        JdLog.Info("Subsystem", "Game instance subsystem initialised");
    }

    public override void Deinitialize()
    {
        JdLog.Info("Subsystem", "Game instance subsystem deinitialised");
    }
}
