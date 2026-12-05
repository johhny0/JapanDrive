[CmdletBinding()]
param(
    [string]$EngineRoot = 'C:\Epic Games\UE_5.8',
    [string]$Map = '/Game/JapanDrive/Maps/L_Yokohama',
    [string]$ArchiveRoot = '',
    [switch]$SkipTests
)

$ErrorActionPreference = 'Stop'

$projectRoot = (Resolve-Path (Join-Path $PSScriptRoot '..')).Path
$project = Join-Path $projectRoot 'JapanDrive.uproject'
if (-not $ArchiveRoot) {
    $ArchiveRoot = Join-Path $projectRoot 'Saved\Build\WindowsDevelopment'
}

$archiveRoot = [System.IO.Path]::GetFullPath($ArchiveRoot)
$archiveDir = Join-Path $archiveRoot 'JapanDrive'
New-Item -ItemType Directory -Force -Path $archiveDir | Out-Null

$runUat = Join-Path $EngineRoot 'Engine\Build\BatchFiles\RunUAT.bat'
$unrealSharpScripts = Join-Path $projectRoot 'Plugins\UnrealSharp\Build\Scripts'
$managedOutput = Join-Path $projectRoot 'Binaries\Managed\net10.0'

if (-not $SkipTests) {
    Write-Host '1/4 Running pure C# tests...'
    & dotnet test (Join-Path $projectRoot 'Tests\JapanDrive.Tests\JapanDrive.Tests.csproj') -v:minimal
    if ($LASTEXITCODE -ne 0) {
        throw "C# tests failed with exit code $LASTEXITCODE"
    }
}
else {
    Write-Host '1/4 Skipping pure C# tests.'
}

Write-Host '2/4 Building the managed solution...'
& $runUat BuildUserSolution `
    "-ScriptDir=$projectRoot" `
    "-ScriptsForProject=$project" `
    "-Project=$project" `
    "-OutputPath=$managedOutput" `
    -TargetConfiguration=Development
if ($LASTEXITCODE -ne 0) {
    throw "BuildUserSolution failed with exit code $LASTEXITCODE"
}

# UnrealSharp starts its own UAT task during cook. The parent UAT holds a
# single-instance mutex, so allow the nested instance.
$env:uebp_UATMutexNoWait = '1'

$commonArguments = @(
    "-project=$project",
    '-noP4',
    '-platform=Win64',
    '-clientconfig=Development'
)

Write-Host '3/4 Building, cooking, staging and archiving the Development package...'
& $runUat BuildCookRun @commonArguments `
    -build -cook -stage -pak -archive `
    "-archivedirectory=$archiveRoot" `
    "-map=$Map" `
    -unattended -utf8output
if ($LASTEXITCODE -ne 0) {
    throw "BuildCookRun failed with exit code $LASTEXITCODE"
}

Write-Host '4/4 Publishing UnrealSharp managed assemblies into the packaged project...'
& $runUat PackageProject `
    "-ScriptDir=$unrealSharpScripts" `
    "-Project=$project" `
    "-ArchiveDirectory=$archiveDir" `
    -UETargetType=Game `
    -UEBuildConfig=Development `
    -TargetPlatform=Win64 `
    -unattended -nop4
if ($LASTEXITCODE -ne 0) {
    throw "UnrealSharp PackageProject failed with exit code $LASTEXITCODE"
}

Write-Host "Development build ready: $archiveDir"
