# Development Environment

Verified on 2026-12-03 after the project was created and built. Re-run the checks below before blaming the project for a build failure.

## Installed and working

| Item | Version | Path | Status |
| --- | --- | --- | --- |
| Unreal Engine | 5.8.4 (CL 58902052) | `C:\Epic Games\UE_5.8` | OK - editor, UBT and bundled .NET present |
| Epic Launcher entry | UE_5.8 | manifest present | OK |
| Visual Studio | Community 2026, 18.12.1 | `C:\Program Files\Microsoft Visual Studio\18\Community` | OK - NativeGame + ManagedDesktop workloads |
| MSVC used by UBT | 14.44.35230 | `C:\Program Files (x86)\Microsoft Visual Studio\2022\BuildTools` | OK - in UE's preferred VS2022 range |
| MSVC (VS 2026) | 14.52.37025 | `...\18\Community\VC\Tools\MSVC` | Not selected; above UE's preferred 14.50 |
| Windows SDK | 10.0.26100.0 | `C:\Program Files (x86)\Windows Kits\10` | OK - above UE's minimum |
| .NET runtime | 10.0.15 | `C:\Program Files\dotnet\shared` | OK |
| .NET SDK | 10.0.404 and 11.0.100 | `C:\Program Files\dotnet\sdk` | OK - 10.0.404 selected under `Script/global.json` |
| Git + LFS | 2.56.1 / 3.8.1 | - | OK |

## Project toolchain

The project is a C++ Unreal project with UnrealSharp as a git submodule in `Plugins/UnrealSharp`.

