# Nemesis: one offline build-and-verification cycle; failures return control without retries.
param([switch] $IncludeHandwritten)

$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $false
$env:DOTNET_CLI_TELEMETRY_OPTOUT = '1'
$env:TESTINGPLATFORM_TELEMETRY_OPTOUT = '1'
$repoRoot = Split-Path $PSScriptRoot -Parent
$results = Join-Path $PSScriptRoot ('results/winforms/' + (Get-Date -Format 'yyyyMMdd-HHmmss'))
New-Item -ItemType Directory -Path $results -Force | Out-Null
$properties = @('/p:SignAssembly=false', '/p:GeneratePackageOnBuild=false',
    '/p:TreatWarningsAsErrors=false', '/p:WarningsAsErrors=')
$handwritten = 'IVSoftware.OnePage.Portable.Mappable.MSTest'
$portable = 'IVSoftware.OnePage.Portable.Mappable.Nemesis.Tests'
$native = 'IVSoftware.OnePage.Portable.Mappable.WinForms.Nemesis.Tests'

function Invoke-Checked([string] $Program, [string[]] $Arguments, [string] $Log) {
    & $Program @Arguments 2>&1 | Tee-Object -FilePath (Join-Path $results $Log)
    if ($LASTEXITCODE -ne 0) { throw "$Program failed with exit code $LASTEXITCODE. See $results/$Log; no automatic retry." }
}

Push-Location $repoRoot
try {
    $config = Join-Path $PSScriptRoot 'NuGet.WinForms.Offline.Config'
    Invoke-Checked 'dotnet' (@('restore', 'IVSoftware.OnePage.Portable.Mappable.sln', '--configfile', $config,
        '/m:1', '/nr:false', '/p:RestoreDisableParallel=true',
        '/p:NuGetAudit=false', '--verbosity', 'minimal') + $properties) 'restore.txt'
    $assetFiles = @("$portable/obj/project.assets.json", "$native/obj/project.assets.json")
    if ($IncludeHandwritten) {
        Invoke-Checked 'dotnet' (@('restore', "$handwritten/$handwritten.csproj", '--configfile', $config,
            '/m:1', '/nr:false', '/p:RestoreDisableParallel=true',
            '/p:NuGetAudit=false', '--verbosity', 'minimal') + $properties) 'handwritten-restore.txt'
        $assetFiles += "$handwritten/obj/project.assets.json"
    }
    & (Join-Path $PSScriptRoot 'verify-winforms-packages.ps1') -Assets $assetFiles
    if (!$?) { throw 'Package verification failed; build was not started.' }

    $buildOptions = @('-c', 'Debug', '--no-restore', '/m:1', '/nr:false',
        '/p:UseSharedCompilation=false', '--verbosity', 'minimal') + $properties
    Invoke-Checked 'dotnet' (@('build', 'IVSoftware.OnePage.Portable.Mappable.sln') + $buildOptions) 'solution-build.txt'
    $suites = @(
        @{ Name = 'winforms'; Project = $native; Framework = 'net10.0-windows' },
        @{ Name = 'portable'; Project = $portable; Framework = 'net10.0' }
    )
    if ($IncludeHandwritten) {
        Invoke-Checked 'dotnet' (@('build', "$handwritten/$handwritten.csproj") + $buildOptions) 'handwritten-build.txt'
        $suites += @{ Name = 'handwritten-excluded-from-solution'; Project = $handwritten; Framework = 'net10.0' }
    }
    foreach ($suite in $suites) {
        $exe = Join-Path $repoRoot "$($suite.Project)/bin/Debug/$($suite.Framework)/$($suite.Project).exe"
        Invoke-Checked $exe @('--report-trx', '--report-trx-filename', "$($suite.Name).trx",
            '--results-directory', $results, '--timeout', '60s') "$($suite.Name).txt"
    }
    Write-Output "All requested direct executable suites passed. Evidence: $results"
}
finally { Pop-Location }
