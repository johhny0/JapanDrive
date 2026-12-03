# Map Pipeline Design (Phase 4)

Date: 2026-12-02
Status: design draft for review. Implements P4-01 through P4-09.

## Goal

Turn open geodata into a driveable, 1:1 Unreal world, deterministically, for one district at a time, with a pipeline that does not need a rewrite when the second province arrives.

## Principles

1. **Data in, content out.** Generated content is never hand-edited. Fixes go into the source data or the override files, then the tile is rebuilt.
2. **The ETL is offline and in Python.** Heavy geospatial work never runs inside the editor.
3. **The importer is dumb.** It reads intermediate files and spawns actors. No geospatial logic in Unreal.
4. **Deterministic.** Same inputs, same bytes out. Seeded procedural detail, pinned dataset versions.
5. **Validated by machines.** A tile that fails validation never reaches the editor.

## Architecture

```
 raw/                     etl/ (Python)                build/                  Unreal (C# importer)
 PLATEAU CityGML  ──┐                              ┌── region.json ──┐
 MLIT N13 roads   ──┤   ingest -> normalise        ├── graph.json    ├──> spawn splines, meshes,
 GSI DEM / ortho  ──┼─> project -> build graph ───>├── tiles/*.glb   ├──> set data layers,
 OSM PBF (enrich) ──┤   generate -> tile           └── rasters/*.r16 ┘    build World Partition
 GSI coastline    ──┘   validate                                          cells + HLOD
```

Three artefacts cross the boundary: `region.json` (the contract), `graph.json` (topology), and per-tile geometry plus rasters. Everything else is intermediate.

## Coordinates

| Layer | Value |
| --- | --- |
| Source CRS | JGD2011, Japan Plane Rectangular CS IX, EPSG:6677 |
| Source units | metres |
| Working frame | Local tangent plane at the region origin (Yokohama Station) |
| Engine units | Unreal centimetres, 1 m = 100 uu |
| Region origin | `35.4657 N, 139.6222 E` (Yokohama Station), stored in `region.json` |

Rules:

- One 4x4 matrix converts metres to Unreal units, and it exists in exactly two places: the ETL exporter and `RegionTransform.cs`. Both read the same constants from `region.json`.
- A right-handed geographic frame mapped into Unreal's left-handed axes is a reflection. The reflection is correct as long as geometry, normals **and** triangle winding are all transformed once. Never "fix" a mirrored coastline by negating a second axis.
- Do not reason about winding in the abstract. Assert it on a fixture (see validation V4).

## Data model

Canonical JSON, one file per layer, schema versioned in `schemas/`.

```json
// road
{
  "id": "n13-6.2.1-44812",
  "source": "n13",
  "class": "national",
  "name": "国道1号",
  "lanes_fwd": 2,
  "lanes_back": 2,
  "width_m": 14.0,
  "oneway": false,
  "bridge": false,
  "tunnel": false,
  "surface": "asphalt",
  "speed_kph": 50,
  "geometry": [[-120.5, 340.2], [12.0, 341.8]],
  "z_source": "dem5a"
}
```

```json
// junction
{
  "id": "j-0912",
  "kind": "cross|t|roundabout|slip",
  "node": [120.5, 340.2],
  "incoming": ["n13-...", "n13-..."],
  "control": "signal|yield|none"
}
```

Buildings, water, land use and props follow the same pattern: stable id, source, geometry, attributes, source dataset.

Conflict resolution:

| Field | Winner |
| --- | --- |
| Geometry, topology | MLIT N13 (CC BY 4.0) |
| Lane counts, one-way, names, turn restrictions | OSM, as enrichment into our schema |
| Building mass and height | PLATEAU |
| Terrain | GSI DEM |
| Manual corrections | `regions/<id>/overrides/*.yaml`, highest priority, always reviewed |

## Pipeline stages

### 1. Acquire (`make fetch`)

Download pinned dataset versions, verify checksums, write `Data/raw/manifest.json` with dataset, version, date, licence and URL. Raw data is never committed; the manifest and the fetch script are.

**Accept:** a clean machine reproduces the identical raw set from the manifest.

### 2. Ingest and normalise

Parse CityGML, GML/GeoJSON, GeoTIFF, PBF. Reproject to EPSG:6677. Emit canonical layer files.

**Accept:** row counts match the source within the expected range, no null geometry, every feature has a source id.

### 3. Build the road graph

- Snap endpoints within 1.0 m; merge duplicates; keep a stable node id derived from coordinates.
- Infer topology where N13 lacks it. National and prefectural roads are reliable; municipal coverage must be verified per region.
- Derive lanes from the N13 width class unless OSM provides them: `lanes = clamp(round(width / 3.25), 2, 8)`.
- Detect junctions from graph degree and geometric proximity.
- Detect roundabouts as one-way cycles.
- Apply overrides last.

**Accept:** every drivable edge is connected to the network; zero orphan components larger than 50 m.

### 4. Generate geometry

| Asset | Method |
| --- | --- |
| Road ribbon | Centreline spline, lane offsets, curbs, sidewalks; 3 quad strips per lane; UVs in metres |
| Junction | Buffer and union incoming edges, then cut lane markings |
| Bridge / tunnel | Elevation from source flags; tunnel = cut terrain, bridge = deck plus piers |
| Terrain | DEM 5 m resampled to 2 m heightfield, corridor conformed under roads with a 10 m blend |
| Buildings | PLATEAU LOD2 with textures in the slice core, LOD1 elsewhere, 3-box procedural fallback for gaps |
| Water | Coastline polygon plus sea plane at 0 m, harbour walls |
| Props | Seeded placement: lights every 30 m, signs at junctions, vending machines and konbini at POIs |

