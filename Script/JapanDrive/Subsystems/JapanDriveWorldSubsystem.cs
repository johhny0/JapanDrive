using JapanDrive.Core.Logging;
using JapanDrive.Runtime;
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
        if (World is { IsGameWorld: true })
        {
            UnrealInputRouter.Initialize();
        }

        JdLog.Info("Subsystem", "World began play", ("world", World?.Name.ToString()));
    }

    public override void Tick(float deltaTime)
    {
        if (World is { IsGameWorld: true })
        {
            UnrealInputRouter.Tick(deltaTime);
        }
    }

    public override void Deinitialize()
    {
        UnrealInputRouter.Shutdown();
        JdLog.Info("Subsystem", "World subsystem deinitialised");
    }
}
