using JapanDrive.Core.Persistence;
using UnrealSharp.Engine;

namespace JapanDrive.Runtime;

/// <summary>Applies the persisted display settings through UGameUserSettings.</summary>
public static class UnrealUserSettings
{
    public static void Apply(GameSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);

        UGameUserSettings user = UGameUserSettings.GameUserSettings;
        if (user is null)
        {
            return;
        }

        user.SetFullscreenMode(settings.Fullscreen ? EWindowMode.Fullscreen : EWindowMode.Windowed);
        user.ResolutionScaleValue = settings.ResolutionScale;
        user.ApplySettings(false);
        user.SaveSettings();

        // ponytail: GraphicsPreset and audio volumes are stored but not applied yet;
        // scalability needs console commands and audio needs Phase 3 sound classes.
    }
}
