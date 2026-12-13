# OPCommand portable verification — December 7, 2026

`OPCommand.cs` now uses strong multicast delegates and a locked subscription
snapshot. It contains no `WeakReference` usage. Subscribers must unsubscribe
when a longer-lived command should release them. The public `WeakEventManager`
name and all public signatures remain unchanged for compatibility.

Verification on ASTRALIS:

- The actual `netstandard2.0` Mappable library built successfully in Debug.
- The direct Microsoft.Testing.Platform executable passed all 16 cases in
  `OPCommandTests.cs`, testing both command classes.
- Reflection compared the built library against the saved pre-change source:
  public constructors, methods, events, interfaces and type declarations match.
- The source check confirms there is no `WeakReference` usage in `OPCommand.cs`.
- Installed dependency archives under `C:\Users\tgreg\.nuget\packages` were
  checked against their nuget.org provenance metadata, NuGet content hashes,
  restored asset hashes and archive SHA512 hashes. No packages were downloaded.

The existing `IVSoftware.OnePage.Portable.Mappable.Nemesis.Tests` project failed
to compile with 63 errors in other fixtures, including old namespaces and
interface implementations. Its restored XBoundObject dependency is also older
than the library's. See `build.log`; the suite was not repaired or run. The
isolated checks project references the actual Mappable library and links only
the new regression tests. It does not replace production code or dependencies.

The isolated build reported one MSTest parallelization-policy warning. Other
library warnings remain visible in `build.log`. API checking recompiles the old
source, so its two old nullable event-removal warnings remain visible too.

From this directory, repeat the existing restored build and direct test run:

```powershell
$env:DOTNET_CLI_TELEMETRY_OPTOUT = '1'
$env:TESTINGPLATFORM_TELEMETRY_OPTOUT = '1'
dotnet build .\OPCommand.Checks.csproj -c Debug --no-restore /p:SignAssembly=false /p:TreatWarningsAsErrors=false /p:WarningsAsErrors= /p:GeneratePackageOnBuild=false
if ($LASTEXITCODE -ne 0) { throw 'Portable checks build failed.' }
& .\bin\Debug\net10.0\OPCommand.Checks.exe --no-progress --report-trx --results-directory .\TestResults
if ($LASTEXITCODE -ne 0) { throw 'Portable regression checks failed.' }
.\check-api.ps1
```

For a fresh restore, use the established canonical feeds and verify installed
package provenance. This machine's checks-only restore used its verified
installed packages with `--no-dependencies --source 'C:\Program Files\dotnet\library-packs'`
and `/p:NuGetAudit=false` to avoid network requests. No package declarations,
lock files or package stores were changed to resolve a conflict.

No MAUI implementation was accessed or changed. No app deployment, launch,
Android validation or iOS build/runtime verification was performed.
