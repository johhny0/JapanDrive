# Code and Content Conventions

Date: 2026-12-03
Status: active. Applies to every new file after this point.

## Code split rule (P0-07)

Use the smallest layer that can own the responsibility:

| Layer | Owns | Examples | Does not own |
| --- | --- | --- | --- |
| **C#** | Gameplay systems, simulation, data access, pure logic, UI logic | Vehicle specs, weather mapping, radio playlists, save schema, service wiring | Asset references that a designer should tune, level layout |
| **Blueprint** | Content wiring, tuning knobs, designer-facing assets | Actor composition, material parameters, animation setup, per-car tuning defaults | Core simulation rules, data parsing, save serialisation |
| **C++** | Engine-level glue and plugin requirements | UnrealSharp entry points, custom collision channels, engine patches | Gameplay rules that can live in C# |

Rules:

1. If it needs unit tests, it belongs in a pure C# project.
2. If a designer should change it without recompiling, expose it as a Blueprint property or a data asset.
3. If it is only needed because the engine or plugin has no C# binding, put it in C++ and keep it small.
4. Do not duplicate a rule in two layers. One layer owns it; the others read it.
5. Blueprint may call C# and C# may call Blueprint, but the call direction should follow ownership, not convenience.

## Repository layout

```
/Content/JapanDrive/Core          shared assets, materials, data assets
/Content/JapanDrive/Vehicles      car meshes, interiors, vehicle data
/Content/JapanDrive/Regions       one folder per region
/Content/JapanDrive/Weather       sky, weather materials, VFX
/Content/JapanDrive/Radio         radio UI, station definitions
/Content/JapanDrive/Audio         MetaSounds, SFX, mixes
/Content/JapanDrive/UI            HUD, menus
/Content/JapanDrive/Maps          playable maps and map-specific assets
/Script/JapanDrive/Core           pure C# core: services, logging, shared contracts
/Script/JapanDrive/Vehicles       pure C# vehicle data and handling maths
/Script/JapanDrive/Weather        pure C# weather mapping and state
/Script/JapanDrive/Radio          pure C# station and playlist models
/Script/JapanDrive/UI             pure C# view models and presentation data
/Script/JapanDrive/JapanDrive.Gameplay.csproj  UE-facing C# assembly
/Source                           thin C++ module plus target files
/Tests                            pure C# test projects (never loaded by UnrealSharp)
/Tools                            build, packaging and editor automation
```

Generated or imported region data lives under
`Content/JapanDrive/Regions/<RegionId>/Generated/` and is never hand-edited.
Region source data and overrides live outside `Content` (see `Docs/MAP_PIPELINE.md`).

## C# projects

| Project | Assembly | Purpose |
| --- | --- | --- |
| `Script/JapanDrive/Core/JapanDrive.Core.csproj` | `JapanDrive.Core` | Service locator, log abstraction, shared contracts. No UnrealSharp dependency. |
| `Script/JapanDrive/Vehicles/JapanDrive.Vehicles.csproj` | `JapanDrive.Vehicles` | Vehicle categories, specs and pure handling maths. |
| `Script/JapanDrive/Weather/JapanDrive.Weather.csproj` | `JapanDrive.Weather` | Weather codes, states and transitions. |
| `Script/JapanDrive/Radio/JapanDrive.Radio.csproj` | `JapanDrive.Radio` | Station, track and playlist models. |
| `Script/JapanDrive/UI/JapanDrive.UI.csproj` | `JapanDrive.UI` | View models and presentation data. |
| `Script/JapanDrive/JapanDrive.Gameplay.csproj` | `JapanDrive.Gameplay` | UnrealSharp actors, subsystems, components and engine adapters. |

The pure projects are referenced by the gameplay assembly. They must not import
`UnrealSharp.Shared.props`; keeping them free of engine types is what makes them
testable without the editor.

## Namespaces and file names

- Namespace matches the project and folder: `JapanDrive.Core`, `JapanDrive.Core.Logging`,
  `JapanDrive.Weather`, `JapanDrive.Radio`.
- File name matches the primary type: `WeatherCodeMapper.cs`.
- UnrealSharp types keep the Unreal prefix convention:
  - `A<Name>` for `AActor`
  - `U<Name>` for `UObject`, components and subsystems
  - `I<Name>` for interfaces
- Pure C# types use normal .NET naming: `VehicleProfile`, `RadioStation`,
  `WeatherState`.
- One public top-level type per file unless the types are a tiny closed set.

## Asset naming

| Prefix | Asset type | Example |
| --- | --- | --- |
| `L_` | Level / map | `L_Yokohama` |
| `LS_` | Level sequence | `LS_Intro` |
| `BP_` | Blueprint | `BP_VehicleSpawner` |
| `WBP_` | Widget Blueprint | `WBP_Hud` |
| `DA_` | Data asset | `DA_RegionYokohama` |
| `DT_` | Data table | `DT_VehicleSpecs` |
| `M_` / `MI_` | Material / material instance | `M_RoadWet`, `MI_RoadWet_01` |
| `SM_` | Static mesh | `SM_LandmarkTower` |
| `SK_` | Skeletal mesh | `SK_Silvia` |
| `T_` | Texture | `T_RoadAsphalt_D` |
| `P_` | Particle system / Niagara | `P_Rain` |
| `S_` | Sound wave / cue | `S_RainLoop` |
| `MS_` | MetaSound | `MS_EngineSilvia` |

## Region and map naming

- Region id: lowercase kebab case with prefecture code, for example
  `jp-14-yokohama`.
- Region content folder: Pascal case, for example
  `Content/JapanDrive/Regions/JP14_Yokohama`.
- World Partition data layers: `DL_Roads`, `DL_Buildings`, `DL_Terrain`,
  `DL_Props`, `DL_Water`.
- HLOD layers: `HLOD_<Region>_<Purpose>`.
- Generated tiles: `Tile_<x>_<y>` in the region's `Generated` folder.

## Validation and tooling

- Pure logic is tested under `/Tests`.
- Editor automation lives under `/Tools/Python`.
- Build and packaging entry points live under `/Tools`.
- A tool that writes content must be deterministic and safe to re-run.
