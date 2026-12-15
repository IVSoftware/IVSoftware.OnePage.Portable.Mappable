# Nemesis: one offline verification cycle for every test project in the developer solution.
[CmdletBinding()]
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
    @{ Project = 'IVSoftware.OnePage.Portable.Mappable.WinForms.Nemesis.Tests'; Framework = 'net10.0-windows'; Label = 'winforms' }
)
$taskSummary = [ordered]@{
    Machine = $env:COMPUTERNAME
    BuildScope = 'All three test projects in IVSoftware.OnePage.Portable.Mappable.sln and their source dependencies'
    FullPlatformSolutionBuild = $false
    Build = 'NotRun'
    Suites = @()
    Published = $false
}

function Invoke-TaskChecked([string] $Program, [string[]] $Arguments, [string] $LogName) {
    & $Program @Arguments 2>&1 | Tee-Object -FilePath (Join-Path $taskResults $LogName)
    if ($LASTEXITCODE -ne 0) { throw "$Program failed with exit code $LASTEXITCODE; see $taskResults/$LogName. No automatic retry." }
}

Push-Location $taskRoot
try {
    # Fail on topology drift instead of silently omitting a newly included test project.
    $taskSolution = [IO.File]::ReadAllText((Join-Path $taskRoot 'IVSoftware.OnePage.Portable.Mappable.sln'))
    $taskIncludedTests = @([regex]::Matches($taskSolution, 'Project\([^\r\n]+?= "[^"]+", "([^"]+\.csproj)"') |
        ForEach-Object { $_.Groups[1].Value.Replace('\', '/') } |
        Where-Object { [IO.File]::ReadAllText((Join-Path $taskRoot $_)) -match '<IsTestProject>true</IsTestProject>' })
    $taskExpected = @($taskSuites | ForEach-Object { "$($_.Project)/$($_.Project).csproj" })
    if (@(Compare-Object $taskIncludedTests $taskExpected).Count -ne 0) {
        throw 'The suite inventory differs from the developer solution; update the script and filter before claiming complete results.'
    }
    $taskFilter = Join-Path $PSScriptRoot 'Mappable.Tests.slnf'
    $taskFiltered = @((Get-Content -LiteralPath $taskFilter -Raw | ConvertFrom-Json).solution.projects)
    if (@(Compare-Object $taskFiltered $taskExpected).Count -ne 0) {
        throw 'The solution filter differs from the suite inventory.'
    }

    # Restore the same solution members directly; SDK filter parsing can encode parentheses in the checkout path.
    foreach ($taskProject in $taskExpected) {
        $taskLabel = Split-Path (Split-Path $taskProject -Parent) -Leaf
        Invoke-TaskChecked 'dotnet' (@('restore', $taskProject, '--configfile', (Join-Path $PSScriptRoot 'NuGet.WinForms.Offline.Config'),
            '/m:1', '/nr:false', '/p:RestoreDisableParallel=true', '/p:NuGetAudit=false', '--verbosity', 'minimal') + $taskProperties) "restore-$taskLabel.log"
    }
    $taskAssets = @($taskExpected | ForEach-Object { (Split-Path $_ -Parent) + '/obj/project.assets.json' })
    & (Join-Path $PSScriptRoot 'verify-winforms-packages.ps1') -Assets $taskAssets
    if (!$?) { throw 'Canonical installed-package verification failed; no build or execution.' }
    Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'results/winforms/package-verification.txt') -Destination (Join-Path $taskResults 'package-verification.log')

    foreach ($taskProject in $taskExpected) {
        $taskLabel = Split-Path (Split-Path $taskProject -Parent) -Leaf
        Invoke-TaskChecked 'dotnet' (@('build', $taskProject, '--no-restore', '-c', 'Debug', '/m:1', '/nr:false',
            '/p:UseSharedCompilation=false', '--verbosity', 'minimal') + $taskProperties) "build-$taskLabel.log"
    }
    $taskSummary.Build = 'Passed'
    $taskFailed = $false
    foreach ($taskSuite in $taskSuites) {
        if ($taskSuite.Label -eq 'handwritten' -and !$IncludeHandwritten) {
            $taskSummary.Suites += @{ Name = 'handwritten'; Status = 'NotRun'; Reason = 'Use -IncludeHandwritten to permit its existing clipboard diagnostics.' }
            continue
        }
        $taskExecutable = Join-Path $taskRoot "$($taskSuite.Project)/bin/Debug/$($taskSuite.Framework)/$($taskSuite.Project).exe"
        & $taskExecutable --report-trx --report-trx-filename "$($taskSuite.Label).trx" --results-directory $taskResults --timeout 90s --no-progress --no-ansi 2>&1 |
            Tee-Object -FilePath (Join-Path $taskResults "$($taskSuite.Label).log")
        $taskExit = $LASTEXITCODE
        $taskRecord = [ordered]@{ Name = $taskSuite.Label; ExitCode = $taskExit; Status = 'Failed' }
        $taskTrxPath = Join-Path $taskResults "$($taskSuite.Label).trx"
        if (Test-Path -LiteralPath $taskTrxPath) {
            [xml]$taskTrx = Get-Content -LiteralPath $taskTrxPath -Raw
            $taskCounters = $taskTrx.TestRun.ResultSummary.Counters
            $taskRecord.Total = [int]$taskCounters.total
            $taskRecord.Passed = [int]$taskCounters.passed
            $taskRecord.Failed = [int]$taskCounters.failed
            $taskRecord.NotExecuted = [int]$taskCounters.notExecuted
            if ($taskExit -eq 0 -and $taskRecord.Total -gt 0 -and $taskRecord.Passed -eq $taskRecord.Total) {
                $taskRecord.Status = 'Passed'
            }
        }
        if ($taskRecord.Status -ne 'Passed') { $taskFailed = $true }
        $taskSummary.Suites += $taskRecord
    }
    if ($taskFailed) { throw 'At least one suite failed; inspect summary.json and its TRX. No package, deployment, launch or automatic retry was attempted.' }
    if (!$IncludeHandwritten) { Write-Output 'Selected Nemesis suites passed; handwritten execution remains unverified by this run.' }
    else { Write-Output 'All three included test suites passed.' }
}
catch {
    $taskSummary.Error = $_.Exception.Message
    Write-Error $_ -ErrorAction Continue
    exit 1
}
finally {
    $taskSummary | ConvertTo-Json -Depth 6 | Set-Content -LiteralPath (Join-Path $taskResults 'summary.json')
    Write-Output "Verification evidence: $taskResults"
    Pop-Location
}
