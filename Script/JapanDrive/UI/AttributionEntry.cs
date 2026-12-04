namespace JapanDrive.UI;

/// <summary>A single row on the third-party attributions screen (P1-13).</summary>
public sealed record AttributionEntry(
    string Name,
    string License,
    string Url,
    string? Notice = null);
