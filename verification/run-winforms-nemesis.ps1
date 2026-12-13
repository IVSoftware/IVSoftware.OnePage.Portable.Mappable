# Nemesis: keep the historical entry point aligned with the current solution's suites.
[CmdletBinding()]
param([switch] $IncludeHandwritten)

& (Join-Path $PSScriptRoot 'verify-mappable.ps1') @PSBoundParameters
exit $LASTEXITCODE
