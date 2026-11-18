param([switch] $HandwrittenOnly)

$ErrorActionPreference = 'Stop'
$projectRoot = Split-Path -Parent $PSScriptRoot
$env:DOTNET_CLI_TELEMETRY_OPTOUT = '1'
$env:TESTINGPLATFORM_TELEMETRY_OPTOUT = '1'
Push-Location $projectRoot
try {
    & dotnet restore ./IVSoftware.OnePage.Portable.Prisma.sln --configfile ./verification/NuGet.Offline.Config --disable-parallel /m:1 /nr:false /p:BuildInParallel=false /p:NuGetAudit=false /p:SignAssembly=false /p:TreatWarningsAsErrors=false /p:WarningsAsErrors=
    if ($LASTEXITCODE -ne 0) { throw 'Offline restore failed. Obtain the declared canonical package before retrying; no alternate package or feed was selected.' }

    & ./verification/verify-installed-packages.ps1 -ProjectRoot $projectRoot

    & dotnet build ./IVSoftware.OnePage.Portable.Prisma.sln --no-restore -c Debug /m:1 /nr:false /p:BuildInParallel=false /p:UseSharedCompilation=false /p:GeneratePackageOnBuild=false /p:SignAssembly=false /p:TreatWarningsAsErrors=false /p:WarningsAsErrors=
    if ($LASTEXITCODE -ne 0) { throw 'The solution build failed; no test executable or packaging step was started.' }

    $suites = @('IVSoftware.OnePage.Portable.Prisma.MSTest')
    if (-not $HandwrittenOnly) { $suites += 'IVSoftware.OnePage.Portable.Prisma.Nemesis.Tests' }
    foreach ($suite in $suites) {
        $runner = Join-Path $projectRoot "$suite/bin/Debug/net10.0/$suite.exe"
        $results = Join-Path $projectRoot "verification/results/$suite"
        if (-not (Test-Path -LiteralPath $runner -PathType Leaf)) { throw "The built direct MSTest runner is missing: $runner" }
        & $runner --results-directory $results --minimum-expected-tests 1 --timeout 60s
        if ($LASTEXITCODE -ne 0) { throw "The $suite direct MSTest run failed. Its exit code is $LASTEXITCODE." }
    }
    Write-Output 'Source verification passed. No package was installed, copied to a feed, published, or deployed.'
}
finally { Pop-Location }
