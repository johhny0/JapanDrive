using JapanDrive.Core;
using JapanDrive.Core.Logging;
using JapanDrive.Core.Persistence;
using JapanDrive.Runtime;
using UnrealSharp.Attributes;
using UnrealSharp.Engine;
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

        ProfileService profile = new(new SaveFileStore(Paths.ProjectSavedDir(), "profile.json"));
        JdServices.Global.Register(profile, replaceExisting: true);

        if (!File.Exists(profile.FilePath))
        {
            profile.Save(profile.Current);
        }

        UnrealUserSettings.Apply(profile.Current.Settings);

        JdLog.Info(
            "Subsystem",
            "Game instance subsystem initialised",
            ("profile", profile.FilePath),
            ("schema", profile.Current.SchemaVersion));
    }

    public override void Deinitialize()
    {
        if (JdServices.Global.TryGet<ProfileService>(out ProfileService profile))
        {
            profile.Save(profile.Current);
        }

        JdLog.Info("Subsystem", "Game instance subsystem deinitialised");
    }
}
