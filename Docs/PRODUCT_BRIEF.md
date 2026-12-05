# Product Brief - v0.1 (P0-17)

Date: 2026-12-02
Status: draft for approval

## One line

A free-roam driving prototype set in a real, 1:1 recreation of Japan, starting with Yokohama, with live local weather and an in-car radio.

## Why it exists

Three things make this different from a generic driving demo:

1. **It is the real place.** Real roads, real distances, real landmarks, live weather for the exact coordinates. Not "Japan-inspired".
2. **It is calm.** No missions, no objectives, no upgrades, no economy. The reward is the drive itself, the way Underground 2's free roam felt at 2 a.m.
3. **It grows by region.** Yokohama is the first province, not the whole product. The engine and the map pipeline are built for the next one.

## What a session looks like

Launch -> pick one of three cars -> spawn in Yokohama at the current Japan time -> drive -> change radio station -> watch the weather change to match the real forecast -> stop for a photo -> quit.

There is no fail state, no score, no timer.

## In scope for v0.1

| Area | Scope |
| --- | --- |
| Map | One 1:1 Yokohama slice: Minato Mirai, Kannai, Yamashita Park, Yokohama Station |
| Cars | Nissan Silvia (drift), Nissan Skyline (race), Nissan GT-R R35 (high power) |
| Driving | Arcade-sim handling, drift, manual and automatic gearbox, wheel and gamepad |
| Weather | Sunny, rain, night, snow, driven by real Yokohama weather and Japan time, plus manual override |
| Audio | Full vehicle SFX, environmental audio, 3-4 royalty-free radio stations |
| Presentation | Menus, car select, HUD, minimap, photo mode |
| Platform | Windows, offline, packaged build |

## Explicitly not in v0.1

- Missions, races, checkpoints, score, currency
- Car upgrades, tuning parts, garage progression
- Multiplayer or leaderboards
- More than one region
- Traffic and pedestrians (Phase 8, after the slice proves itself)
- Car damage visuals and deformation
- VR, consoles, mobile

Cutting these is the point. Each one is a month that does not make the drive better.

## Success criteria

1. A first-time player can drive from Yokohama Station to Yamashita Park without getting stuck.
2. The three cars are distinguishable by feel within 30 seconds, without reading stats.
3. Real distances match the real world within 1 % at four landmark pairs.
4. Weather shown in game matches the live forecast for Yokohama.
5. Sunny, rain, night and snow are all reachable in one session and each visibly changes handling.
6. The radio is usable while driving, and the game runs with no network connection.
7. 1080p / 60 fps on the reference machine, no streaming stall over one second (see `Docs/PERFORMANCE.md`).
8. A single packaged Windows build, with credits and data attributions, that a tester can run cold.

## Audience

Us, first: a small internal team proving that a real-place, region-by-region driving game is achievable. Second: friends and playtesters who like cruising games without a to-do list.

## Constraints

- Unreal Engine 5.8, gameplay in C# via UnrealSharp (ADR-0001, ADR-0002).
- Map and building data from CC BY 4.0 Japanese government sources (see `Docs/SOURCES.md`).
- Fully offline at runtime: no accounts, no external services.
- Roadmap and task detail live in `Docs/TASKS.md`; milestone M7 is the definition of done.

## Open question for approval

Is "calm free roam with no objectives" the intended feeling, or should v0.1 include a minimal reason to drive (for example, a handful of photo spots or radio unlock triggers)?

Recommendation: keep v0.1 pure free roam. A light objective layer can be added in a later version without reworking the core.
