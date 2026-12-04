using JapanDrive.Core.Persistence;
using Xunit;

namespace JapanDrive.Tests;

public sealed class ProfileServiceTests
{
    [Fact]
    public void MissingSave_StartsFromDefaults()
    {
        string directory = NewDirectory();

        try
        {
            ProfileService profile = new(new SaveFileStore(directory));

            Assert.Equal(SaveGame.CurrentSchemaVersion, profile.Current.SchemaVersion);
            Assert.Equal("silvia", profile.Current.Player.CarId);
            Assert.False(File.Exists(profile.FilePath));
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    [Fact]
    public void UpdateSettings_RoundTripsThroughDisk()
    {
        string directory = NewDirectory();

        try
        {
            ProfileService profile = new(new SaveFileStore(directory));
            GameSettings changed = profile.Current.Settings with
            {
                MasterVolume = 0.35f,
                Fullscreen = false,
                GraphicsPreset = GraphicsPreset.Low
            };

            profile.UpdateSettings(changed);

            ProfileService reloaded = new(new SaveFileStore(directory));
            Assert.Equal(changed, reloaded.Current.Settings);
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    [Fact]
    public void UpdatePlayer_PreservesSettings()
    {
        string directory = NewDirectory();

        try
        {
            ProfileService profile = new(new SaveFileStore(directory));
            GameSettings settings = profile.Current.Settings with { RadioVolume = 0.25f };
            profile.UpdateSettings(settings);

            profile.UpdatePlayer(profile.Current.Player with { CarId = "skyline", X = 12.5 });

            ProfileService reloaded = new(new SaveFileStore(directory));
            Assert.Equal(settings, reloaded.Current.Settings);
            Assert.Equal("skyline", reloaded.Current.Player.CarId);
            Assert.Equal(12.5, reloaded.Current.Player.X);
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    private static string NewDirectory()
    {
        string directory = Path.Combine(Path.GetTempPath(), $"jd-profile-{Guid.NewGuid():N}");
        Directory.CreateDirectory(directory);
        return directory;
    }
}
