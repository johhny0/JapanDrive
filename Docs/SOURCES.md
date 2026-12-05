# Data Sources and Licensing Audit (P0-12)

Date: 2026-12-02
Status: first pass. Every source below must be re-checked at the exact dataset version we download, and the result stored in `Docs/LICENSES/`.

## What a source must satisfy

1. Commercial use allowed, or at least redistribution inside a free prototype.
2. Attribution compatible with an in-game credits screen.
3. No share-alike obligation on the game binary (or a plan we accept).
4. Geometry usable for a 1:1 map: correct datum, sub-10 m positional accuracy, road topology.
5. Coverage of Yokohama.

## Verdict table

| Source | Provides | Licence | Attribution | Ship in a game? | Verdict |
| --- | --- | --- | --- | --- | --- |
| **PLATEAU** (MLIT) | 3D buildings LOD1/LOD2, CityGML / FBX / OBJ / GLB, city furniture | **CC BY 4.0** (some layers ODbL / ODC-BY) | Yes: title, author, link, licence, changes | Yes | **Primary building source** |
| **National Land Numerical Information** (MLIT, `nlftp`) | Road centrelines N13 with class and width, land use, water, railways | **CC BY 4.0** ("some restrictions" on a few layers: read per layer) | Yes, with title and link | Yes | **Primary road topology** |
| **GSI Tiles** (Geospatial Information Authority) | DEM 5 m / 10 m, ortho photos, coastline, land condition | PDL 1.0, CC BY 4.0-compatible; attribution only | Yes: "Source: GSI" + link to tile list | Yes | **Primary terrain and ground texture** |
| **OpenStreetMap** | Road names, one-way, lanes, POIs, turn restrictions | **ODbL 1.0** | Yes, and share-alike on derived databases | With care | **Enrichment only** (see below) |
| **Sentinel-2** (ESA / Copernicus) | 10 m multispectral, perfect for regional ground colour | Free and open, attribution | Yes | Yes | Reference / far-field only |
| **Landsat** (USGS) | 30 m imagery | Public domain | No | Yes | Reference only |
| **JMA** | Official forecasts and warnings | Japanese government standard terms, attribution | Yes | Yes, but see weather note | Backup for weather |
| **Open-Meteo** | Hourly forecast, free tier | CC BY 4.0 + API terms | Yes | Yes | **Weather source** (already chosen) |

## Rejected or restricted

| Source | Why |
| --- | --- |
| Google Maps / Google Earth tiles and 3D data | Terms prohibit extracting, caching or using content to build maps and 3D models. |
| Bing Maps, Apple Maps, Naver Maps | Same class of restriction. |
| Mapbox / MapTiler tiles | Licence required for offline and game use; not free. |
| Zenrin, Increment P (commercial Japanese map data) | Paid licence, out of scope for a prototype. |
| Google Street View | Explicitly prohibited for deriving geometry or textures. |
| Random Sketchfab / TurboSquid models | Per-model licences; cannot be assumed redistributable. |

## The OSM share-alike problem

ODbL is not a simple attribution licence:

- A **Produced Work** (the rendered game world as the player sees it) only needs attribution.
- A **Derivative Database** (a structured extract of OSM data we redistribute) must itself be offered under ODbL.

A packaged level containing road geometry traced from OSM can be argued to be a derivative database. That is a legal grey zone we should not enter for the core map.

**Decision:** build the base map from CC BY 4.0 government data (PLATEAU + National Land Numerical Information + GSI), and use OSM only for:

- enrichment fields (names, lane counts, one-way flags) that we store in our own schema, and
- cross-checking topology during QA.

If we ever ship an OSM-derived database, we publish that extract under ODbL alongside the build. This is recorded as a constraint on the import pipeline (P4-04).

## Coordinate reference systems

- National datum is **JGD2024** since 2025-04-01. JGD2011 is still what most tooling and PLATEAU releases use.
- The shift between JGD2011 and JGD2024 is centimetre-scale and irrelevant at our tolerance (< 1 % distance error).
- Working projection: **Japan Plane Rectangular CS zone IX, EPSG:6677** (JGD2011), then a local tangent plane centred on Yokohama.
- Keep the source datum in metadata for every imported dataset; do not silently mix datums.

## Attribution strings to ship

| Source | Required text |
| --- | --- |
| OpenStreetMap | `© OpenStreetMap contributors` + link to `openstreetmap.org/copyright` |
| PLATEAU | `3D City Model (Project PLATEAU), Ministry of Land, Infrastructure, Transport and Tourism, CC BY 4.0` + link + "modified and converted for this game" |
| National Land Numerical Information | `Source: National Land Numerical Information, MLIT, CC BY 4.0` + link + "modified" |
| GSI | `Source: Geospatial Information Authority of Japan` + link to the GSI tile list |
| Sentinel-2 | `Contains modified Copernicus Sentinel data` |

CC BY 4.0 requires stating that changes were made. The credits screen must say the data was "reprojected, simplified and converted to a game engine format".

## Also check before shipping (not map data)

- **Building and landmark designs** - the Landmark Tower, Cosmo Clock 21 and similar are architectural works and registered trademarks. Fine for an internal prototype, needs review before any public build.
- **Car badges** - see ADR-0004.
- **Vehicle models** - `"GTR-r34"` by Arjun.JS, [Sketchfab](https://skfb.ly/o6HqU), **CC BY 4.0** ([licence](https://creativecommons.org/licenses/by/4.0/)), source `Content/JapanDrive/Vehicles/Source/gtr-r34.glb`. Imported into Unreal and re-materialised. Credit line: `"GTR-r34" by Arjun.JS, CC BY 4.0`.
- **Fonts** - use SIL OFL only, and list them in the credits.
- **Music** - see ADR-0003 and `Docs/AUDIO_LICENSES.md` (Phase 6).

## Open items

- [ ] Confirm the exact PLATEAU dataset version for Yokohama (LOD1 vs LOD2 coverage, texture availability) and download it.
- [ ] Read the per-layer restrictions on National Land Numerical Information before using anything beyond the road layer.
- [ ] Confirm which GSI tile layers are plain attribution and which are 基本測量成果 requiring an application.
- [x] Confirm Open-Meteo's terms for a shipped game (free tier is for non-commercial use; check the paid tier). **Done 2026-12-04: free tier is non-commercial only, CC BY 4.0; paid subscription required for a commercial build. See `Docs/WEATHER-API.md`.**
- [ ] Store the downloaded dataset version, date and licence snapshot in `Docs/LICENSES/`.
