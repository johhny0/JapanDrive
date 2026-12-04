namespace JapanDrive.UI;

/// <summary>
/// The minimum set of third-party notices that must be visible before the first
/// public build. Audio and font rows are added when those assets are selected.
/// </summary>
public static class AttributionCatalog
{
    public static IReadOnlyList<AttributionEntry> CreateDefault()
    {
        return new[]
        {
            new AttributionEntry(
                "Project PLATEAU",
                "CC BY 4.0",
                "https://www.mlit.go.jp/plateau/",
                "3D city model data from the Ministry of Land, Infrastructure, Transport and Tourism. Reprojected, simplified and converted to a game engine format."),
            new AttributionEntry(
                "National Land Numerical Information",
                "CC BY 4.0",
                "https://nlftp.mlit.go.jp/ksj/",
                "Road and land data from the Ministry of Land, Infrastructure, Transport and Tourism. Modified for this game."),
            new AttributionEntry(
                "Geospatial Information Authority of Japan",
                "CC BY 4.0 compatible",
                "https://maps.gsi.go.jp/development/ichiran.html",
                "Elevation and base map reference data. Source: Geospatial Information Authority of Japan."),
            new AttributionEntry(
                "OpenStreetMap contributors",
                "ODbL 1.0",
                "https://www.openstreetmap.org/copyright",
                "Used for enrichment and quality checking only. See the project source policy for details."),
            new AttributionEntry(
                "Open-Meteo",
                "CC BY 4.0",
                "https://open-meteo.com/",
                "Weather forecast data for the live Yokohama weather feature.")
        };
    }
}
