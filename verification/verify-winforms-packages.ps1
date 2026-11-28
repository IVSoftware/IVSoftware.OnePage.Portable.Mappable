# Nemesis: read-only verification of installed packages; never retrieves or modifies packages.
param([string[]] $Assets = @(
    'IVSoftware.OnePage.Portable.Mappable/obj/project.assets.json',
    'IVSoftware.OnePage.Portable.Mappable.Nemesis.Tests/obj/project.assets.json',
    'IVSoftware.OnePage.Portable.Mappable.MSTest/obj/project.assets.json'
))

$ErrorActionPreference = 'Stop'
$env:DOTNET_CLI_TELEMETRY_OPTOUT = '1'
$env:NUGET_CERT_REVOCATION_MODE = 'offline'
$repoRoot = Split-Path $PSScriptRoot -Parent
$evidence = Join-Path $PSScriptRoot 'results/winforms'
New-Item -ItemType Directory -Path $evidence -Force | Out-Null
$log = Join-Path $evidence 'package-verification.txt'
Set-Content -LiteralPath $log -Value "Machine: $env:COMPUTERNAME; offline installed-package verification."
$seen = @{}
foreach ($assetPath in $Assets) {
    $graph = Get-Content -LiteralPath (Join-Path $repoRoot $assetPath) -Raw | ConvertFrom-Json
    foreach ($library in $graph.libraries.PSObject.Properties) {
        if ($library.Value.type -ne 'package' -or $seen.ContainsKey($library.Name)) { continue }
        $folder = $null
        foreach ($root in $graph.packageFolders.PSObject.Properties.Name) {
            $candidate = Join-Path $root $library.Value.path
            if (Test-Path -LiteralPath $candidate) { $folder = $candidate; break }
        }
        if (!$folder) { throw "Missing installed package $($library.Name). No online retrieval is authorized by this script." }
        $metadata = Get-Content -LiteralPath (Join-Path $folder '.nupkg.metadata') -Raw | ConvertFrom-Json
        if ($metadata.source -ne 'https://api.nuget.org/v3/index.json' -or $metadata.contentHash -ne $library.Value.sha512) {
            throw "Source/content-hash conflict: $($library.Name); $folder; source $($metadata.source)."
        }
        $archivePath = Join-Path $folder ($library.Value.path.Replace('/', '.') + '.nupkg')
        $archiveHash = [Convert]::ToBase64String([Security.Cryptography.SHA512]::HashData([IO.File]::ReadAllBytes($archivePath)))
        $storedArchiveHash = (Get-Content -LiteralPath ($archivePath + '.sha512') -Raw).Trim()
        if ($archiveHash -ne $storedArchiveHash) { throw "Archive SHA512 conflict: $archivePath" }

        # NuGet's signed-package content hash differs from the raw archive SHA512 above.
        $verification = @(& dotnet nuget verify $archivePath --all --verbosity normal 2>&1)
        if ($LASTEXITCODE -ne 0) { $verification | Add-Content -LiteralPath $log; throw "Signature verification failed: $archivePath" }
        $output = $verification -join "`n"
        $verification | Add-Content -LiteralPath $log
        if (!$output.Contains("Content hash: $($metadata.contentHash)") -or
            !$output.Contains('Service index: https://api.nuget.org/v3/index.json')) {
            throw "Canonical repository signature/content hash was not established: $archivePath"
        }

        $archive = [IO.Compression.ZipFile]::OpenRead($archivePath)
        try {
            foreach ($relativePath in $library.Value.files) {
                $entry = $archive.GetEntry($relativePath)
                if ($null -eq $entry) { continue } # NuGet-generated metadata is outside the archive.
                $installedPath = Join-Path $folder $relativePath
                $stream = $entry.Open()
                try { $expected = [Security.Cryptography.SHA256]::HashData($stream) }
                finally { $stream.Dispose() }
                $actual = [Security.Cryptography.SHA256]::HashData([IO.File]::ReadAllBytes($installedPath))
                if ([Convert]::ToHexString($expected) -ne [Convert]::ToHexString($actual)) {
                    throw "Installed-file conflict: $($library.Name); $installedPath"
                }
            }
        }
        finally { $archive.Dispose() }
        $seen[$library.Name] = $true
    }
}
Write-Output "Verified $($seen.Count) installed nuget.org packages on $env:COMPUTERNAME; signature details and offline revocation limitations: $log"