- Native module: `Source/JapanDrive` (C++), target files in `Source/`.
- Managed module: `Script/JapanDrive/JapanDrive.Gameplay.csproj` (C#, `net10.0`, assembly `JapanDrive.Gameplay`).
- Pure C# projects: `JapanDrive.Core`, `JapanDrive.Vehicles`, `JapanDrive.Weather`, `JapanDrive.Radio` and `JapanDrive.UI` under `Script/JapanDrive/`. They have no UnrealSharp dependency and are unit-tested from `Tests/JapanDrive.Tests`.
- The native module produces a generated glue assembly called `JapanDrive.dll`. The user project must not use the same assembly name, so its project file is `JapanDrive.Gameplay.csproj` rather than `JapanDrive.csproj`.
- The gameplay project must exclude the pure project folders from its default `*.cs` glob, or those files compile into two assemblies. See the `Compile Remove` entries in `JapanDrive.Gameplay.csproj`.
- SDK pin: `Script/global.json` asks for 10.0.201 and rolls forward within .NET 10, so 10.0.404 is used.
- Generated files (`*.sln`, `*.slnx`, `Binaries/`, `Intermediate/`, `Script/**/bin`, `Script/**/obj`) are git-ignored.

## Verified builds

```powershell
# Native editor target
& 'C:\Epic Games\UE_5.8\Engine\Build\BatchFiles\Build.bat' `
  JapanDriveEditor Win64 Development `
  -Project="C:\Projects\JapanDrive\JapanDrive.uproject" -WaitMutex

# Managed project (UnrealSharp automation, writes the load order)
& 'C:\Epic Games\UE_5.8\Engine\Build\BatchFiles\RunUAT.bat' BuildUserSolution `
  -ScriptDir="C:\Projects\JapanDrive" `
  -ScriptsForProject="C:\Projects\JapanDrive\JapanDrive.uproject" `
  -Project="C:\Projects\JapanDrive\JapanDrive.uproject" `
  -OutputPath="C:\Projects\JapanDrive\Binaries\Managed\net10.0" `
  -TargetConfiguration=Development
```

Pure C# logic tests run without the editor:

```powershell
dotnet test Tests\JapanDrive.Tests\JapanDrive.Tests.csproj
```

The native build completed and linked `UnrealEditor-JapanDrive.dll` together with all UnrealSharp modules. The managed project is generated with:

```powershell
& 'C:\Epic Games\UE_5.8\Engine\Build\BatchFiles\RunUAT.bat' GenerateProject `
  -ScriptDir="C:\Projects\JapanDrive" `
  -ScriptsForProject="C:\Projects\JapanDrive\JapanDrive.uproject" `
  -Project="C:\Projects\JapanDrive\JapanDrive.uproject" `
  -ProjectName=JapanDrive.Gameplay `
  -ProjectFolder="C:\Projects\JapanDrive\Script\JapanDrive" `
  -GenerateSolution=true -RunUSharpProjectSetup=true
```

Do not call `GenerateProject` with `-ProjectName=JapanDrive`: that would create `JapanDrive.csproj`, whose assembly would collide with the generated glue assembly of the same name.

## Phase 0 spike verification

P0-04, P0-05 and P0-06 passed on 2026-12-03.

| Check | Evidence |
| --- | --- |
| C# actor spawns and ticks | `Script/JapanDrive/Spikes/ASpikeActor.cs` is spawned as `/Script/UnrealSharp.SpikeActor_C` and moves every tick. |
| C# calls native C++ | The actor calls `USpikeInteropLibrary.GetNativeMessage()`; the log shows `C# -> C++: C++ says hello from USpikeInteropLibrary`. |
| Blueprint derives from a C# class | `Content/Spikes/BP_SpikeActor.uasset` has `ASpikeActor` as its parent. |
| C# dispatches to Blueprint | `OnSpikeEvent` is overridden in the Blueprint and logs `Hello from C#`. |
| Shipping package contains managed code | `Saved/Build/Windows/JapanDrive/Binaries/Managed/net10.0` contains `JapanDrive.dll`, `JapanDrive.Gameplay.dll`, `UnrealSharp.dll`, the .NET runtime, `GlueCode.LoadOrder.json` and `UserCode.LoadOrder.json`. |

The spike map is `Content/Maps/L_Spike.umap`. Recreate the assets with the Python scripts in `Tools/Python/`:

```powershell
# Base C# actor test
& 'C:\Epic Games\UE_5.8\Engine\Binaries\Win64\UnrealEditor.exe' `
  'C:\Projects\JapanDrive\JapanDrive.uproject' -NullRHI -unattended -nop4 -nosplash `
  -ExecCmds="py C:/Projects/JapanDrive/Tools/Python/create_spike_map.py"

# Blueprint subclass and interop test
& 'C:\Epic Games\UE_5.8\Engine\Binaries\Win64\UnrealEditor.exe' `
  'C:\Projects\JapanDrive\JapanDrive.uproject' -NullRHI -unattended -nop4 -nosplash `
  -ExecCmds="py C:/Projects/JapanDrive/Tools/Python/create_spike_blueprint.py"

# Enhanced Input actions and mapping contexts
& 'C:\Epic Games\UE_5.8\Engine\Binaries\Win64\UnrealEditor.exe' `
  'C:\Projects\JapanDrive\JapanDrive.uproject' -NullRHI -unattended -nop4 -nosplash `
  -ExecCmds="py C:/Projects/JapanDrive/Tools/Python/create_input_assets.py"
```

Run the spike map in a game process:

```powershell
& 'C:\Epic Games\UE_5.8\Engine\Binaries\Win64\UnrealEditor.exe' `
  'C:\Projects\JapanDrive\JapanDrive.uproject' /Game/Maps/L_Spike `
  -game -NullRHI -unattended -nop4 -nosplash -log -stdout
```

The managed bootstrap line (`[Bootstrap] JapanDrive C# services initialised`) is written at Display level. `PrintString` output is screen-only, so add `-LogCmds="LogBlueprintUserMessages Verbose"` to the command line when you need the spike lines in `Saved/Logs/JapanDrive.log` or `-stdout`.

## Debugging managed code (P0-08)

Debug symbols are portable `*.pdb` files written next to the assemblies in `Binaries/Managed/net10.0`, so no extra build step is needed. Verified 2026-12-04: the editor loads `JapanDrive.Gameplay.dll` from that folder and `JdLog` output reaches `Saved/Logs/JapanDrive.log`.

1. Open `JapanDrive.sln` in Visual Studio 2026.
2. Start the editor (`UnrealEditor.exe JapanDrive.uproject`) and play `L_Spike`, or run the headless command above.
3. `Debug > Attach to Process`, pick `UnrealEditor.exe`, code type **Managed (.NET Core)** (or Automatic), Attach.
4. If the breakpoint stays hollow, open `Debug > Windows > Modules`, confirm `JapanDrive.Gameplay.dll` is loaded and has symbols from `Binaries/Managed/net10.0`, and disable *Enable Just My Code* in `Tools > Options > Debugging > General`.
5. Set a breakpoint in `Script/JapanDrive/Spikes/ASpikeActor.cs` (for example inside `Tick`) and let it run; it hits every frame.
6. Hot reload: the UnrealSharp toolbar reload rebuilds and swaps the managed assembly; existing breakpoints survive method-body edits. Adding new `[UClass]`/`[UFunction]` members still requires an editor restart.

## Packaging a Windows build

UnrealSharp needs two steps: a normal UE package first, then its managed publish into the packaged project folder. `Tools/Package-Windows.ps1` runs both:

```powershell
& 'C:\Projects\JapanDrive\Tools\Package-Windows.ps1'
```

The equivalent manual sequence is:

```powershell
# 1. Build, cook, stage and archive the UE package.
$env:uebp_UATMutexNoWait = '1'
& 'C:\Epic Games\UE_5.8\Engine\Build\BatchFiles\RunUAT.bat' BuildCookRun `
  -project="C:\Projects\JapanDrive\JapanDrive.uproject" `
  -noP4 -platform=Win64 -clientconfig=Shipping `
  -build -cook -stage -pak -archive `
  -archivedirectory="C:\Projects\JapanDrive\Saved\Build\Windows" `
  -map=/Game/Maps/L_Spike -unattended -utf8output

# 2. Publish the managed assemblies into the packaged project folder.
& 'C:\Epic Games\UE_5.8\Engine\Build\BatchFiles\RunUAT.bat' PackageProject `
  -ScriptDir="C:\Projects\JapanDrive\Plugins\UnrealSharp\Build\Scripts" `
  -Project="C:\Projects\JapanDrive\JapanDrive.uproject" `
  -ArchiveDirectory="C:\Projects\JapanDrive\Saved\Build\Windows\JapanDrive" `
  -UETargetType=Game -UEBuildConfig=Shipping -TargetPlatform=Win64 `
  -unattended -nop4
```

Two details matter:

- `uebp_UATMutexNoWait=1` is required for command-line packaging. During cook, UnrealSharp starts its own UAT process to build user code while the parent UAT still holds the single-instance mutex. Without this variable the cook fails with "A conflicting instance of AutomationTool is already running".
- Pass the packaged **project** folder (`Saved\Build\Windows\JapanDrive`) as `-ArchiveDirectory` to UnrealSharp's `PackageProject`, not the archive root. The managed files must land in `JapanDrive\Binaries\Managed\net10.0` next to the packaged executable.

Shipping builds compile most logging out. A packaged Shipping build can be launched without an editor, but its stdout is normally silent. Use a Development package if you need a run log.

## Optional hardening

The `.vsconfig` in the repository lists the recommended Visual Studio components, including `MSVC v14.50`. It is not required: UBT already built successfully with MSVC 14.44 from the VS 2022 Build Tools. Installing 14.50 removes a class of unexplained toolchain differences and lets you use VS 2026 consistently.

```powershell
& "C:\Program Files (x86)\Microsoft Visual Studio\Installer\setup.exe" modify `
  --installPath "C:\Program Files\Microsoft Visual Studio\18\Community" `
  --add Microsoft.VisualStudio.Component.VC.14.50.18.0.x86.x64 `
  --add Microsoft.VisualStudio.Component.VC.14.50.18.0.ATL --quiet
```

Also optional: VS Tools for Unreal Engine (`Component.Unreal.Ide`, `Component.Unreal.Debugger`) and the .NET Framework 4.6.2 targeting pack. Windows 11 SDK 22621 is suggested by UE but 26100 is installed and within the supported range.

## Verification commands

```powershell
# Engine
Get-Content 'C:\Epic Games\UE_5.8\Engine\Build\Build.version'

# Toolchain
dotnet --list-sdks
& 'C:\Program Files (x86)\Microsoft Visual Studio\Installer\vswhere.exe' -all -products * -find "VC\Tools\MSVC\**\bin\Hostx64\x64\cl.exe"

# UBT runs on its bundled runtime (exit code 6 with no arguments is expected)
& 'C:\Epic Games\UE_5.8\Engine\Binaries\DotNET\UnrealBuildTool\UnrealBuildTool.exe'
```

## Next gate

P0-03 is done. The remaining Phase 0 work is the C# spikes: P0-04 (C# actor), P0-05 (C++/C# interop) and P0-06 (Windows Shipping package).

## Footprint

- C: 538 GB free with the engine, plugin and project built. Budget ~150 GB per engine version including DDC.
