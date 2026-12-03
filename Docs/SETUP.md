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
- Managed module: `Script/JapanDrive/JapanDrive.csproj` (C#, `net10.0`).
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

The native build completed and linked `UnrealEditor-JapanDrive.dll` together with all UnrealSharp modules. The managed project is generated with:

```powershell
& 'C:\Epic Games\UE_5.8\Engine\Build\BatchFiles\RunUAT.bat' GenerateProject `
  -ScriptDir="C:\Projects\JapanDrive" `
  -ScriptsForProject="C:\Projects\JapanDrive\JapanDrive.uproject" `
  -Project="C:\Projects\JapanDrive\JapanDrive.uproject" `
  -ProjectName=JapanDrive `
  -ProjectFolder="C:\Projects\JapanDrive\Script\JapanDrive" `
  -GenerateSolution=true -RunUSharpProjectSetup=true
```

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
