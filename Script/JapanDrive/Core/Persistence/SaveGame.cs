using System.Text.Json;
using System.Text.Json.Serialization;

namespace JapanDrive.Core.Persistence;

public enum TimeSource
{
    Live,
    Manual
}

public enum WeatherSource
{
    Live,
    Manual
}

public enum GraphicsPreset
{
    Low,
    Medium,
    High,
    Ultra
}

/// <summary>User-facing settings that must survive a restart.</summary>
public sealed record GameSettings
{
    public float MasterVolume { get; init; } = 1.0f;

    public float MusicVolume { get; init; } = 0.8f;

    public float SfxVolume { get; init; } = 1.0f;

    public float RadioVolume { get; init; } = 0.8f;

    public GraphicsPreset GraphicsPreset { get; init; } = GraphicsPreset.High;

    public float ResolutionScale { get; init; } = 100.0f;

    public bool Fullscreen { get; init; } = true;

    public TimeSource TimeSource { get; init; } = TimeSource.Live;

    public WeatherSource WeatherSource { get; init; } = WeatherSource.Live;

    public int ManualHour { get; init; } = 12;

    public string ManualWeatherId { get; init; } = "clear";
}

/// <summary>The minimum state needed to return the player to where they left off.</summary>
public sealed record PlayerSnapshot
{
    public string CarId { get; init; } = "silvia";

    public string RegionId { get; init; } = "jp-14-yokohama";

    public double X { get; init; }

    public double Y { get; init; }

    public double Z { get; init; }

    public double Yaw { get; init; }

    public string RadioStationId { get; init; } = "city-pop";

    public string? RadioTrackId { get; init; }
}

/// <summary>
/// On-disk save document. SchemaVersion is checked before the data is trusted;
/// a newer save is rejected rather than silently misinterpreted.
/// </summary>
public sealed record SaveGame
{
    public const int CurrentSchemaVersion = 1;

    public int SchemaVersion { get; init; } = CurrentSchemaVersion;

    public DateTimeOffset SavedAtUtc { get; init; } = DateTimeOffset.UtcNow;

    public GameSettings Settings { get; init; } = new();

    public PlayerSnapshot Player { get; init; } = new();
}

public sealed class SaveValidationException : Exception
{
    public SaveValidationException(string message)
        : base(message)
    {
    }

    public SaveValidationException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}

public static class SaveSerializer
{
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) }
    };

    public static string Serialize(SaveGame save)
    {
        ArgumentNullException.ThrowIfNull(save);
        Validate(save, allowOlderSchema: false);

        return JsonSerializer.Serialize(save, Options);
    }

    public static SaveGame Deserialize(string json)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(json);

        SaveGame? save;

        try
        {
            save = JsonSerializer.Deserialize<SaveGame>(json, Options);
        }
        catch (JsonException ex)
        {
            throw new SaveValidationException("Save file is not valid JSON for the current schema.", ex);
        }

        if (save is null)
        {
            throw new SaveValidationException("Save file is empty.");
        }

        Validate(save, allowOlderSchema: false);
        return save;
    }

    public static SaveGame CreateDefault() => new();

    private static void Validate(SaveGame save, bool allowOlderSchema)
    {
        if (save.SchemaVersion > SaveGame.CurrentSchemaVersion)
        {
            throw new SaveValidationException(
                $"Save schema {save.SchemaVersion} is newer than supported schema {SaveGame.CurrentSchemaVersion}.");
        }

        if (!allowOlderSchema && save.SchemaVersion != SaveGame.CurrentSchemaVersion)
        {
            throw new SaveValidationException(
                $"Save schema {save.SchemaVersion} requires migration before use.");
        }

        if (save.Settings.ManualHour is < 0 or > 23)
        {
            throw new SaveValidationException("ManualHour must be between 0 and 23.");
        }

        if (save.Settings.MasterVolume is < 0.0f or > 1.0f
            || save.Settings.MusicVolume is < 0.0f or > 1.0f
            || save.Settings.SfxVolume is < 0.0f or > 1.0f
            || save.Settings.RadioVolume is < 0.0f or > 1.0f)
        {
            throw new SaveValidationException("Audio volumes must be between 0.0 and 1.0.");
        }

        if (save.Settings.ResolutionScale is < 25.0f or > 200.0f)
        {
            throw new SaveValidationException("ResolutionScale must be between 25 and 200.");
        }

        if (string.IsNullOrWhiteSpace(save.Player.CarId)
            || string.IsNullOrWhiteSpace(save.Player.RegionId)
            || string.IsNullOrWhiteSpace(save.Player.RadioStationId))
        {
            throw new SaveValidationException("CarId, RegionId and RadioStationId are required.");
        }
    }
}
