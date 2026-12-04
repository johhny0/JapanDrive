using JapanDrive.Core;
using JapanDrive.Core.Logging;
using JapanDrive.Core.Persistence;
using JapanDrive.Radio;
using JapanDrive.UI;
using JapanDrive.Vehicles;
using JapanDrive.Weather;
using Xunit;

namespace JapanDrive.Tests;

public sealed class ServiceLocatorTests
{
    [Fact]
    public void RegisterAndResolve_ReturnsSameInstance()
    {
        ServiceLocator locator = new();
        TestService service = new();

        locator.Register(service);

        Assert.Same(service, locator.GetRequired<TestService>());
    }

    [Fact]
    public void RegisterDuplicate_ThrowsUnlessReplacing()
    {
        ServiceLocator locator = new();
        locator.Register(new TestService());

        Assert.Throws<InvalidOperationException>(() => locator.Register(new TestService()));

        TestService replacement = new();
        locator.Register(replacement, replaceExisting: true);

        Assert.Same(replacement, locator.GetRequired<TestService>());
    }

    [Fact]
    public void MissingService_Throws()
    {
        ServiceLocator locator = new();

        Assert.Throws<InvalidOperationException>(() => locator.GetRequired<TestService>());
    }

    [Fact]
    public void Unregister_RemovesService()
    {
        ServiceLocator locator = new();
        locator.Register(new TestService());

        Assert.True(locator.Unregister<TestService>());
        Assert.False(locator.TryGet<TestService>(out _));
    }

    private sealed class TestService;
}

public sealed class JdLogFormatterTests
{
    [Fact]
    public void Format_IncludesCategoryMessageAndFields()
    {
        Dictionary<string, object?> fields = new()
        {
            ["car"] = "silvia",
            ["speed"] = 120
        };

        string text = JdLogFormatter.Format("Vehicle", "entered drift", fields);

        Assert.Equal("[Vehicle] entered drift | car=silvia speed=120", text);
    }

    [Fact]
    public void Format_WithoutFields_IsPlain()
    {
        Assert.Equal("[Core] ready", JdLogFormatter.Format("Core", "ready"));
    }

    [Fact]
    public void Format_NullValue_IsReadable()
    {
        Dictionary<string, object?> fields = new() { ["station"] = null };

        Assert.Equal("[Radio] tuned | station=null", JdLogFormatter.Format("Radio", "tuned", fields));
    }
}

public sealed class WeatherCodeMapperTests
{
    [Theory]
    [InlineData(0, WeatherState.Clear)]
    [InlineData(2, WeatherState.Cloudy)]
    [InlineData(3, WeatherState.Cloudy)]
    [InlineData(45, WeatherState.Fog)]
    [InlineData(53, WeatherState.Rain)]
    [InlineData(65, WeatherState.Rain)]
    [InlineData(71, WeatherState.Snow)]
    [InlineData(82, WeatherState.Rain)]
    [InlineData(86, WeatherState.Snow)]
    [InlineData(95, WeatherState.Thunderstorm)]
    [InlineData(99, WeatherState.Thunderstorm)]
    [InlineData(1000, WeatherState.Unknown)]
    public void FromWmoCode_MapsKnownCodes(int code, WeatherState expected)
    {
        Assert.Equal(expected, WeatherCodeMapper.FromWmoCode(code));
    }
}

public sealed class VehicleProfileTests
{
    [Fact]
    public void PowerToWeight_UsesMetricTonne()
    {
        VehicleProfile profile = new(
            "silvia",
            "Silvia",
            VehicleRole.Drift,
            Drivetrain.RearWheelDrive,
            250,
            1200);

        Assert.Equal(208.33333333333334, profile.PowerToWeightHpPerTonne, 10);
    }
}

public sealed class RadioModelTests
{
    [Fact]
    public void Station_ReportsTrackCount()
    {
        RadioTrack track = new(
            "track-1",
            "Test Track",
            "Test Artist",
            "Music/Test/test-track.wav",
            "CC0");

        RadioStation station = new("city-pop", "City Pop", "City pop", new[] { track });

        Assert.Equal(1, station.TrackCount);
    }
}

