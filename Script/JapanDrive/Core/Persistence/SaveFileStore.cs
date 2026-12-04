namespace JapanDrive.Core.Persistence;

/// <summary>
/// File-backed save storage with an atomic replace. The directory is explicit so
/// tests can use a temporary folder and the runtime can pass the Unreal save path.
/// </summary>
public sealed class SaveFileStore
{
    private readonly object _gate = new();
    private readonly string _filePath;

    public SaveFileStore(string directory, string fileName = "profile.json")
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(directory);
        ArgumentException.ThrowIfNullOrWhiteSpace(fileName);

        _filePath = Path.Combine(Path.GetFullPath(directory), fileName);
    }

    public string FilePath => _filePath;

    public bool Exists => File.Exists(_filePath);

    public void Save(SaveGame save)
    {
        ArgumentNullException.ThrowIfNull(save);

        string json = SaveSerializer.Serialize(save with
        {
            SchemaVersion = SaveGame.CurrentSchemaVersion,
            SavedAtUtc = DateTimeOffset.UtcNow
        });

        lock (_gate)
        {
            string? directory = Path.GetDirectoryName(_filePath);
            if (directory is not null)
            {
                Directory.CreateDirectory(directory);
            }

            string temporaryPath = _filePath + ".tmp";
            File.WriteAllText(temporaryPath, json);
            File.Move(temporaryPath, _filePath, overwrite: true);
        }
    }

    public SaveGame? Load()
    {
        lock (_gate)
        {
            if (!File.Exists(_filePath))
            {
                return null;
            }

            try
            {
                return SaveSerializer.Deserialize(File.ReadAllText(_filePath));
            }
            catch (IOException ex)
            {
                throw new SaveValidationException($"Could not read save file '{_filePath}'.", ex);
            }
        }
    }

    public SaveGame LoadOrCreateDefault()
    {
        return Load() ?? SaveSerializer.CreateDefault();
    }

    public void Delete()
    {
        lock (_gate)
        {
            if (File.Exists(_filePath))
            {
                File.Delete(_filePath);
            }
        }
    }
}
