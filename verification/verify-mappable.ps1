# One offline verification cycle for the renamed foundation and its Windows consumer.
param([switch] $IncludeHandwritten)

$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $false
$env:DOTNET_CLI_TELEMETRY_OPTOUT = '1'
$env:TESTINGPLATFORM_TELEMETRY_OPTOUT = '1'
$taskRoot = Split-Path $PSScriptRoot -Parent
$taskResults = Join-Path $PSScriptRoot ('results/mappable/' + (Get-Date -Format 'yyyyMMdd-HHmmss'))
New-Item -ItemType Directory -Path $taskResults -Force | Out-Null
$taskProperties = @('/p:SignAssembly=false', '/p:GeneratePackageOnBuild=false',
    '/p:TreatWarningsAsErrors=false', '/p:WarningsAsErrors=')
$taskSuites = @(
    @{ Project = 'IVSoftware.OnePage.Portable.Mappable.MSTest'; Framework = 'net10.0-windows'; Label = 'handwritten' },
    @{ Project = 'IVSoftware.OnePage.Portable.Mappable.Nemesis.Tests'; Framework = 'net10.0'; Label = 'portable' },
    @{ Project = 'IVSoftware.OnePage.Portable.Mappable.WinForms.Nemesis.Tests'; Framework = 'net10.0-windows'; Label = 'native' }
)
$taskDemo = 'IVSoftware.OnePage.WinForms.Prisma.Demo'
$taskProjects = @($taskSuites | ForEach-Object { "$($_.Project)/$($_.Project).csproj" }) + @("$taskDemo/$taskDemo.csproj")

function Invoke-TaskChecked([string] $Program, [string[]] $Arguments, [string] $LogName) {
    & $Program @Arguments 2>&1 | Tee-Object -FilePath (Join-Path $taskResults $LogName)
    if ($LASTEXITCODE -ne 0) { throw "$Program failed with exit code $LASTEXITCODE; see $taskResults/$LogName. No automatic retry or launch." }
}

Push-Location $taskRoot
try {
    $taskAssets = @('IVSoftware.OnePage.Portable.Mappable/obj/project.assets.json')
    $taskIndex = 0
    foreach ($project in $taskProjects) {
        Invoke-TaskChecked 'dotnet' (@('restore', $project, '--configfile', (Join-Path $PSScriptRoot 'NuGet.WinForms.Offline.Config'),
            '/m:1', '/nr:false', '/p:RestoreDisableParallel=true', '/p:NuGetAudit=false', '--verbosity', 'minimal') + $taskProperties) "restore-$taskIndex.txt"
        $taskAssets += (Split-Path $project -Parent) + '/obj/project.assets.json'
        $taskIndex++
    }
    & (Join-Path $PSScriptRoot 'verify-winforms-packages.ps1') -Assets $taskAssets
    if (!$?) { throw 'Canonical installed-package verification failed; no build or launch.' }

    $taskIndex = 0
    foreach ($project in $taskProjects) {
        Invoke-TaskChecked 'dotnet' (@('build', $project, '--no-restore', '-c', 'Debug', '/m:1', '/nr:false',
            '/p:UseSharedCompilation=false', '--verbosity', 'minimal') + $taskProperties) "build-$taskIndex.txt"
        $taskIndex++
    }
    foreach ($suite in $taskSuites) {
        if ($suite.Label -eq 'handwritten' -and !$IncludeHandwritten) {
            Write-Output 'Handwritten suite built; execution is opt-in because its existing diagnostics write to the clipboard.'
            continue
        }
        $executable = Join-Path $taskRoot "$($suite.Project)/bin/Debug/$($suite.Framework)/$($suite.Project).exe"
        Invoke-TaskChecked $executable @('--report-trx', '--report-trx-filename', "$($suite.Label).trx",
            '--results-directory', $taskResults, '--timeout', '60s') "$($suite.Label).txt"
    }
    Write-Output "Mappable verification passed. Evidence: $taskResults"
}
finally { Pop-Location }
