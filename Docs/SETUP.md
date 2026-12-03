# Development Environment

Verified on 2026-12-03. Re-run the checks below before blaming the project for a build failure.

## Installed and working

| Item | Version | Path | Status |
| --- | --- | --- | --- |
| Unreal Engine | 5.8.4 (CL 58902052) | `C:\Epic Games\UE_5.8` | OK - editor, UBT and bundled .NET present |
| Epic Launcher entry | UE_5.8 | manifest present | OK |
| Visual Studio | Community 2026, 18.12.1 | `C:\Program Files\Microsoft Visual Studio\18\Community` | OK - NativeGame + ManagedDesktop workloads |
| MSVC (VS 2026) | 14.52.37025 | `...\18\Community\VC\Tools\MSVC` | Works, but not the UE-preferred 14.50 |
| Visual Studio Build Tools | 17.14.45 | `C:\Program Files (x86)\Microsoft Visual Studio\2022\BuildTools` | OK - MSVC 14.44, the preferred VS2022 toolset |
| Windows SDK | 10.0.26100.0 | `C:\Program Files (x86)\Windows Kits\10` | OK - above UE's minimum |
| .NET runtime | 10.0.15 | `C:\Program Files\dotnet\shared` | OK |
| .NET SDK | 11.0.100 | `C:\Program Files\dotnet\sdk` | **Wrong major version** (see below) |
| Git + LFS | 2.56.1 / 3.8.1 | - | OK |

## Required fixes

### 1. Install the .NET 10 SDK (blocking for UnrealSharp)

UnrealSharp targets .NET 10 and requires SDK 10.0.5 or newer. Only the 11.0.100 SDK is installed. SDKs install side by side, so this does not disturb anything.

```powershell
winget install --id Microsoft.DotNet.SDK.10 -e
dotnet --list-sdks   # expect a 10.0.x entry
```

### 2. Install the MSVC 14.50 toolset (recommended)

UE 5.8's `Engine/Config/Windows/Windows_SDK.json` lists `14.50.35717-14.50.99999` as the preferred VS 2026 toolset. Installed is 14.52, which is above the minimum and not banned, so UBT will most likely fall back with a warning. Matching the preferred toolset avoids unexplained compiler edge cases.

In the Visual Studio Installer, open *Modify* -> *Individual components* and add:

- `MSVC v14.50 - VS 2026 C++ x64/x86 build tools`
- `C++ ATL for v14.50`

Or from an elevated shell:

```powershell
& "C:\Program Files (x86)\Microsoft Visual Studio\Installer\setup.exe" modify `
  --installPath "C:\Program Files\Microsoft Visual Studio\18\Community" `
  --add Microsoft.VisualStudio.Component.VC.14.50.18.0.x86.x64 `
  --add Microsoft.VisualStudio.Component.VC.14.50.18.0.ATL --quiet
```

## Optional

- VS Tools for Unreal Engine (`Component.Unreal.Ide`, `Component.Unreal.Debugger`) for debugging and Blueprint navigation from Visual Studio.
- .NET Framework 4.6.2 targeting pack, listed in UE's suggested components.
- Windows 11 SDK 22621 is listed as suggested, but 26100 is installed and within UE's supported range. No action unless UBT complains.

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

With the .NET 10 SDK in place, P0-03 is done and the C# spikes (P0-04 to P0-06) can start.

## Footprint

- C: 556 GB free with the engine installed. Budget ~150 GB per engine version including DDC.
