# InterfaceOnly verification

Retired December 14, 2026. The marker, analyzer, test projects, verification
script and consumer source have been removed. The instructions below describe
the historical checkpoint only; retained results are not current validation.

The analyzer and tests are source projects in the Mappable repository. The tests
use Roslyn's semantic model and the real compiled Interface/Mappable metadata.
They run with the direct executable MSTest runner, without dotnet test or sockets.

Run `./verify.ps1 -Phase Source -Iteration 1` for a Debug build and analyzer checks.
Run `./verify.ps1 -Phase Package -Iteration 1 -PackageVersion 1.0.0-alpha.interfaceonly.20261212.1`
at a deliberate package checkpoint. Choose a fresh unique alpha version for every
new checkpoint; the script refuses to overwrite an existing feed package.

The package phase writes only uniquely versioned Interface and Mappable alphas to
the established `D:\IVSoftware.Local.Nuget` feed. The fixture has one PackageReference,
to Mappable, and no explicit analyzer reference. Source mapping keeps public
dependencies on nuget.org. No package publication is performed.

Positive consumer compilation must succeed. Five deliberately invalid consumers
must fail specifically with OPMAP001; other build errors or analyzer load failures
are failures, not successful negative tests. The phase ends with a positive build.

All invoked builds disable strong-name signing and warnings-as-errors on the
command line, preserving the projects' own signing and warning policies.
