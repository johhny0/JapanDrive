namespace JapanDrive.Weather;

/// <summary>
/// Maps Open-Meteo/WMO weather interpretation codes to the small set of states
/// the prototype uses. Keep the table explicit: a silent fallback hides bad data.
/// </summary>
public static class WeatherCodeMapper
{
    public static WeatherState FromWmoCode(int code)
    {
        return code switch
        {
            0 => WeatherState.Clear,
            1 or 2 => WeatherState.Cloudy,
            3 => WeatherState.Cloudy,
            45 or 48 => WeatherState.Fog,
            >= 51 and <= 57 => WeatherState.Rain,
            >= 61 and <= 65 => WeatherState.Rain,
            66 or 67 => WeatherState.Rain,
            >= 71 and <= 77 => WeatherState.Snow,
            >= 80 and <= 82 => WeatherState.Rain,
            85 or 86 => WeatherState.Snow,
            >= 95 and <= 99 => WeatherState.Thunderstorm,
            _ => WeatherState.Unknown
        };
    }
}
