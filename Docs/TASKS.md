# JapanDrive - Master Task List

Every task is intentionally small (roughly 0.5 to 3 days) so the project can be built incrementally.
Tick a box when the task meets its own acceptance note.

**Effort legend:** `S` = under 1 day, `M` = 1-3 days, `L` = over 3 days (split before starting).

---

## Milestones

| Milestone | Deliverable | Phases |
| --- | --- | --- |
| **M0 - Green light** | Technology proven, scope locked, legal risks understood | 0 |
| **M1 - Engine running** | UE project builds and packages with C# gameplay code | 1 |
| **M2 - It drives** | 3 cars drive and feel good on a greybox track | 2 |
| **M3 - It sounds alive** | Engine, tires, wind, impacts and radio buses working | 3 |
| **M4 - It looks like Yokohama** | 1:1 Yokohama slice streamed and driveable | 4 |
| **M5 - It is alive** | Live Japan time + weather, all 4 states, affecting grip | 5 |
| **M6 - It has a radio** | In-car radio with royalty-free stations and switchable playlists, no network needed | 6 |
| **M7 - Vertical slice (v0.1)** | Menu -> car select -> Yokohama -> weather -> radio, packaged | 7-9 |

**Long pole:** Phase 4 (map). Start it as early as possible and run it in parallel with Phases 2-3.

---

## Phase 0 - Decisions and validation spikes

Goal: remove every unknown that could invalidate months of work. Nothing here is throwaway except the spikes.