Japan specifics baked into the generator: left-hand traffic, lane ordering per direction, stop lines on the approach side, no right turns across oncoming traffic in junction templates.

**Accept:** a random 1 km² fixture renders without holes, inverted normals or floating geometry.

### 5. Tile and export

- Grid: **512 m x 512 m**, anchored to the region origin, ids `tile_<ix>_<iy>`.
- Clip geometry at cell borders with a 5 cm overlap; roads split at the border keep the shared node id.
- Per tile: `mesh.glb`, `collision.glb`, `props.json`, `terrain.r16`.
- Content hash per tile in `build/index.json`; `make tiles --changed` rebuilds only what moved.

**Accept:** neighbouring tiles assemble with no visible seam and no duplicate road segments.

### 6. Import into Unreal

A C# editor commandlet that, per tile:

- spawns road spline actors and mesh actors under `Content/JapanDrive/Regions/<Region>/Generated/Tile_<x>_<y>/`,
- assigns data layers `DL_Roads`, `DL_Buildings`, `DL_Terrain`, `DL_Props`, `DL_Water`,
- assigns physical materials (asphalt, concrete, grass, gravel, snow, wet variants),
- sets World Partition cell and HLOD layer,
- writes `Generated/manifest.json` for the tile.

**Accept:** re-running the importer on an unchanged tile deletes and recreates it with identical counts.

### 7. Validate (`make validate`)

Runs without Unreal. Fails the build.

| Check | Threshold |
| --- | --- |
| V1 Graph connectivity | 100 % of drivable edges connected |
| V2 Geometry sanity | no NaN, no zero-length edges, max grade 15 %, min radius per road class |
| V3 Terrain clearance | road surface never more than 0.5 m below terrain |
| V4 Geographic truth | 4 landmark pairs within 1 % distance and 1 deg bearing; coastline area within 2 % |
| V5 Seams | cross-tile node ids match, geometry gap < 5 cm |
| V6 Budgets | per-tile triangle, draw call, texture and file-size budgets |
| V7 Licence manifest | every dataset in use has an entry with licence and version |

V4 is the test that catches the classic mirroring bug: pick two landmarks with an obvious bearing (Yokohama Station to Yamashita Park is south-east) and assert the direction.

## World Partition mapping

| Setting | Value |
| --- | --- |
| Cell size | 512 m |
| Loading range (props, buildings) | 3 cells (~1.5 km) |
| Loading range (roads, terrain) | 6 cells (~3 km) |
| HLOD | 4x4 cell blocks, merged mesh plus impostors |
| Distant view | region-level impostor ring to 10 km |
| One File Per Actor | on, so generated actors diff per file |
| Data layers | per content type, so a QA pass can load roads only |

## Budgets (per 512 m tile, LOD0)

| Metric | Budget |
| --- | --- |
| Triangles | 300k (1.2M per km²) |
| Draw calls | 150 |
| Texture memory | 512 MB |
| Generated uassets | 40 MB |
| Import time | 2 s |
| Streaming load | async, no hitch over 16 ms |

Budgets are targets to validate on the fixture, not guarantees. Adjust once measured, then freeze.

## Tooling

| Layer | Choice | Why |
| --- | --- | --- |
| ETL | Python 3.12, GDAL, Shapely, pyproj, networkx, numpy, trimesh | Mature geospatial stack, scriptable, testable |
| Mesh export | glTF 2.0 | Unreal imports it natively, text-inspectable |
| Importer | C# (UnrealSharp) editor commandlet | Same language as gameplay, no C++ build loop |
| Validation | pytest + a golden fixture | Fast, runs in CI without the editor |

## Region contract

Adding a province means adding a folder, not changing code:

```
regions/jp-14-yokohama/
  region.json          # id, name, origin, bounds, timezone, weather point, dataset pins
  overrides/           # reviewed manual corrections
  sources.yaml         # which datasets, which layers, which dates
```

`region.json` is what the game reads at runtime to place the region, the weather query and the radio station list.

## Risks

| Risk | Mitigation |
| --- | --- |
| PLATEAU coverage gaps inside the slice | Procedural extrusion fallback, flagged in the tile manifest |
| N13 width classes too coarse for lane layout | Cross-check against ortho imagery, record corrections as overrides |
| Municipal road coverage incomplete | Detect dead ends, compare against OSM, fill via overrides |
| Mirror or winding bug | V4 bearing test plus a visual fixture check |
| Tile seams | Shared node ids, 5 cm overlap, V5 check |
| Streaming cost | 512 m cells, HLOD, budgets, async load |
| Content size | Tiled delivery, texture budgets, no unbounded uniqueness |
| Licence drift on a dataset update | Licence snapshot per download in `Data/raw/manifest.json` |

## Delivery sequence

| Step | Tasks | Output |
| --- | --- | --- |
| 1. Skeleton | P4-01, P4-02, P4-03 | Coordinates, region contract, plugin packaging |
| 2. Ingest | P4-04 | Canonical layers + road graph for the slice |
| 3. Roads | P4-05, P4-06 | Driveable ribbon network with junctions |
| 4. Terrain and water | P4-07 | 1:1 heightfield and coastline |
| 5. Buildings | P4-08 | PLATEAU city massing |
| 6. Collision | P4-09 | Drivable surfaces and blocking geometry |
| 7. Validation | P4-16, P4-17 | Automated gate + 1:1 proof |

**Acceptance for Phase 4:** a tester drives from Yokohama Station to Yamashita Park along real roads, and V1-V7 pass for every tile in the slice.
