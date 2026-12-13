$ErrorActionPreference = 'Stop'
$repoPath = Split-Path (Split-Path $PSScriptRoot -Parent) -Parent
$sourcePath = Join-Path $repoPath 'IVSoftware.OnePage.Portable.Mappable\OPCommand.cs'
$assemblyPath = Join-Path $repoPath 'IVSoftware.OnePage.Portable.Mappable\bin\Debug\netstandard2.0\IVSoftware.OnePage.Portable.Mappable.dll'

# Compile the saved source under another namespace so both versions can be inspected together.
$beforeSource = (Get-Content -Raw (Join-Path $PSScriptRoot 'before-OPCommand.cs.txt')).Replace(
    'namespace IVSoftware.OnePage.Portable.Mappable', 'namespace OPCommandBaseline')
Add-Type -TypeDefinition ("#nullable enable`n" + $beforeSource) -IgnoreWarnings
$updatedAssembly = [System.Reflection.Assembly]::LoadFrom($assemblyPath)
$flags = [System.Reflection.BindingFlags]'Public, Instance, Static, DeclaredOnly'

foreach ($typeName in @('OPCommand', 'OPCommand`1', 'WeakEventManager')) {
    $beforeType = ('OPCommandBaseline.' + $typeName) -as [type]
    $afterType = $updatedAssembly.GetType('IVSoftware.OnePage.Portable.Mappable.' + $typeName, $true)
    $beforeMembers = @($beforeType.GetMembers($flags) | ForEach-Object { $_.MemberType.ToString() + ' ' + $_.ToString() } | Sort-Object)
    $afterMembers = @($afterType.GetMembers($flags) | ForEach-Object { $_.MemberType.ToString() + ' ' + $_.ToString() } | Sort-Object)
    $differences = @(Compare-Object $beforeMembers $afterMembers)
    if ($differences.Count) { throw ($typeName + ': public members changed: ' + ($differences | Out-String)) }
    $beforeInterfaces = @($beforeType.GetInterfaces() | ForEach-Object FullName | Sort-Object)
    $afterInterfaces = @($afterType.GetInterfaces() | ForEach-Object FullName | Sort-Object)
    if (($beforeInterfaces -join ';') -ne ($afterInterfaces -join ';')) { throw ($typeName + ': public interfaces changed') }
    if ($beforeType.BaseType.FullName -ne $afterType.BaseType.FullName -or $beforeType.Attributes -ne $afterType.Attributes) {
        throw ($typeName + ': public type declaration changed')
    }
    'PASS: public API preserved for ' + $typeName
}

if (Select-String -LiteralPath $sourcePath -Pattern '\bWeakReference\b' -Quiet) {
    throw 'OPCommand.cs still references WeakReference.'
}
'PASS: OPCommand.cs contains no WeakReference usage.'
