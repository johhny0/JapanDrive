namespace JapanDrive.Radio;

public sealed record RadioTrack(
    string Id,
    string Title,
    string Artist,
    string AudioPath,
    string License,
    string? Attribution = null);

public sealed record RadioStation(
    string Id,
    string Name,
    string Genre,
    IReadOnlyList<RadioTrack> Tracks)
{
    public int TrackCount => Tracks.Count;
}

public sealed record RadioPlaylistManifest(
    int SchemaVersion,
    IReadOnlyList<RadioStation> Stations);
