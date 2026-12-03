# C# on Unreal: Binding Options (P0-02)

Date: 2026-12-02
Status: comparison complete. Final choice gated by the spikes in P0-04, P0-05 and P0-06.

## Requirement

Write gameplay in C# against UE 5.8, ship a Windows build, keep iteration fast, and avoid locking the project to a plugin we cannot maintain.

## The realistic candidates

| | **UnrealSharp** | **UnrealCSharp** (crazytuzi) |
| --- | --- | --- |
| Licence | MIT | MIT |
| Runtime | .NET 10 | .NET 10, CoreCLR / Mono / LeanCLR |
| Engine range | 5.6 - 5.8 | 5.0 - 5.8 |
| Platforms | Windows, macOS; Linux experimental; iOS/Android planned | Windows, macOS, Linux, Android, iOS |
| Bindings | Generated from reflected C++ (engine, plugins, your project) | Generated from reflection, plus static export of types and functions |
| Hot reload | Yes, editor | Yes, editor; plus Pak hot update |
| Debugging | Supported | Supported, documented workflow |
| Releases | No GitHub releases; pin by commit | Versioned releases (v1.4.0, 2026-10-10) |
| Project shape | C++ project strongly recommended | C++ plugin, template-provided project wiring |
| Community | ~2.0k stars, 225 forks, English docs, Discord | ~816 stars, 127 forks, docs partly Chinese, Discord + QQ |
| Proof of shipping | 4 games on Steam | Not documented in the README |

Sources: both READMEs, both documentation sites, repository metadata as of 2026-11-28.

## Weighted against this project

| Criterion | Weight | UnrealSharp | UnrealCSharp |
| --- | --- | --- | --- |
| Works on UE 5.8 + Windows now | Must | Yes | Yes |
| Artefacts that actually ship a game | High | 4 Steam titles | Unproven publicly |
| Release discipline / upgrade story | High | Weak (no releases) | Good (tagged releases) |
| Documentation in English | High | Strong | Partial |
| Iteration speed (hot reload, debug) | High | Strong | Strong |
| Platform breadth | Low (Windows only for now) | Irrelevant | Irrelevant |
| Runtime flexibility (.NET variants) | Low | Single | Multiple |
| Bus factor | Medium | Single main maintainer | Single main maintainer |

## Recommendation

**UnrealSharp**, with UnrealCSharp as the documented fallback.

Reasons:

1. It has shipped commercial games, which is the strongest available evidence that editor and packaging both work end to end.
2. English-first documentation matters for a team that will live in this plugin daily.
3. Both are single-maintainer projects, so the bus-factor risk is equal and must be mitigated either way.

UnrealCSharp's advantage is real but narrow for us: versioned releases and more platforms. We target Windows only, and we can pin UnrealSharp by commit just as precisely as by tag.

## Mitigation for the single-maintainer risk

- Fork UnrealSharp into our organisation and pin a commit hash; never track `main` in a build.
- Keep the Unreal-facing surface thin: gameplay rules live in plain C# classes with interfaces, and only an adapter layer (~10 % of the code) touches UnrealSharp types. If we ever have to switch to UnrealCSharp, the adapter is rewritten, not the game logic.
- Track upstream releases and engine support monthly; upgrade engine and plugin together, in a branch.

## Spike plan (P0-04, P0-05, P0-06)

| Spike | What it proves | Timebox | Pass criteria |
| --- | --- | --- | --- |
| S1 - Actor | C# type derives from `AActor`, spawns, ticks, moves | 0.5 day | Actor moves in PIE, no editor restart |
| S2 - Interop | C# calls a Blueprint function and a C++ function; Blueprint derives from a C# class | 1 day | Bidirectional calls work, including a replicated property |
| S3 - Package | Windows Shipping build runs standalone | 2 days | Launch from `WindowsNoEditor`, gameplay works, no missing assemblies |
| S4 - Cost | 200 C# actors ticking, GC pressure measured | 0.5 day | No frame-time spikes over 1 ms from GC in a 10-minute run |
| S5 - Hot reload | Change a method, add a property, change a component, reload | 0.5 day | Document which changes survive reload; all others require a restart |

**Decision rule:** if S3 fails and cannot be fixed within two days, switch to UnrealCSharp before Phase 1 starts. Do not start the map pipeline on an unproven packaging path.

## Consequences

- ADR-0002 stays *proposed* until S1-S3 pass.
- The build pipeline (P1-12) must package a C# assembly from day one, not at the end.
- Team must be able to read Unreal C++ well enough to patch the plugin when an engine update breaks it.
