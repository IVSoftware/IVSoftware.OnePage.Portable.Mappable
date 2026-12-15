# Nemesis: check four packaged snippets, expand the lateral pair, and optionally compile/run its witness.
[CmdletBinding()]
param([switch] $Compile, [string] $ResultsDirectory)

$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $false
$env:DOTNET_CLI_TELEMETRY_OPTOUT = '1'
$taskNewLine = [Environment]::NewLine
$taskRoot = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../..'))
$taskMauiRoot = Join-Path (Split-Path $taskRoot -Parent) 'IVSoftware.OnePage.Maui.Mappable'
$taskResults = if ($ResultsDirectory) { [IO.Path]::GetFullPath($ResultsDirectory) } else { Join-Path $taskRoot ('verification/results/snippets/' + (Get-Date -Format 'yyyyMMdd-HHmmss')) }
New-Item -ItemType Directory -Path $taskResults -Force | Out-Null
$taskSummary = [ordered]@{ StaticAssets = 'NotRun'; Compilation = 'NotRun'; RuntimeWitness = 'NotRun'; PackageCreated = $false; Published = $false }
$taskProperties = @('/p:SignAssembly=false', '/p:GeneratePackageOnBuild=false', '/p:TreatWarningsAsErrors=false', '/p:WarningsAsErrors=')

function Invoke-Checked([string] $Name, [string[]] $Arguments) {
    & dotnet @Arguments *> (Join-Path $taskResults "$Name.log")
    $taskCode = $LASTEXITCODE
    Get-Content -LiteralPath (Join-Path $taskResults "$Name.log") -Tail 12
    if ($taskCode -ne 0) { throw "$Name failed ($taskCode); no automatic retry. See $taskResults/$Name.log" }
}

function Expand-Snippet([string] $Path, [string] $Name, [string] $File) {
    [xml]$taskSnippet = [IO.File]::ReadAllText($Path)
    $taskNs = [Xml.XmlNamespaceManager]::new($taskSnippet.NameTable)
    $taskNs.AddNamespace('s', 'http://schemas.microsoft.com/VisualStudio/2005/CodeSnippet')
    $taskCode = $taskSnippet.SelectSingleNode('//s:Code', $taskNs).InnerText
    foreach ($taskLiteral in @($taskSnippet.SelectNodes('//s:Declarations/s:Literal', $taskNs))) {
        $taskToken = '$' + $taskLiteral.ID + '$'
        $taskValue = switch ($taskLiteral.ID) { 'name' { $Name } 'base' { 'ContentView' } default { [string]$taskLiteral.Default } }
        $taskCode = $taskCode.Replace($taskToken, $taskValue)
    }
    $taskCode = $taskCode.Replace('$end$', '')
    if ($taskCode -match '\$[A-Za-z_][A-Za-z0-9_]*\$') { throw "Unexpanded snippet placeholder in $Path" }
    $taskImports = @($taskSnippet.SelectNodes('//s:Imports/s:Import/s:Namespace', $taskNs) | ForEach-Object { 'using ' + $_.InnerText + ';' })
    $taskSource = ($taskImports -join $taskNewLine) + $taskNewLine + 'namespace IVSoftware.OnePage.SnippetVerification;' + $taskNewLine + $taskCode
    [IO.File]::WriteAllText((Join-Path $taskResults $File), $taskSource, [Text.UTF8Encoding]::new($false))
}