public sealed class SaveSerializerTests
{
    [Fact]
    public void RoundTrip_PreservesSettingsAndPlayerState()
    {
        SaveGame original = new()
        {
            Settings = new GameSettings
            {
                MasterVolume = 0.5f,
                GraphicsPreset = GraphicsPreset.Medium,
                TimeSource = TimeSource.Manual,
                ManualHour = 21,
                ManualWeatherId = "rain"
            },
            Player = new PlayerSnapshot
            {
                CarId = "skyline",
                X = 1234.5,
                Y = -42.0,
                Z = 10.0,
                Yaw = 90.0,
                RadioStationId = "eurobeat"
            }
        };

        string json = SaveSerializer.Serialize(original);
        SaveGame restored = SaveSerializer.Deserialize(json);

        Assert.Equal(original.Settings, restored.Settings);
        Assert.Equal(original.Player, restored.Player);
        Assert.Equal(SaveGame.CurrentSchemaVersion, restored.SchemaVersion);
    }

    [Fact]
    public void Deserialize_RejectsNewerSchema()
    {
        const string json = """
            {
              "schemaVersion": 99,
              "savedAtUtc": "2026-12-03T00:00:00+00:00",
              "settings": {},
              "player": {}
            }
            """;

        SaveValidationException error = Assert.Throws<SaveValidationException>(
            () => SaveSerializer.Deserialize(json));

        Assert.Contains("newer", error.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Serialize_RejectsOutOfRangeVolume()
    {
        SaveGame save = new()
        {
            Settings = new GameSettings { MasterVolume = 1.5f }
        };

        Assert.Throws<SaveValidationException>(() => SaveSerializer.Serialize(save));
    }

    [Fact]
    public void Default_UsesYokohamaAndPrototypeCar()
    {
        SaveGame save = SaveSerializer.CreateDefault();

        Assert.Equal("jp-14-yokohama", save.Player.RegionId);
        Assert.Equal("silvia", save.Player.CarId);
    }
}

public sealed class SaveFileStoreTests
{
    [Fact]
    public void SaveAndLoad_RoundTripsThroughDisk()
    {
        string directory = Path.Combine(Path.GetTempPath(), $"jd-save-{Guid.NewGuid():N}");

        try
        {
            SaveFileStore store = new(directory);
            Assert.False(store.Exists);
            Assert.Null(store.Load());

            SaveGame save = new()
            {
                Player = new PlayerSnapshot { CarId = "gtr-r35", X = 10.0 }
            };

            store.Save(save);

            Assert.True(store.Exists);
            SaveGame loaded = Assert.IsType<SaveGame>(store.Load());
            Assert.Equal("gtr-r35", loaded.Player.CarId);
            Assert.Equal(10.0, loaded.Player.X);
        }
        finally
        {
            if (Directory.Exists(directory))
            {
                Directory.Delete(directory, recursive: true);
            }
        }
    }

    [Fact]
    public void LoadOrCreateDefault_ReturnsDefaultWhenMissing()
    {
        string directory = Path.Combine(Path.GetTempPath(), $"jd-save-{Guid.NewGuid():N}");

        try
        {
            SaveFileStore store = new(directory);

            SaveGame save = store.LoadOrCreateDefault();

            Assert.Equal(SaveGame.CurrentSchemaVersion, save.SchemaVersion);
            Assert.False(store.Exists);
        }
        finally
        {
            if (Directory.Exists(directory))
            {
                Directory.Delete(directory, recursive: true);
            }
        }
    }
}

public sealed class AttributionCatalogTests
{
    [Fact]
    public void Default_ContainsMapAndWeatherSources()
    {
        IReadOnlyList<AttributionEntry> entries = AttributionCatalog.CreateDefault();

        Assert.Contains(entries, entry => entry.Name.Contains("PLATEAU", StringComparison.Ordinal));
        Assert.Contains(entries, entry => entry.Name.Contains("OpenStreetMap", StringComparison.Ordinal));
        Assert.Contains(entries, entry => entry.Name.Contains("Open-Meteo", StringComparison.Ordinal));
        Assert.All(entries, entry => Assert.False(string.IsNullOrWhiteSpace(entry.License)));
    }
}
