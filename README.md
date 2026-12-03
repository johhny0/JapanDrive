# JapanDrive

An open-world driving prototype built in Unreal Engine with C# gameplay code.

**Concept:** free-roam driving with no missions, no car upgrades and no progression. Pick a car, drive around a real-world-accurate Japan, listen to the radio, and experience live weather and time of day for the current location.

**Reference points:** Forza Motorsport 6 (driving feel, car handling, presentation) and Need for Speed: Underground 2 (open-world cruising, night atmosphere, radio culture).

## Scope of the prototype

| Area | Decision |
| --- | --- |
| Engine | Unreal Engine 5.8 (see `Docs/TASKS.md`, P0-01) |
| Gameplay code | C# via UnrealSharp, with a thin C++ layer where required |
| Map | 1:1 real-world scale, built region by region. First region: Yokohama, Japan |
| Map structure | Modular region packs so new prefectures can be added without rework |
| Cars | 3 Nissan cars: Silvia (drift), Skyline (race), GT-R R35 (high power). Real names for the prototype only, fictional before any public build |
| Gameplay | Free roam only. No missions, no upgrades, no economy |
| Weather | Live weather + Japan Standard Time for the current location, with manual override |
| Audio | Full vehicle SFX set plus an in-car radio playing a bundled royalty-free soundtrack, switchable between stations |

## Documentation

- [`Docs/TASKS.md`](Docs/TASKS.md) - full demand broken down into small, ordered tasks with milestones, risks and decisions.
- [`Docs/PRODUCT_BRIEF.md`](Docs/PRODUCT_BRIEF.md) - what v0.1 is, what it is not, and how success is measured.
- [`Docs/SOURCES.md`](Docs/SOURCES.md) - map data and licensing audit (PLATEAU, MLIT, GSI, OSM).
- [`Docs/CSHARP-BINDING.md`](Docs/CSHARP-BINDING.md) - UnrealSharp vs UnrealCSharp, decision and spike plan.
- [`Docs/MAP_PIPELINE.md`](Docs/MAP_PIPELINE.md) - how geodata becomes a driveable 1:1 Unreal world.
- [`Docs/SETUP.md`](Docs/SETUP.md) - machine setup, verified versions and verification commands.
- [`Docs/ADR/`](Docs/ADR/README.md) - architecture decision records (engine version, C# binding, audio source, car branding, map scale).

## Repository layout (target)

```
/Content/JapanDrive/Core          # shared assets, materials, data assets
/Content/JapanDrive/Vehicles      # car meshes, interiors, vehicle data
/Content/JapanDrive/Regions       # one folder (or plugin) per region/province
/Content/JapanDrive/Weather       # sky, weather materials, VFX
/Content/JapanDrive/Radio         # radio UI, station definitions
/Content/JapanDrive/Audio         # MetaSounds, SFX, mixes
/Content/JapanDrive/UI            # HUD, menus
/Source                           # C++ module (thin) + C# project
/Docs                             # design and technical docs
```

## Status

Pre-production. Scope and technology decisions recorded in `Docs/ADR/`. The toolchain is installed, the UE 5.8 project is created and both the native and managed modules build. Next gate: the C# spikes (P0-04 to P0-06) in `Docs/TASKS.md`.
