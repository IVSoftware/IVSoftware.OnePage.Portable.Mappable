param(
    [Parameter(Mandatory = $true)]
    [string] $ProjectRoot
)

$ErrorActionPreference = 'Stop'
$sdkVersion = (& dotnet --version).Trim()
if ($LASTEXITCODE -ne 0) { throw 'The installed .NET SDK could not be identified.' }
$dotnetRoot = Split-Path -Parent (Get-Command dotnet).Source
$sdkPath = Join-Path $dotnetRoot "sdk/$sdkVersion"
foreach ($assembly in @('NuGet.Common', 'NuGet.Frameworks', 'NuGet.Versioning', 'NuGet.Configuration', 'NuGet.Packaging')) {
    [System.Reflection.Assembly]::LoadFrom((Join-Path $sdkPath "$assembly.dll")) | Out-Null
}
$packageRoot = Join-Path ([Environment]::GetFolderPath('UserProfile')) '.nuget/packages'
$assetsFiles = @(Get-ChildItem -LiteralPath $ProjectRoot -Filter project.assets.json -Recurse -File)
if ($assetsFiles.Count -eq 0) {
    throw 'Restore offline before verifying the resolved package contents.'
}

$packages = @{}
foreach ($assetsFile in $assetsFiles) {
    $assets = Get-Content -LiteralPath $assetsFile.FullName -Raw | ConvertFrom-Json -AsHashtable
    foreach ($entry in $assets.libraries.GetEnumerator()) {
        if ($entry.Value.type -eq 'package') {
            $packages[$entry.Key] = $entry.Value
        }
    }
}

$report = [System.Collections.Generic.List[object]]::new()
foreach ($entry in $packages.GetEnumerator() | Sort-Object Key) {
    $identity = $entry.Key
    $library = $entry.Value
    $installed = Join-Path $packageRoot $library.path
    $metadata = Get-Content -LiteralPath (Join-Path $installed '.nupkg.metadata') -Raw | ConvertFrom-Json
    if ($metadata.source -ne 'https://api.nuget.org/v3/index.json') {
        throw "Unexpected package source on $env:COMPUTERNAME`: $identity at $installed from $($metadata.source)."
    }
    $archivePath = Join-Path $installed ($identity.Replace('/', '.').ToLowerInvariant() + '.nupkg')
    $archiveStream = [System.IO.File]::OpenRead($archivePath)
    try {
        $hash = [System.Security.Cryptography.SHA512]::Create()
        try { $actualHash = [Convert]::ToBase64String($hash.ComputeHash($archiveStream)) }
        finally { $hash.Dispose() }
    }
    finally { $archiveStream.Dispose() }
    $recordedHash = (Get-Content -LiteralPath ($archivePath + '.sha512') -Raw).Trim()
    # NuGet's signed-content hash differs from the SHA512 of the complete signed archive.
    $packageReader = [NuGet.Packaging.PackageArchiveReader]::new($archivePath)
    try { $contentHash = $packageReader.GetContentHash([System.Threading.CancellationToken]::None, $null) }
    finally { $packageReader.Dispose() }
    if ($actualHash -ne $recordedHash -or $contentHash -ne $metadata.contentHash -or $contentHash -ne $library.sha512) {
        throw "Package hash conflict on $env:COMPUTERNAME`: $identity at $installed. No build is authorized with these bytes."
    }

    $archive = [System.IO.Compression.ZipFile]::OpenRead($archivePath)
    $checkedFiles = 0
    try {
        foreach ($file in $archive.Entries) {
            if ($file.Name -ne '' -and $file.FullName -notmatch '^(_rels/|package/|\[Content_Types\]\.xml$)') {
                $installedFile = Join-Path $installed $file.FullName
                if (-not (Test-Path -LiteralPath $installedFile -PathType Leaf)) {
                    throw "Missing installed package file: $identity at $installedFile."
                }
                $zipStream = $file.Open()
                $fileStream = [System.IO.File]::OpenRead($installedFile)
                $zipHash = [System.Security.Cryptography.SHA256]::Create()
                $fileHash = [System.Security.Cryptography.SHA256]::Create()
                try {
                    $expected = [Convert]::ToBase64String($zipHash.ComputeHash($zipStream))
                    $actual = [Convert]::ToBase64String($fileHash.ComputeHash($fileStream))
                    if ($actual -ne $expected) {
                        throw "Installed package content conflict: $identity at $installedFile."
                    }
                    $checkedFiles++
                }
                finally {
                    $zipStream.Dispose()
                    $fileStream.Dispose()
                    $zipHash.Dispose()
                    $fileHash.Dispose()
                }
            }
        }
    }
    finally { $archive.Dispose() }
    $report.Add([ordered]@{ identity = $identity; path = $installed; source = $metadata.source; contentHash = $contentHash; archiveSha512 = $actualHash; verifiedFiles = $checkedFiles })
}

$resultDirectory = Join-Path $ProjectRoot 'verification/results'
[System.IO.Directory]::CreateDirectory($resultDirectory) | Out-Null
[ordered]@{
    machine = $env:COMPUTERNAME
    verifiedUtc = [DateTime]::UtcNow.ToString('O')
    packageRoot = $packageRoot
    packages = $report.ToArray()
} | ConvertTo-Json -Depth 8 | Set-Content -LiteralPath (Join-Path $resultDirectory 'installed-package-provenance.json') -Encoding utf8
Write-Output "Verified $($report.Count) installed nuget.org packages on $env:COMPUTERNAME at $packageRoot."
