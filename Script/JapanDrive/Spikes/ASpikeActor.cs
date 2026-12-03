using UnrealSharp.Attributes;
using UnrealSharp.CoreUObject;
using UnrealSharp.Engine;
using UnrealSharp.JapanDrive;

namespace JapanDrive;

/// <summary>
/// Phase 0 spike (P0-04/P0-05): proves that a C# class becomes a real Unreal
/// actor, moves every tick, calls native C++, and can be extended in Blueprint.
/// </summary>
[UClass]
public partial class ASpikeActor : AActor
{
    private int _ticksSinceLog;

    public override void BeginPlay()
    {
        base.BeginPlay();
        PrintString($"JapanDrive C# spike: BeginPlay at {ActorLocation}");
        PrintString($"C# -> C++: {USpikeInteropLibrary.NativeMessage}");

        // Dispatches to a Blueprint override when a Blueprint subclass provides one.
        OnSpikeEvent("Hello from C#");
    }

    public override void Tick(float deltaSeconds)
    {
        base.Tick(deltaSeconds);

        FVector location = ActorLocation;
        location.Z += 100.0 * deltaSeconds;
        SetActorLocation(location);

        _ticksSinceLog++;
        if (_ticksSinceLog >= 60)
        {
            _ticksSinceLog = 0;
            PrintString($"JapanDrive C# spike: tick location={location}");
        }
    }

    /// <summary>Overridable from Blueprint to prove C# -> Blueprint dispatch.</summary>
    [UFunction(FunctionFlags.BlueprintEvent)]
    public partial void OnSpikeEvent(string message);

    public partial void OnSpikeEvent_Implementation(string message)
    {
        PrintString($"C# default OnSpikeEvent: {message}");
    }
}
