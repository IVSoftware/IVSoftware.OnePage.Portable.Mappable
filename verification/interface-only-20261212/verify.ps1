[CmdletBinding()]
param(
    [ValidateSet('Source','Package')][string]$Phase='Source',
    [ValidateRange(1,10)][int]$Iteration=1,
    [string]$PackageVersion='1.0.0-alpha.interfaceonly.20261212.1'
)
$ErrorActionPreference='Stop'
$env:DOTNET_CLI_TELEMETRY_OPTOUT='1'
$env:TESTINGPLATFORM_TELEMETRY_OPTOUT='1'
$repo=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../..'))
$umbrella=Split-Path $repo -Parent
$mappable=Join-Path $repo 'IVSoftware.OnePage.Portable.Mappable/IVSoftware.OnePage.Portable.Mappable.csproj'
$interface=Join-Path $umbrella 'IVSoftware.OnePage.Portable.Interface/IVSoftware.OnePage.Portable.Interface/IVSoftware.OnePage.Portable.Interface.csproj'
$tests=Join-Path $repo 'IVSoftware.OnePage.Portable.Mappable.Analyzers.Tests/IVSoftware.OnePage.Portable.Mappable.Analyzers.Tests.csproj'
$results=Join-Path $PSScriptRoot "results/$Phase-$Iteration"
New-Item -ItemType Directory -Force -Path $results | Out-Null
$flags=@('-c','Debug','--no-restore','-m:1','-nr:false','/p:UseSharedCompilation=false','/p:SignAssembly=false','/p:TreatWarningsAsErrors=false','/p:WarningsAsErrors=','/p:GeneratePackageOnBuild=false')
function Invoke-Dotnet([string]$Name,[string[]]$Arguments,[switch]$ExpectDiagnostic) {
    $log=Join-Path $results "$Name.log"
    & dotnet @Arguments *> $log
    $taskExit=$LASTEXITCODE
    Get-Content -LiteralPath $log -Tail 16 | Write-Host
    if($ExpectDiagnostic) {
        $text=[IO.File]::ReadAllText($log)
        if($taskExit -eq 0 -or $text -notmatch 'error OPMAP001:'){throw "Expected OPMAP001 build rejection did not occur: $Name"}
        if($text -match 'error (?!OPMAP001:)[A-Z]+\d+:'){throw "Unexpected additional build error in $Name"}
        if($text -match 'AD0001|CS8032|CS9057'){throw "Analyzer failed to load or execute: $Name"}
    } elseif($taskExit -ne 0){throw "$Name failed (exit $taskExit). See $log"}
    return $log
}
if($Phase -eq 'Source') {
    $null=Invoke-Dotnet 'restore' @('restore',$tests,'--configfile',"$PSScriptRoot/NuGet.Public.Config",'--disable-parallel','-m:1','-nr:false')
    $checker=Join-Path $umbrella 'IVSoftware.OnePage.Maui.Clickables/verification/views-xaml-20261208/verify-installed-packages.ps1'
    & $checker -Project $tests -TargetPattern '^net10\.0$|^\.NETStandard'
    if(!$?){throw 'Installed package provenance verification failed.'}
    $null=Invoke-Dotnet 'build' (@('build',$tests)+$flags)
    $exe=Join-Path (Split-Path $tests) 'bin/Debug/net10.0/IVSoftware.OnePage.Portable.Mappable.Analyzers.Tests.exe'
    & $exe --report-trx --report-trx-filename analyzer.trx --results-directory $results *> "$results/tests.log"
    $taskExit=$LASTEXITCODE
    Get-Content "$results/tests.log" -Tail 22
    if($taskExit -ne 0){throw "Direct MSTest runner failed ($taskExit)."}
    Write-Output "Source BOK and analyzer tests passed; iteration $Iteration."
    exit 0
}
if($PackageVersion -notmatch '^1\.0\.0-alpha\.interfaceonly\.\d{8}\.[1-9]\d*$'){throw 'Use a unique alpha checkpoint version.'}
$feed='D:\IVSoftware.Local.Nuget'
if(!(Test-Path -LiteralPath $feed -PathType Container)){throw 'Established local alpha feed is unavailable.'}
foreach($id in @('IVSoftware.OnePage.Portable.Interface','IVSoftware.OnePage.Portable.Mappable')) {
    if(Test-Path -LiteralPath (Join-Path $feed "$id.$PackageVersion.nupkg")){throw "Alpha version already exists; preserve it and select a fresh version: $id $PackageVersion"}
}
$null=Invoke-Dotnet 'pack-interface' (@('pack',$interface)+$flags+@("/p:PackageVersion=$PackageVersion",'-o',$feed))
$null=Invoke-Dotnet 'pack-mappable' (@('pack',$mappable)+$flags+@("/p:PackageVersion=$PackageVersion",'-o',$feed))
Add-Type -AssemblyName System.IO.Compression.FileSystem
$package=Join-Path $feed "IVSoftware.OnePage.Portable.Mappable.$PackageVersion.nupkg"
$zip=[IO.Compression.ZipFile]::OpenRead($package)
try {
    $analyzers=@($zip.Entries | Where-Object {$_.FullName -eq 'analyzers/dotnet/cs/IVSoftware.OnePage.Portable.Mappable.Analyzers.dll'})
    if($analyzers.Count -ne 1){throw 'Package does not contain exactly one analyzer at the NuGet convention path.'}
    $entry=@($zip.Entries | Where-Object {$_.FullName -like '*.nuspec'})[0]
    $reader=[IO.StreamReader]::new($entry.Open())
    try{$nuspec=$reader.ReadToEnd()}finally{$reader.Dispose()}
    if($nuspec -match 'dependency id="[^"]*(CodeAnalysis|Analyzers)'){throw 'Roslyn/analyzer leaked into runtime dependencies.'}
    if($nuspec -notmatch [regex]::Escape('id="IVSoftware.OnePage.Portable.Interface" version="'+$PackageVersion+'"')){throw 'Package dependency does not select the matching Interface alpha.'}
} finally {$zip.Dispose()}
$consumer=Join-Path $PSScriptRoot 'Consumer/Consumer.csproj'
$versionFlag="/p:InterfaceOnlyPackageVersion=$PackageVersion"
$null=Invoke-Dotnet 'consumer-restore' @('restore',$consumer,'--configfile',"$PSScriptRoot/NuGet.Consumer.Config",'--disable-parallel','-m:1','-nr:false',$versionFlag)
$null=Invoke-Dotnet 'consumer-valid' (@('build',$consumer)+$flags+@($versionFlag,'/p:ConsumerCase=GOOD'))
$consumerExe=Join-Path $PSScriptRoot 'Consumer/bin/Debug/net10.0/Consumer.exe'
& $consumerExe *> "$results/consumer-metadata.log"
if($LASTEXITCODE -ne 0){throw 'Compiled package metadata check failed.'}
Get-Content "$results/consumer-metadata.log"
foreach($case in @('BAD_EXPLICIT','BAD_INFERRED','BAD_CAST','BAD_FORWARD','BAD_METHOD_GROUP')) {
    $null=Invoke-Dotnet "consumer-$case" (@('build',$consumer)+$flags+@($versionFlag,"/p:ConsumerCase=$case")) -ExpectDiagnostic
}
# Finish with a successful consumer build after the deliberately rejected compilations.
$null=Invoke-Dotnet 'consumer-final' (@('build',$consumer)+$flags+@($versionFlag,'/p:ConsumerCase=GOOD'))
[pscustomobject]@{Status='BOK';PackageVersion=$PackageVersion;AnalyzerEntry=$analyzers[0].FullName;RejectedConsumers=5;ManualAnalyzerReference=$false;Published=$false} |
    ConvertTo-Json | Set-Content "$results/summary.json"
Get-Content "$results/summary.json"