- [x] **P0-01** Confirm engine version. `M` - UE 5.9 exists only as a Preview (Nov 2026, full release planned 2027). Pin **UE 5.8** as the production version and record it in an ADR. Re-evaluate 5.9 after its full release. **Done: ADR-0001.**
- [x] **P0-02** Evaluate C# binding options for UE 5.8. `M` - UnrealSharp (active, .NET 10, UE 5.6-5.8) vs UnrealCSharp vs C++/Blueprint only. Produce a short comparison and pick one. **Done: `Docs/CSHARP-BINDING.md` - UnrealSharp, pending spikes.**
- [x] **P0-03** Install toolchain: UE 5.8, Visual Studio with the game C++ workload, .NET 10 SDK. `S` - **Done: UE 5.8.4, VS 2026 with the NativeGame workload, .NET SDK 10.0.404, UnrealSharp submodule and a built native + managed project. See `Docs/SETUP.md`.**
- [x] **P0-04** Spike: build UnrealSharp against UE 5.8 and spawn a C# actor that moves. `M` - proves the whole premise. **Done: `ASpikeActor` spawns, ticks and moves; see `Docs/SETUP.md`.**
- [x] **P0-05** Spike: C# <-> Blueprint <-> C++ interop (call BP from C#, expose C# class as BP base, call C++ from C#). `M` **Done: `BP_SpikeActor` overrides the C# event and C# calls `USpikeInteropLibrary`; see `Docs/SETUP.md`.**
- [x] **P0-06** Spike: package a Windows Shipping build that contains C# assemblies and the plugin. `L` - this is where C#-in-UE usually breaks; resolve before P1. **Done: `Tools/Package-Windows.ps1` produces `Saved/Build/Windows/JapanDrive` with managed assemblies; see `Docs/SETUP.md`.**
- [x] **P0-07** Define the code split rule: C# for gameplay/systems, Blueprint for content wiring and tuning, C++ only for plugin-required glue. `S` - write it down. **Done: `Docs/CODE_CONVENTIONS.md`.**
- [ ] **P0-08** Verify editor debugging: breakpoints in C#, hot reload, console/log output. `M` **Partial 2026-12-04: symbols and log output verified, hot reload already shown by P1-04; VS attach/breakpoint steps in `Docs/SETUP.md`, one breakpoint hit left to confirm interactively.**
- [x] **P0-09** Set up `Docs/ADR/` (architecture decision records) with the first two decisions (engine version, C# approach). `S` **Done: 5 ADRs.**
- [x] **P0-10** Map scale decision: commit to 1:1 real-world scale in one continuous coordinate space with tiered detail. `S` - see "Map reality check" below. **Done: ADR-0005.**
- [x] **P0-11** Define the v0.1 map slice: **Minato Mirai 21 + Kannai + Yamashita Park + Yokohama Station** (Naka-ku / Nishi-ku). `S`
- [x] **P0-12** Data source audit and licensing: OpenStreetMap (ODbL, attribution required), PLATEAU 3D city models (MLIT, check Yokohama coverage and terms), GSI elevation tiles, satellite imagery (most providers forbid game use). `M` - produce an attributed source list. **Done: `Docs/SOURCES.md`.**
- [x] **P0-13** Record the branding decision: real manufacturer names and badges are allowed in the internal prototype only, and must be replaced with fictional names before any public build. `S` **Done: ADR-0004.**
- [x] **P0-14** Soundtrack licensing plan: choose the license model (CC0, CC-BY, paid royalty-free library), confirm in-game and redistribution rights, and define the attribution requirement. `S` **Done: `Docs/AUDIO_LICENSES.md` - CC0 preferred, CC BY 4.0 allowed with credit; every track must permit commercial use, bundled redistribution and modification; per-track proof checklist and generated attribution defined.**
- [x] **P0-15** Weather API spike: query Open-Meteo for Yokohama (35.4437 N, 139.6380 E) including `timezone=Asia/Tokyo`, hourly forecast, snow probability. `S` **Done: `Docs/WEATHER-API.md` - live 200 response verified (168 hourly slots, JST, `snowfall`/`snow_depth`/`precipitation_probability`), field units, WMO mapping, free-tier terms and integration constraints recorded.**
- [x] **P0-16** Performance target definition: 1080p/60 on the reference GPU, 4K/60 on high-end, 16 GB RAM floor, SSD required. `S` **Done: `Docs/PERFORMANCE.md` - targets, pinned reference machine (Ryzen 7 9800X3D / RX 7600 8 GB / 32 GB / SATA SSD), minimum platform, fixed test conditions, frame/memory/IO budgets and measurement method.**
- [x] **P0-17** Write the one-page product brief (what v0.1 is and is not) and get it approved. `S` **Done: `Docs/PRODUCT_BRIEF.md` (approval pending).**

### Map reality check (input for P0-10)

- Yokohama = **437 km2**. Forza Horizon 5 is roughly 107 km2, so a full Yokohama is about 4x that.
- 1:1 is achievable **as geometry**, but only with tiered detail: full detail along drivable roads and landmarks, low detail elsewhere, streamed by World Partition.
- Never ship without streaming. A single seamless level of this size will not load or run.
- Use Japan Plane Rectangular Coordinate System zone IX (EPSG:6677) or a local tangent plane anchored at Yokohama for metric accuracy, then convert to UE centimetres. LWC handles the precision.

---

## Phase 1 - Project foundation

Goal: a clean, versioned project where a C# feature can be added, debugged and packaged in one afternoon.

- [x] **P1-01** Create the UE 5.8 project from the Vehicle template with World Partition, Lumen and Nanite enabled. `S` **Done: `EngineAssociation` 5.8, `ChaosVehiclesPlugin` on, Vehicle template assets and maps under `Content/VehicleTemplate/`; `L_Yokohama` is partitioned (external actors + RuntimeHash), `r.Nanite.ProjectEnabled=True`, Lumen GI/reflections via `r.DynamicGlobalIlluminationMethod=1` / `r.ReflectionMethod=1` on DX12.**
- [x] **P1-02** Initialise Git with Git LFS; add UE and .NET ignore rules (`Binaries/`, `Intermediate/`, `Saved/`, `DerivedDataCache/`, `bin/`, `obj/`). `S` **Done: repo on `main`, LFS installed locally.**
- [x] **P1-03** Create the folder structure defined in `README.md` and an asset/class naming convention doc. `S` **Done: `Docs/CODE_CONVENTIONS.md` and `Content/JapanDrive/*` folders.**
- [x] **P1-04** Integrate UnrealSharp: plugin, C# project, build scripts, hot reload verified. `M` **Done: editor hot reload reports ready; `BuildUserSolution` and packaged Shipping builds load `JapanDrive.Gameplay.dll`; see `Docs/SETUP.md`.**
- [x] **P1-05** Create the core C# assembly layout: `JapanDrive.Core`, `.Vehicles`, `.Weather`, `.Radio`, `.UI`. `S` **Done: five pure projects plus the UE-facing `JapanDrive.Gameplay` project.**
- [x] **P1-06** Add a lightweight service locator plus structured logging wrapped around UE_LOG. `S` **Done: `ServiceLocator`, `JdLog`, `UnrealJdLogger`; bootstrap log verified in game.**
- [x] **P1-07** Create `GameInstance` subsystem and world subsystem bootstraps in C#. `S` **Done: `UJapanDriveGameInstanceSubsystem` owns the bootstrap sequence, `UJapanDriveWorldSubsystem` hooks world init/begin-play; both verified in a headless `L_Spike` run.**
- [x] **P1-08** Settings + save system: `UGameUserSettings` wrapper, JSON save file, versioned schema. `M` **Done: `ProfileService` + `SaveFileStore` (atomic JSON, schema v1) loaded by the game-instance subsystem; `UnrealUserSettings` applies display settings. Verified headless: `Saved/profile.json` written and 31 tests pass.**
- [x] **P1-09** Enhanced Input setup: input mapping contexts per mode, device auto-detection (keyboard/mouse, gamepad, wheel + pedals). `M` **Done: `IA_*` actions and `IMC_Driving_{KeyboardMouse,Gamepad,Wheel}` + `IMC_Menu` under `Content/JapanDrive/Input` (generated by `Tools/Python/create_input_assets.py`); `UnrealInputRouter` applies the context on world begin play and polls the most recently used device. Verified headless: `IMC_Driving_KeyboardMouse` applied, 4 contexts load with 10-11 mappings each.**
- [ ] **P1-10** Debug toolkit: console commands (`jd.weather`, `jd.car`, `jd.tp`), on-screen debug HUD, `stat` presets. `S`
- [x] **P1-11** Unit test harness for C# (xUnit or NUnit) covering pure logic only (weather mapping, unit conversion). `S` **Done: `Tests/JapanDrive.Tests`, 21 tests passing.**
- [ ] **P1-12** Local build script: one command that compiles C# and packages a Development build. `M`
- [ ] **P1-13** Add the third-party attribution screen skeleton (OSM, PLATEAU, audio, fonts). `S`

---

## Phase 2 - Driving core

Goal: three cars that feel distinct and are fun to drive, on a greybox track. This is the heart of the prototype.

### Vehicle setup

- [ ] **P2-01** Create the C# vehicle pawn on top of Chaos Vehicles (`WheeledVehiclePawn`). `M`
- [ ] **P2-02** Physics setup pass 1: mass, centre of mass, wheel radius, suspension travel/stiffness, anti-roll bars. `M`
- [ ] **P2-03** Powertrain setup: torque curve, gear ratios, final drive, clutch, differential, rev limiter per car. `M`
- [ ] **P2-04** Tyre model tuning: lateral/longitudinal friction curves, peak slip, load sensitivity, temperature window. `L`
- [ ] **P2-05** Create a `VehicleSpec` data asset (C# + Blueprint readable) and author 3 entries. `S`

### The three cars

- [ ] **P2-06** Car A - drift RWD (Nissan Silvia class): light, short wheelbase, snappy rear, limited-slip diff. `M`
- [ ] **P2-07** Car B - race AWD (Nissan Skyline class): heavier, strong mid-range, high mechanical grip. `M`
- [ ] **P2-08** Car C - high-power AWD (GT-R R35 class): huge torque, launch control, stability electronics. `M`
- [ ] **P2-09** Define and expose the differentiation stats (mass, power, drivetrain, grip, drift bias) for the car-select screen. `S`

### Handling feel

- [ ] **P2-10** Arcade assist layer: stability control, counter-steer assist, auto-clutch, drift-friendly throttle mapping. `L`
- [ ] **P2-11** Handbrake and drift entry: rear grip reduction, throttle-induced oversteer, drift angle feedback. `M`
- [ ] **P2-12** Transmission behaviour: auto and manual, shift timing, downshift protection, rev-match blip. `M`
- [ ] **P2-13** Steering: speed-sensitive ratio, wheel/pad/keyboard curves, dead zone, force feedback output. `M`
- [ ] **P2-14** Braking: ABS-ish modulation, brake bias, handbrake rear lock. `M`

### Camera and feedback

- [ ] **P2-15** Camera rig set: chase (speed-based FOV and distance), hood, cockpit, bumper, orbit/free look. `M`
- [ ] **P2-16** Camera smoothing, spring arm collision, speed shake, curb/impact micro-shake. `M`
- [ ] **P2-17** Surface-aware grip: asphalt, concrete, grass, gravel, wet, snow via physical materials. `M`
- [ ] **P2-18** Impact handling: collision detection, speed penalty, sound trigger, simple damage state (no deformation). `S`
- [ ] **P2-19** Recovery: flip reset, stuck detection, return-to-road. `S`

### Test bed

- [ ] **P2-20** Greybox test map: straight, slalom, skidpad, drift loop, elevation change, wet/snow patches. `M`
- [ ] **P2-21** Telemetry debug overlay: speed, gear, RPM, slip angle, per-wheel load and slip. `S`
- [ ] **P2-22** Handling sign-off sheet: per-car checklist of understeer/oversteer balance, braking stability, drift controllability. `S`

**Gate M2:** all three cars can complete a lap, drift a corner, and recover from a spin without visual or physics breakage.

---

## Phase 3 - Audio

Goal: the car sounds better than it looks. Audio is cheap to add early and expensive to retrofit.

- [ ] **P3-01** Mix architecture: Master -> Music / Vehicle / Ambience / UI submixes, with a limiter on master. `S`
- [ ] **P3-02** Source license-clean engine recordings, or synthesise loops (idle, low, mid, high, limiter). `L`
- [ ] **P3-03** Engine MetaSound: RPM + throttle load crossfading layers, pitch and filter modulation. `L`
- [ ] **P3-04** Per-car engine character: Silvia (4-cyl, high revs), Skyline (6-cyl turbo), R35 (V6 twin-turbo). `M`
- [ ] **P3-05** Turbo and induction sounds: spool, blow-off valve, wastegate flutter. `M`
- [ ] **P3-06** Exhaust: backfire, overrun crackle, rev-limiter bounce. `M`
- [ ] **P3-07** Transmission foley: gear engagement, whine, differential whine at speed. `S`
- [ ] **P3-08** Tyre sounds: rolling, scrub, squeal, drift sustained, surface-dependent (asphalt/gravel/wet/snow). `M`
- [ ] **P3-09** Wind and road noise scaled by speed; interior muffling when in cockpit camera. `M`
- [ ] **P3-10** Suspension foley: bumps, bottoming out, gravel spray. `S`
- [ ] **P3-11** Impact sounds by material and severity; curb strikes; scrape. `M`
- [ ] **P3-12** Environment audio: city ambience, rain, thunder, snow dampening, tunnel reverb volumes. `M`
- [ ] **P3-13** Spatialisation: attenuation, occlusion, doppler for passing traffic and external sources. `M`
- [ ] **P3-14** Music ducking rules and car enter/exit audio transitions. `S`
- [ ] **P3-15** Loudness pass to a target (around -16 LUFS integrated for gameplay) and a limiter check. `S`
- [ ] **P3-16** Audio settings UI hookup (master, music, SFX, engine) persisted in save. `S`

**Gate M3:** driving with headphones, the car's state is readable by ear alone (speed, gear, grip, surface).

---

## Phase 4 - Map pipeline (Yokohama)

Goal: a reusable, data-driven pipeline where adding a new province is a content task, not an engineering task.

### Foundation

- [ ] **P4-01** Implement georeferencing: origin, projection (EPSG:6677 or local tangent plane), lat/lon -> UE world transform utility with unit tests. `M`
- [ ] **P4-02** Design the region module contract: a region data asset (bounds, origin, road graph, weather station, radio stations, POIs, spawn points). `M`
- [ ] **P4-03** Package regions as optional content plugins so each province can be enabled/disabled and streamed. `M`
- [ ] **P4-04** Road graph importer: OSM -> centre lines with lane count, width, one-way, bridge, tunnel, surface, speed limit. `L`
- [ ] **P4-05** Spline-based road mesh generator: lanes, markings, curbs, sidewalks, guardrails, junctions. `L`
- [ ] **P4-06** Junction generator: intersections, traffic islands, left-hand-drive lane logic (Japan drives on the left). `L`
- [ ] **P4-07** Terrain: heightmap from GSI elevation data, coastline, rivers and harbour water bodies. `L`
- [ ] **P4-08** Building generation: OSM footprints + heights; PLATEAU LOD1/LOD2 meshes where licensed and available. `L`
- [ ] **P4-09** Collision and drivable surface pass: convert generated geometry to physical materials and collision. `M`

### Yokohama slice (v0.1)

- [ ] **P4-10** Landmark list and priority: Landmark Tower, Cosmo Clock 21, Bay Bridge, Red Brick Warehouse, Yamashita Park, Chinatown, Minato Mirai waterfront, Yokohama Station. `S`
- [ ] **P4-11** Model or source hero landmarks at gameplay detail (first pass, blockout acceptable). `L`
- [ ] **P4-12** Japan-specific street furniture: signs, traffic lights, konbini, vending machines, guardrails, lane markings. `L`
- [ ] **P4-13** Environment art pass on the slice: materials, decals, props, vegetation, harbour water shader. `L`
- [ ] **P4-14** World Partition configuration: cell size, HLOD layers, data layers per district. `M`
- [ ] **P4-15** Distant backdrop: skyline impostors and terrain silhouette beyond the streamed area. `M`
- [ ] **P4-16** Validation tooling: floating asset detector, hole detector, road connectivity checker, spawn point verifier. `M`
- [ ] **P4-17** 1:1 verification: measure landmark-to-landmark distances in game against real values; document tolerance (target under 1%). `S`
- [ ] **P4-18** Drive-through QA pass: complete every road in the slice, log blockers and gaps. `M`
- [ ] **P4-19** Write the "Add a new province" authoring guide (data sources, steps, checklist). `S`

**Gate M4:** you can drive from Yokohama Station to Yamashita Park and recognise the route.

---

## Phase 5 - Weather, time and lighting

Goal: the world matches real Yokohama weather and real Japan time, and switching states is instant and believable.

- [ ] **P5-01** Japan time service: fixed `Asia/Tokyo` (no DST), sourced from system clock with drift guard. `S`
- [ ] **P5-02** Weather API client in C#: Open-Meteo, lat/lon from the active region, hourly and current data, `timezone=Asia/Tokyo`. `M`
- [ ] **P5-03** Caching, rate limiting, retries, and a bundled offline fallback dataset. `M`
- [ ] **P5-04** Map API weather codes to internal states: clear, cloudy, rain, heavy rain, thunderstorm, fog, snow. `S`
- [ ] **P5-05** Weather state machine with blended transitions (5-10 s) and a target-weight model per effect. `M`
- [ ] **P5-06** Sun position from time and latitude/longitude; SunSky integration. `M`
- [ ] **P5-07** Volumetric clouds driven by coverage and precipitation; wind direction. `M`
- [ ] **P5-08** Rain: particles, splashes, puddle ripples, wetness mask on materials, wet reflections. `L`
- [ ] **P5-09** Windshield rain: screen-space droplets, wiper animation, interior fogging. `M`
- [ ] **P5-10** Snow: particles, accumulation mask, footprint/tyre tracks, reduced visibility. `M`
- [ ] **P5-11** Night: street lights, headlights with correct beam pattern, neon signs, emissive windows, auto exposure. `L`
- [ ] **P5-12** Weather affects driving: grip multipliers, braking distance, aquaplaning, snow traction. `M`
- [ ] **P5-13** Weather affects audio: rain on roof, tyre spray, snow muffling, thunder. `S`
- [ ] **P5-14** Manual override and debug menu: force any state and any hour; free time-scale control. `S`
- [ ] **P5-15** Snow demo mode. `S` - real snow in Yokohama is rare (a few days a year), so a forced mode is required to show the feature.
- [ ] **P5-16** Graceful degradation: no network, API error, or stale data must never break the game. `M`

**Gate M5:** all four required states (sunny, rain, night, snow) are demonstrable in the same session, and live weather matches a real forecast for Yokohama.

---

## Phase 6 - Radio and soundtrack

Goal: the car radio that NFS Underground 2 is remembered for, built entirely on a bundled royalty-free soundtrack with no external services and no network dependency.

- [ ] **P6-01** Radio framework: station model, playlist model, current track model, events for track and station change. `S`
- [ ] **P6-02** Track library pipeline: scan a `Music/` folder at startup, read audio metadata (title, artist, duration, genre), cache the result. `M`
- [ ] **P6-03** Playlist authoring: one JSON manifest per station, validation tool for missing files and duplicate tracks, live reload in editor. `S`
- [ ] **P6-04** Playback core: streaming decode on a worker thread, crossfade, gapless transitions, seek, per-track loudness normalisation. `L`
- [ ] **P6-05** Station control: next/previous station, next/previous track, shuffle and sequential modes, all bound to car and UI input. `S`
- [ ] **P6-06** Curate the initial library: 3-4 stations (city pop, eurobeat, chill, drum & bass) with about 10 tracks each. `L`
- [ ] **P6-07** Licence audit: verify each track's terms, store proof in-repo, and generate the attribution text from the manifests. `M`
- [ ] **P6-08** Radio UI in car: now playing, artist, progress, station browsing, volume. `M`
- [ ] **P6-09** Ducking and fades: radio dips under impacts and UI, mutes on engine-off, fades on car enter/exit. `S`
- [ ] **P6-10** Robustness: missing files, unsupported codecs, empty stations, corrupt manifests, and no interruption during world streaming. `M`
- [ ] **P6-11** Write `Docs/AUDIO_LICENSES.md` and wire the generated credits into the attributions screen. `S`

**Gate M6:** playlist switching works end to end from the radio UI, the game is fully playable offline, and every track has documented rights.

---

## Phase 7 - UI, menus and game flow

- [ ] **P7-01** Main menu, loading screen and pause menu. `M`
- [ ] **P7-02** Car select screen with 3D preview and the stats from P2-09. `M`
- [ ] **P7-03** HUD: speed, gear, RPM, minimap, clock in JST, weather icon, radio strip. `M`
- [ ] **P7-04** Minimap with region-aware streaming and a compass. `M`
- [ ] **P7-05** Settings screens: graphics, audio, controls, weather mode, language. `M`
- [ ] **P7-06** Photo mode: free camera, filters, FOV, hide HUD, screenshot to disk. `M`
- [ ] **P7-07** Accessibility: remapping, UI scale, colour-blind presets, motion reduction. `M`

---

## Phase 8 - World life and performance

Free roam feels empty without other things on the road. Treat this as optional polish, but plan for it.

- [ ] **P8-01** Ambient traffic: lane-following AI with simple avoidance and despawn outside the streamed ring. `L`
- [ ] **P8-02** Pedestrians (basic, non-interactive) in dense areas. `L`
- [ ] **P8-03** Day/night behaviour for NPC lights and activity levels. `S`
- [ ] **P8-04** Performance pass: Nanite/Lumen budgets per district, streaming stall hunt, draw-call review. `L`
- [ ] **P8-05** Shader and PSO precaching to remove first-drive stutter. `M`
- [ ] **P8-06** Load time targets and a benchmark map/scene for regression testing. `M`

---

## Phase 9 - Build and release

- [ ] **P9-01** Windows Shipping build pipeline with version stamping. `M`
- [ ] **P9-02** Verify packaged build: C# assemblies load, plugins included, no editor-only references. `M`
- [ ] **P9-03** Crash reporting and log collection. `M`
- [ ] **P9-04** Playtest checklist and bug triage process (severity, owner, milestone). `S`
- [ ] **P9-05** Third-party attributions screen populated and reachable from the main menu. `S`

---

## Definition of Done - v0.1 vertical slice

Ship when all of these are true:

1. Launches to a main menu, selects one of three cars, and loads the Yokohama slice.
2. Free roam with no missions, objectives or upgrade systems.
3. Three cars feel clearly different; drifting works and is controllable.
4. Full audio set: engine, tyres, wind, impacts, environment, radio.
5. Weather shows live Yokohama conditions and Japan time, and can be forced to sunny, rain, night and snow.
6. Weather changes grip and visuals.
7. Radio plays the bundled soundtrack, switches stations and playlists, and needs no network.
8. 1:1 distances verified between at least four landmark pairs.
9. Runs at the P0-16 target on the reference machine, with no streaming stalls longer than one second.
10. Packaged Windows build with attributions screen.

---

## Risks and feasibility notes

| Risk | Impact | Mitigation |
| --- | --- | --- |
| C# on UE is not officially supported; UnrealSharp lags engine releases | Blocking | P0-04 to P0-06 must pass before Phase 1. Stay one engine version behind. Keep a C++ escape hatch. |
| UE 5.9 is Preview only (Nov 2026, release planned 2027) | High | Pin 5.8 now; evaluate 5.9 later. |
| 1:1 Yokohama is roughly 4x Forza Horizon 5 in area | High | Tiered detail, World Partition, district-scoped content, ship one slice first. |
| Map content volume dwarfs code volume | High | Procedural pipeline first (P4-04 to P4-08), art passes second. |
| Royalty-free catalogue may be too small or wrong in tone | Medium | Curate the 40-track library early (P6-06) and keep the manifest format generic so tracks can be swapped freely. |
| Attribution or redistribution terms missed in a track's licence | Medium | Per-track licence audit with proof stored in-repo (P6-07); the credits screen lists every track. |
| Real car brands cannot be shipped publicly | Medium | Real names are approved for the prototype. Keep a swappable display-name table and fictionalise it before any public build. |
| Snow almost never occurs in Yokohama | Low | Forced snow demo mode (P5-15). |
| Live weather depends on a third-party API | Medium | Cache + offline fallback (P5-03, P5-16). |
| Chaos Vehicles needs heavy tuning for arcade drift feel | Medium | Budget the P2-04 and P2-10 time honestly; this is the riskiest feel work. |

---

## Decisions

### Locked

| # | Decision | Status |
| --- | --- | --- |
| 1 | Engine: **UE 5.8** | Locked. UE 5.9 is Preview only and unsupported by the C# plugin. |
| 2 | Car branding: **real Nissan names** (Silvia, Skyline, GT-R R35) | Locked for the prototype. Must be fictionalised before any public build. |
| 3 | Music: **bundled royalty-free soundtrack**, Spotify dropped | Locked. No external accounts, no network dependency. |
| 4 | Map scale: **literal 1:1 geometry**, tiered detail, one district at a time | Locked. |
| 5 | v0.1 map slice: Minato Mirai + Kannai + Yamashita Park + Yokohama Station | Locked. |
| 6 | C# binding: **UnrealSharp** | Locked. P0-04 to P0-06 passed; UnrealCSharp remains the documented fallback. |
| 7 | Music licence model: **CC0 preferred, CC BY 4.0 with credit** | Locked. Every track must allow commercial use, bundled redistribution and modification; see `Docs/AUDIO_LICENSES.md`. |
| 8 | Performance targets: **1080p/60 reference (RX 7600), 4K/60 high-end, 16 GB RAM, SSD** | Locked. Budgets and measurement rules in `Docs/PERFORMANCE.md`. |

### Still open

| # | Question | Recommendation |
| --- | --- | --- |
| 9 | Ambient traffic and pedestrians in v0.1? | **No** - Phase 8, after the slice is proven. |

---

## Suggested first sprint (2 weeks)

Phase 0 in full, plus P1-01 to P1-04. The sprint succeeds only if the C# actor spike (P0-04) and the packaged build spike (P0-06) both pass.
