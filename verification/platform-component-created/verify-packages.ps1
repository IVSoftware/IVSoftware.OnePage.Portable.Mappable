# Read-only installed-package verification; no network retrieval or package changes.
param([Parameter(Mandatory)][string[]] $Assets)
$ErrorActionPreference = 'Stop'
$taskSdk = Join-Path 'C:\Program Files\dotnet\sdk' (& dotnet --version)
Add-Type -Path (Join-Path $taskSdk 'NuGet.Common.dll'),
    (Join-Path $taskSdk 'NuGet.Versioning.dll'), (Join-Path $taskSdk 'NuGet.Packaging.dll')
$taskSeen = @{}
foreach ($taskAsset in $Assets) {
    $taskGraph = Get-Content -LiteralPath $taskAsset -Raw | ConvertFrom-Json
    $taskSelectedPackages = @{}
    foreach ($taskTarget in $taskGraph.targets.PSObject.Properties) {
        if ($taskTarget.Name -eq 'net10.0-windows' -or
            $taskTarget.Name -eq 'net10.0-windows10.0.19041.0' -or
            $taskTarget.Name -eq 'net10.0-windows10.0.19041.0/win-x64') {
            foreach ($taskEntry in $taskTarget.Value.PSObject.Properties) {
                $taskSelectedPackages[$taskEntry.Name] = $true
            }
        }
    }
    foreach ($taskLibrary in $taskGraph.libraries.PSObject.Properties) {
        if ($taskLibrary.Value.type -eq 'package' -and $taskSelectedPackages.ContainsKey($taskLibrary.Name) -and
            !$taskSeen.ContainsKey($taskLibrary.Name)) {
            $taskFolder = $null
            foreach ($taskRoot in $taskGraph.packageFolders.PSObject.Properties.Name) {
                $taskCandidate = Join-Path $taskRoot $taskLibrary.Value.path
                if (Test-Path -LiteralPath $taskCandidate) { $taskFolder = $taskCandidate; break }
            }
            if (!$taskFolder) { throw "Missing installed package: $($taskLibrary.Name)" }
            $taskMetadata = Get-Content -LiteralPath (Join-Path $taskFolder '.nupkg.metadata') -Raw | ConvertFrom-Json
            $taskArchivePath = Join-Path $taskFolder ($taskLibrary.Value.path.Replace('/', '.') + '.nupkg')
            $taskArchiveHash = [Convert]::ToBase64String([Security.Cryptography.SHA512]::HashData([IO.File]::ReadAllBytes($taskArchivePath)))
            $taskStoredHash = (Get-Content -LiteralPath ($taskArchivePath + '.sha512') -Raw).Trim()
            $taskReader = [NuGet.Packaging.PackageArchiveReader]::new($taskArchivePath)
            try { $taskContentHash = $taskReader.GetContentHash([Threading.CancellationToken]::None, $null) }
            finally { $taskReader.Dispose() }
            if ($taskMetadata.source -ne 'https://api.nuget.org/v3/index.json' -or
                $taskContentHash -ne $taskMetadata.contentHash -or
                $taskContentHash -ne $taskLibrary.Value.sha512 -or $taskArchiveHash -ne $taskStoredHash) {
                throw "Package source or content-hash conflict: $($taskLibrary.Name); $taskFolder; source $($taskMetadata.source)"
            }
            $taskArchive = [IO.Compression.ZipFile]::OpenRead($taskArchivePath)
            try {
                foreach ($taskRelative in $taskLibrary.Value.files) {
                    $taskEntry = $taskArchive.GetEntry($taskRelative)
                    if ($null -ne $taskEntry) {
                        $taskStream = $taskEntry.Open()
                        try { $taskExpected = [Security.Cryptography.SHA256]::HashData($taskStream) }
                        finally { $taskStream.Dispose() }
                        $taskActual = [Security.Cryptography.SHA256]::HashData([IO.File]::ReadAllBytes((Join-Path $taskFolder $taskRelative)))
                        if ([Convert]::ToHexString($taskExpected) -ne [Convert]::ToHexString($taskActual)) {
                            throw "Installed file differs from archive: $taskFolder; $taskRelative"
                        }
                    }
                }
            }
            finally { $taskArchive.Dispose() }
            $taskSeen[$taskLibrary.Name] = $true
            if ($taskSeen.Count % 20 -eq 0) { "Verified $($taskSeen.Count) Windows/test packages..." }
        }
    }
}
"$env:COMPUTERNAME verified $($taskSeen.Count) installed nuget.org packages, archive/content hashes and installed files."