try {
    $taskPortableProject = Join-Path $taskRoot 'IVSoftware.OnePage.Portable.Mappable/IVSoftware.OnePage.Portable.Mappable.csproj'
    $taskMauiProject = Join-Path $taskMauiRoot 'IVSoftware.OnePage.Maui.Mappable/IVSoftware.OnePage.Maui.Mappable.csproj'
    $taskPortableSnippet = Join-Path $taskRoot 'IVSoftware.OnePage.Portable.Mappable/snippets/opportable.snippet'
    $taskMauiSnippet = Join-Path $taskMauiRoot 'IVSoftware.OnePage.Maui.Mappable/snippets/opmaui.snippet'
    $taskBvpSnippet = Join-Path $taskRoot 'IVSoftware.OnePage.Portable.Mappable/snippets/bvp.snippet'
    $taskXbvpSnippet = Join-Path $taskMauiRoot 'IVSoftware.OnePage.Maui.Mappable/snippets/opxbvp.snippet'
    $taskExpectedSnippets = @($taskPortableSnippet, $taskBvpSnippet, $taskMauiSnippet, $taskXbvpSnippet) | ForEach-Object { [IO.Path]::GetFullPath($_) }
    $taskActualSnippets = @(
        Get-ChildItem -LiteralPath $taskRoot, $taskMauiRoot -Filter '*.snippet' -Recurse -File |
            Where-Object { $_.FullName -notmatch '[\\/](bin|obj|results|\.git)[\\/]' } |
            ForEach-Object FullName
    )
    if (@(Compare-Object $taskActualSnippets $taskExpectedSnippets).Count -ne 0) { throw 'The two repositories must contain exactly opportable, bvp, opmaui, and opxbvp snippet files.' }

    $taskAssets = @()
    foreach ($taskOwner in @(
        @{ Project = $taskPortableProject; Shortcut = 'opportable' },
        @{ Project = $taskPortableProject; Shortcut = 'bvp' },
        @{ Project = $taskMauiProject; Shortcut = 'opmaui' },
        @{ Project = $taskMauiProject; Shortcut = 'opxbvp' }
    )) {
        [xml]$taskProjectXml = [IO.File]::ReadAllText($taskOwner.Project)
        foreach ($taskAsset in @(
            @{ Source = "snippets/$($taskOwner.Shortcut).snippet"; Target = 'snippets/' },
            @{ Source = 'ReadMe.md'; Target = '/' },
            @{ Source = '../AGENT.README.md'; Target = '/' },
            @{ Source = '../RELEASE-NOTES.md'; Target = '/' }
        )) {
            $taskNodes = @($taskProjectXml.SelectNodes('//None') | Where-Object {
                $_.GetAttribute('Include').Replace('\', '/') -eq $taskAsset.Source -and
                $_.GetAttribute('Pack') -eq 'true' -and $_.GetAttribute('PackagePath') -eq $taskAsset.Target
            })
            if ($taskNodes.Count -ne 1) { throw "Missing or duplicate packaging declaration: $($taskOwner.Project) -> $($taskAsset.Source)" }
            $taskSourcePath = [IO.Path]::GetFullPath((Join-Path (Split-Path $taskOwner.Project -Parent) $taskAsset.Source))
            if (!(Test-Path -LiteralPath $taskSourcePath -PathType Leaf)) { throw "Missing packaged source: $taskSourcePath" }
            $taskAssets += @{ Project = $taskOwner.Project; Source = $taskSourcePath; PackagePath = $taskAsset.Target + [IO.Path]::GetFileName($taskSourcePath) }
        }
        [xml]$taskSnippetXml = [IO.File]::ReadAllText((Join-Path (Split-Path $taskOwner.Project -Parent) "snippets/$($taskOwner.Shortcut).snippet"))
        if ($taskSnippetXml.CodeSnippets.CodeSnippet.Header.Shortcut -ne $taskOwner.Shortcut) { throw 'Snippet shortcut mismatch.' }
    }
    $taskSummary.StaticAssets = 'Passed'
    $taskSummary.Assets = $taskAssets
    Expand-Snippet $taskPortableSnippet 'ScaffoldProbe' 'Portable.cs'
    Expand-Snippet $taskPortableSnippet 'HeadlessProbe' 'Headless.cs'
    Expand-Snippet $taskMauiSnippet 'ScaffoldProbe' 'Native.cs'
    Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'Program.cs') -Destination (Join-Path $taskResults 'Program.cs')

    if ($Compile) {
        $taskExtensions = Join-Path $taskMauiRoot 'IVSoftware.OnePage.Maui.Mappable/Extensions.cs'
        # Use the maintained portable project and actual MAUI helper used by the snippet.
        # Interface comes through the declared published package, never a source/binary substitute.
        $taskPortableXml = [Security.SecurityElement]::Escape($taskPortableProject)
        $taskExtensionsXml = [Security.SecurityElement]::Escape($taskExtensions)
        $taskProject = @"
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <OutputType>Exe</OutputType>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
    <IsPackable>false</IsPackable>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="Microsoft.Maui.Controls" Version="10.0.110" />
    <ProjectReference Include="$taskPortableXml" />
    <Compile Include="$taskExtensionsXml" Link="Production/Extensions.cs" />
  </ItemGroup>
</Project>
"@
        $taskProjectPath = Join-Path $taskResults 'Snippets.Checks.csproj'
        [IO.File]::WriteAllText($taskProjectPath, $taskProject, [Text.UTF8Encoding]::new($false))
        Invoke-Checked 'restore' (@('restore', $taskProjectPath, '--configfile', (Join-Path $taskRoot 'verification/NuGet.WinForms.Offline.Config'), '/m:1', '/nr:false', '/p:NuGetAudit=false', '--verbosity', 'minimal') + $taskProperties)
        $taskRelativeAssets = [IO.Path]::GetRelativePath($taskRoot, (Join-Path $taskResults 'obj/project.assets.json'))
        & (Join-Path $taskRoot 'verification/verify-winforms-packages.ps1') -Assets @($taskRelativeAssets)
        if (!$?) { throw 'Installed-package provenance verification failed.' }
        Copy-Item -LiteralPath (Join-Path $taskRoot 'verification/results/winforms/package-verification.txt') -Destination (Join-Path $taskResults 'package-verification.log')
        Invoke-Checked 'build' (@('build', $taskProjectPath, '--no-restore', '-c', 'Debug', '/m:1', '/nr:false', '/p:UseSharedCompilation=false', '--verbosity', 'minimal') + $taskProperties)
        $taskSummary.Compilation = 'Passed'
        $taskExe = Join-Path $taskResults 'bin/Debug/net10.0/Snippets.Checks.exe'
        & $taskExe *> (Join-Path $taskResults 'run.log')
        $taskCode = $LASTEXITCODE
        Get-Content -LiteralPath (Join-Path $taskResults 'run.log')
        if ($taskCode -ne 0) { throw "Generated snippet witness failed ($taskCode)." }
        $taskSummary.RuntimeWitness = 'Passed'
    }
    Write-Output "Canonical snippet checks completed: $taskResults"
}
catch {
    $taskSummary.Error = $_.Exception.Message
    Write-Error $_ -ErrorAction Continue
    exit 1
}
finally {
    $taskSummary | ConvertTo-Json -Depth 6 | Set-Content -LiteralPath (Join-Path $taskResults 'summary.json')
}
