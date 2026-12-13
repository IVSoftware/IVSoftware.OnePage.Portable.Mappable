$ErrorActionPreference = 'Stop'
$env:DOTNET_CLI_TELEMETRY_OPTOUT = '1'
$taskResults = [ordered]@{ Prisma=0 }
foreach ($taskComponent in 'Clickables','Deck','NavSearchBar','Views') {
    $taskDemo = 'IVSoftware.OnePage.WinForms.'+$taskComponent+'.Demo'
    foreach ($taskProcess in @(Get-Process -Name $taskDemo -ErrorAction SilentlyContinue)) {
        if (!$taskProcess.CloseMainWindow() -or !$taskProcess.WaitForExit(10000)) { throw "$taskDemo did not close normally; no forced termination was attempted." }
    }
    $taskProject = Join-Path 'D:\Codex\IVSoftware\Quatch' ('IVSoftware.OnePage.WinForms.'+$taskComponent+'\'+$taskDemo+'\'+$taskDemo+'.csproj')
    Write-Output ('Building '+$taskDemo)
    & dotnet build $taskProject --no-restore -c Debug -f net10.0-windows /m:1 /p:BuildProjectReferences=false /p:UseSharedCompilation=false /p:SignAssembly=false /p:TreatWarningsAsErrors=false /p:WarningsAsErrors= /p:GeneratePackageOnBuild=false --verbosity minimal
    $taskExit = $LASTEXITCODE
    $taskResults[$taskComponent] = $taskExit
    $taskResults | ConvertTo-Json | Set-Content -LiteralPath (Join-Path $PSScriptRoot 'build-results.json')
    if ($taskExit -ne 0) { throw "$taskDemo build failed; no deployment or launch followed." }
}
