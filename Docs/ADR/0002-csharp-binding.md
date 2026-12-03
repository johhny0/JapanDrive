# ADR-0002: C# via UnrealSharp

- Status: Accepted (P0-04 to P0-06 passed on 2026-12-03)
- Date: 2026-12-02

## Context

The project requires C# as the gameplay language. Unreal has no official C# support. The realistic options are:

| Option | State |
| --- | --- |
| UnrealSharp | Active, .NET 10, hot reload, UE 5.6-5.8, generated bindings |
| UnrealCSharp (crazytuzi) | Active, UE 5.0-5.8, different binding model, smaller community |
| C++ with Blueprint | Official and safest, but fails the C# requirement |
| Godot / Unity | Would meet the C# requirement but fails the Unreal requirement |

## Decision

Adopt **UnrealSharp** with a thin C++ module kept for engine-level glue, and a strict split:

See `Docs/CSHARP-BINDING.md` for the full comparison against UnrealCSharp, the weighted criteria and the fallback plan.

- C# owns gameplay systems, simulation, data access and UI logic.
- Blueprint owns content wiring, tuning knobs and designer-facing assets.
- C++ stays minimal and only where the plugin requires it.

This decision was gated by three spikes, all of which passed on 2026-12-03:

1. A C# actor builds and runs in the editor against UE 5.8 (P0-04).
2. C# calls into Blueprint and C++ and is called back (P0-05).
3. A Windows Shipping package runs with the C# assemblies included (P0-06).

Command-line packaging needs `uebp_UATMutexNoWait=1` and an UnrealSharp `PackageProject` pass after the normal UE package; see `Docs/SETUP.md`.

## Consequences

- Gameplay iteration is fast, with hot reload and real debugging.
- The project depends on a third-party plugin for its core language: version pinning, a fork if necessary, and a C++ fallback path are mandatory.
- If P0-06 fails, the fallback is C# for tools and offline simulation only, with gameplay in C++.
- Team members must know both C# and enough Unreal C++ to survive plugin breakage.
