# Weather API Spike (P0-15)

Date: 2026-12-04 (response already on 2026-12-05 JST)
Status: passed. Open-Meteo serves Yokohama with `Asia/Tokyo`, a 7-day hourly forecast, snow fields and daily summaries. No key required.

## Request

```
GET https://api.open-meteo.com/v1/forecast
  ?latitude=35.4437&longitude=139.6380
  &timezone=Asia%2FTokyo
  &current=temperature_2m,relative_humidity_2m,apparent_temperature,is_day,precipitation,rain,snowfall,weather_code,cloud_cover,wind_speed_10m,wind_direction_10m
  &hourly=temperature_2m,relative_humidity_2m,precipitation_probability,precipitation,rain,snowfall,snow_depth,weather_code,cloud_cover,visibility,wind_speed_10m
  &daily=weather_code,temperature_2m_max,temperature_2m_min,sunrise,sunset,precipitation_probability_max
  &forecast_days=7
```

Reproduce:

```powershell
$uri = 'https://api.open-meteo.com/v1/forecast?latitude=35.4437&longitude=139.6380&timezone=Asia%2FTokyo&current=temperature_2m,weather_code&hourly=temperature_2m,weather_code,precipitation_probability,snowfall,snow_depth&forecast_days=7'
Invoke-RestMethod $uri | ConvertTo-Json -Depth 4
```

## Verified response shape

| Field | Value in spike | Notes |
| --- | --- | --- |
| `status` | 200 | No key, no auth header. |
| `timezone` | `Asia/Tokyo` | Echoes the requested zone. |
| `utc_offset_seconds` | `32400` | Fixed +09:00, no DST. |
| `latitude` / `longitude` | `35.45` / `139.625` | Snapped to the model grid (~1-2 km), not the exact request point. Fine for weather. |
| `hourly.time` | 168 entries | 7 days x 24, local JST timestamps with **no offset suffix** (`2026-12-05T00:00`). Parse as local Japan time, never as UTC. |
| `daily.time` | 7 dates | `2026-12-05` ... `2026-12-11`. |
| `generationtime_ms` | ~0.4 | Cheap call. |

Units come from the top-level `current_units`, `hourly_units` and `daily_units` objects:

| Variable | Unit |
| --- | --- |
| `temperature_2m`, `apparent_temperature` | °C |
| `relative_humidity_2m`, `cloud_cover`, `precipitation_probability`, `precipitation_probability_max` | % |
| `precipitation`, `rain` | mm |
| `snowfall` | **cm** |
| `snow_depth` | **m** |
| `visibility` | m |
| `wind_speed_10m` | km/h |
| `weather_code` | WMO interpretation code |

Sample current conditions: `9.5 °C`, `clear` (`weather_code 0`), `74 %` humidity, `3.2 km/h` wind, `is_day 1`. Daily codes for the next week: `3, 51, 63, 80, 80, 80, 3` (overcast, drizzle, rain, showers).

## Field notes and gotchas

- **Snow probability is not a field.** Open-Meteo gives `snowfall` (cm per hour), `snow_depth` (m), `weather_code` and `precipitation_probability` (%). Derive "chance of snow" as `precipitation_probability` gated on a snow-capable `weather_code` (71-77, 85, 86) and a temperature near or below freezing. Snow in Yokohama is rare; the sample week is all zeros, which is expected, not a bug.
- `precipitation_probability` was never null in the sample but is model-dependent; treat null as "unknown", not 0.
- `visibility` is model-grid visibility, not fog at street level. Use it as a hint for the fog state, not a hard trigger.
- `current.time` is a 15-minute slot (`2026-12-05T08:45`, `interval: 900`), while hourly slots are on the hour. Do not compare them directly.
- `best_match` (the default model) mixes ECMWF/DWD/JMA per region. It is fine for gameplay; pin a model only if the forecast must be reproducible.
- Times are local with no offset. `DateTime.Parse` with `InvariantCulture` plus an explicit `Asia/Tokyo` zone, or parse as `DateTimeKind.Unspecified` and treat it as JST.

## Mapping to `WeatherState`

`WeatherCodeMapper` already covers the WMO table; P5-04 owns the final mapping and thresholds.

| WMO code | State |
| --- | --- |
| 0 | Clear |
| 1, 2, 3 | Cloudy |
| 45, 48 | Fog |
| 51-57, 61-67, 80-82 | Rain |
| 71-77, 85, 86 | Snow |
| 95-99 | Thunderstorm |

`HeavyRain` is not produced by the code table alone. Derive it from `precipitation` or `precipitation_probability` thresholds in P5-04 (for example hourly rain >= 4 mm or probability >= 80 % with code 63/65/82).

## Terms and limits (verified 2026-12-04)

- Free API is **non-commercial only**: < 10,000 calls/day, < 5,000/hour, < 600/minute, < 300,000/month, CC BY 4.0.
- The prototype qualifies as non-commercial. A public or commercial build needs an API subscription (`customer-api.open-meteo.com` + key) or a switch to a self-hosted/cached source.
- Attribution required: `Weather data by Open-Meteo.com (CC BY 4.0)` on the credits screen (P1-13, P9-05).
- Free tier applies rate limits per IP/application. Never poll per frame or per player: one fetch per region, shared by the session.

## Integration constraints for P5-02/P5-03/P5-16

- Fetch on a background thread, cache the full response, refresh every 15-30 minutes. Gameplay reads the cache only.
- Persist the last good response to `Saved/` so a cold start without network still has weather (P5-03).
- Treat any non-200, timeout or malformed payload as "keep last good data", then fall back to the bundled offline dataset (P5-16).
- Validate array lengths before indexing: `hourly.time` and each hourly series must match, `daily.time` and each daily series must match.
- Latitude/longitude come from the active region asset (P4-02), not a constant.

## Open items

- [ ] Confirm a paid tier or self-hosted fallback before any commercial/public release.
- [ ] P5-04: decide `HeavyRain` thresholds from real Yokohama rain events.
- [ ] P5-03: capture one real response as the bundled offline fallback dataset.
