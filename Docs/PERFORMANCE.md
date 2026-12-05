# Performance Targets (P0-16)

Date: 2026-12-04
Status: locked for v0.1. Changing a target or the pinned hardware needs an ADR.

## Targets

| Tier | Resolution | Framerate | Hardware | Preset |
| --- | --- | --- | --- | --- |
| **Reference (floor)** | 1920x1080 | 60 fps average, 1 % low >= 54 fps | Reference machine below | Default (Lumen + Nanite on, TSR Quality) |
| **High-end** | 3840x2160 | 60 fps average, 1 % low >= 54 fps | RTX 5080 16 GB / RX 9070 XT 16 GB class, 32 GB RAM, NVMe SSD | High (Lumen + Nanite on, TSR Quality) |

Both targets are measured on the **packaged game**, not the editor. Editor PIE overhead is not part of the target.

## Pinned reference machine

Measured 2026-12-04 on the development box:

| Part | Spec |
| --- | --- |
| CPU | AMD Ryzen 7 9800X3D, 8 cores / 16 threads |
| GPU | AMD Radeon RX 7600, 8 GB |
| RAM | 32 GB DDR5 (reported 4800 MT/s, 31.1 GiB usable) |
| Storage | 1 TB SATA SSD (Apacer AS350), Windows 11 26200 |
| Display | 1080p class |

The 8 GB RX 7600 is deliberately modest: it is the floor a 1:1 Yokohama at 60 fps has to fit into. Hardware that scores within 5 % on the benchmark route may substitute for either tier; the target follows the pinned class, not the model name.

## Minimum platform

| Component | Minimum | Notes |
| --- | --- | --- |
| OS | Windows 11 x64 | Windows 10 is not tested. |
| CPU | 6 cores / 12 threads, Ryzen 5 5600 / i5-12400 class | Below this, physics and streaming cannot hold 60 fps. |
| GPU | 8 GB VRAM, RX 7600 / RTX 4060 class | 1080p target only. |
| RAM | **16 GB** | Hard floor; 32 GB recommended. |
| Storage | **SSD required, 500 MB/s sequential** | HDD is unsupported: World Partition streaming cannot meet the stall limit. NVMe recommended. |
| Free space | 60 GB | Provisional; the slice size is re-measured at M4. |

## Fixed test conditions

- Build: packaged **Development** for profiling, **Shipping** for the final sign-off. Same map and route.
- Output resolution native to the tier; **TSR Quality** (about 67 % render resolution). DLSS/FSR/XeSS may substitute only when their quality mode matches TSR Quality.
- **Frame generation off.** Upscaling is allowed, synthetic frames are not, because they hide the real frame time.
- VSync off, uncapped framerate, no background recording or overlays.
- Lumen GI + reflections on, Nanite on, World Partition streaming on.
- Weather: clear day **and** night rain must both hold the target. If a state cannot, the game steps down one quality tier automatically instead of dropping frames.
- Route: 3-minute scripted drive through the densest part of the slice (Minato Mirai waterfront -> Kannai -> Yamashita Park), including at least one streaming boundary and one junction. The route asset and replay land with the benchmark map in P8-06.
- Run three times, discard the first (shader/PSO warm-up), report the median of runs 2 and 3.

## Frame budgets at 60 fps (16.6 ms)

| Budget | Limit | Rationale |
| --- | --- | --- |
| GPU frame | <= 14.0 ms | Leaves headroom for rain, particles and post. |
| Game thread | <= 8.0 ms | Physics, traffic, weather, radio. |
| Render thread | <= 10.0 ms | Draw calls and streaming. |
| UI | <= 2.0 ms | HUD and minimap. |
| Total frame | <= 16.6 ms average | 60 fps. |
| 1 % low | >= 54 fps | No sustained stutter. |
| Hitch after warm-up | < 100 ms | Anything longer is a bug. |
| Streaming stall | < 1 s | Hard fail; this is already in the v0.1 Definition of Done. |

## Memory and IO budgets

| Resource | 1080p | 4K |
| --- | --- | --- |
| Process working set | <= 10 GB | <= 14 GB |
| VRAM | <= 7 GB on an 8 GB card | <= 13 GB on a 16 GB card |
| Streaming read | sustained 200 MB/s from SSD | 400 MB/s |

Leave at least 1 GB of VRAM free for the OS compositor and driver. An out-of-VRAM hitch counts as a failure even if the average holds.

## Provisional load targets (refined in P8-06)

- Cold launch to main menu: <= 45 s on the reference SATA SSD.
- Slice load from menu: <= 20 s.
- Shader/PSO compile on first drive: no stall over 1 s (P8-05).

## How to measure

```text
stat fps
stat unit
stat unitgraph
stat gpu
stat streaming
stat memory
```

Capture a trace for anything that misses a budget:

```powershell
& 'C:\Epic Games\UE_5.8\Engine\Binaries\Win64\UnrealInsights.exe' -OpenTrace="Saved\Profiling\bench.utrace"
# record with: -trace=cpu,gpu,frame,bookmark -tracehost=127.0.0.1
```

Report per run: average fps, 1 % low, GPU ms, game-thread ms, render-thread ms, peak working set, peak VRAM, longest hitch, longest streaming stall.

## Rules

- A feature that misses the budget ships off by default or not at all.
- Quality tiers may drop resolution, shadow/reflection quality, crowd density and post effects; they may not drop gameplay physics, weather grip maths or audio state.
- Targets are re-checked at every milestone gate, not only at M7.
- The regression benchmark and automated capture arrive in P8-06; until then the route is measured manually and the numbers recorded here or in the milestone notes.
