Latest Windows solution, published-package and snippet evidence is in [WINDOWS-BETA3-READINESS.md](WINDOWS-BETA3-READINESS.md). The earlier headless-fix checkpoint is preserved below.

# Mappable beta.3 validation — December 12, 2026

Gabriel coordinated validation using the Nemesis skill. **Test-scope BOK; UTAC @ 99.**
The documented headless-construction defect is fixed. All four included solution
suites passed in one direct-runner invocation on ASTRALIS.

## Current executed evidence

| Included solution suite | Passed | Failed | Skipped |
| --- | ---: | ---: | ---: |
| Handwritten MSTest | 1 | 0 | 0 |
| Portable Nemesis | 49 | 0 | 0 |
| WinForms Nemesis | 11 | 0 | 0 |
| Analyzer tests | 38 | 0 | 0 |
| Combined | 99 | 0 | 0 |

Evidence: `verification/results/mappable/20261212-160059/`, including
`summary.json`, `build.log`, `package-verification.log`, and each suite's TRX.
The command was `./verification/verify-mappable.ps1 -IncludeHandwritten`.
All four projects and their existing source dependencies built together through
[Mappable.Tests.slnf](Mappable.Tests.slnf): 15 warnings, zero errors.
The filter and script account for every test project in the developer solution.
This does not claim a build of all platform libraries/demos, Android/iOS runtime
verification, or signed Release/package verification.

The direct executable Microsoft.Testing.Platform runner was used throughout.
This run verified 37 installed nuget.org packages under
`C:\Users\tgreg\.nuget\packages`: repository signatures, content hashes and
extracted-file hashes. Offline certificate checking cannot establish current
revocation status. No package download, alternative feed, lock-file change,
package-store substitution or dependency-version change was made.

## Surgical production correction

`OPMappableImpl(IOnePagePlatformContext? platformContext)` previously assigned
`PlatformContext = null` when discovery returned no peer. The setter threw
`InvalidOperationException: PlatformContext cannot be affirmatively set to null.`
That contradicted both the constructor comment and the packaged documentation's
portable-only behavior.

The maintainer explicitly authorized the surgical exception to the source freeze:
the constructor now assigns `PlatformContext` only when the supplied or discovered
peer is non-null. The setter's explicit null rejection remains unchanged.
A comparison against Git HEAD confirms this guard is the only change in the
production file. Its AgentGuidance annotation remains intact.

The existing isolated construction regression now passes for all three scenarios:
portable-only, discovered platform, and preview-supplied platform.
Three new Nemesis cases also pass:

- Explicit null assignment rejects without mutating a headless instance.
- Explicit null assignment rejects without mutating an attached instance.
- A headless instance preserves its original XOP/XBA and pending notification;
  later valid attachment replays that notification once, with no replay on
  reaffirming the same peer.

The fix uses shared .NET code and adds no platform API or dependency. iOS
compatibility is assessed from that scope; no iOS build/runtime check was performed.

## Preserved boundaries and earlier test repairs

The handwritten test received only its previously approved compatibility and
notification-wiring repairs. It has remained read-only since the freeze. Its
SHA256 before and after this increment is
`8C58E9B4A28F0AF1ED440858CD8FC1982454D690410ADA75C5E0CD86200CC5B9`.
Its test body, assertions and snapshots match Git HEAD after newline normalization.

Historical tests and expectations are preserved from baseline
`833cf29df601e42ea43a58af43458cc9b613d6aa` under
[archive/resolver-pre-beta3](archive/resolver-pre-beta3): the 16 obsolete resolver
tests and their fixtures, plus the prior lifecycle and complete merge files.
Current peer verification covers instance interface depth, authoritative generic
member declarations, concrete closed candidates, ambiguity, preview overrides,
request independence, retained ownership, immutable peer rejection, admission,
lookup ownership, merge behavior and native authority.

Admission fixtures use the public identity owner and an attached peer, allowing
admission checks to run independently of headless construction. Their XML witness
includes the current constructor-owned `xop` and retained platform binding, with
reference assertions proving the original bound attribute survives admission.
The receiving-lookup fixture observes the retained `OPDualKeyLookupImpl`, rather
than a plain `DualKeyLookup` that Framework replaces when bound.

The WinForms test adapters enter native authority for native edits, preserve
origin-marked notifications and detach their test projection subscriptions on
disposal. All 11 cases pass. The old resolver, tag-upgrade helper and instance
CreateComponent dispatcher were not restored as production or test shims.

The verification script restores from installed packages, builds the solution
filter, executes direct runners, records TRX/JSON, and returns nonzero on failures.
Its historical WinForms entry point delegates to the current script. Omitting
`-IncludeHandwritten` marks that suite `NotRun`, never passing; the full invocation
above includes it. Its existing handwritten diagnostics replace clipboard contents.

The earlier 95/96 failing checkpoint is retained in
`verification/results/mappable/20261212-154520/` and
`verification/results/beta3-20261212/`.

## Release and Git handoff

The maintained project declares `1.0.0-beta.3` for release preparation.
Signed packaging, package-consumer verification and publication remain pending.
No published nupkg was tested or changed. No files were staged, committed or
pushed, and no remote repository was accessed. No app was deployed or launched;
this increment changed the portable library and its verification only.

Proposed commit message:

```text
fix(mappable): preserve documented headless construction
```
