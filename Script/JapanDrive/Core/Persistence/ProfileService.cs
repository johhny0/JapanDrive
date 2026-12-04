namespace JapanDrive.Core.Persistence;

/// <summary>
/// Owns the in-memory profile and persists every change. Kept engine-free so the
/// save schema can be tested without the editor.
/// </summary>
public sealed class ProfileService
{
    private readonly object _gate = new();
    private readonly SaveFileStore _store;
    private SaveGame _save;

    public ProfileService(SaveFileStore store)
    {
        ArgumentNullException.ThrowIfNull(store);

        _store = store;
        _save = store.LoadOrCreateDefault();
    }

    public string FilePath => _store.FilePath;

    public SaveGame Current
    {
        get
        {
            lock (_gate)
            {
                return _save;
            }
        }
    }

    public void UpdateSettings(GameSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        Save(Current with { Settings = settings });
    }

    public void UpdatePlayer(PlayerSnapshot player)
    {
        ArgumentNullException.ThrowIfNull(player);
        Save(Current with { Player = player });
    }

    public void Save(SaveGame save)
    {
        ArgumentNullException.ThrowIfNull(save);

        lock (_gate)
        {
            _save = save;
            _store.Save(save);
        }
    }
}
