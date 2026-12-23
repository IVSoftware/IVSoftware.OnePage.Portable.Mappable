# Historical Mappable snippet verification

Retired for the beta.5 publication path on December 20, 2026. Interface beta.9
owns the curated snippet bundle and installer. This bench describes the older
Mappable-owned files and expects their former packaging declarations; preserve
it as historical evidence rather than using it as current release verification.

## Earlier verification procedure

Run `./verification/snippets/verify.ps1 -Compile` from the Portable Mappable
repository. The script uses the actual packaged opportable/opmaui files, with a
shared name and a ContentView native base, and generates its consumer under the
ignored verification/results folder.

It inventories exactly four snippet files across the two repositories:
`opportable` and `bvp` in Portable Mappable, `opmaui` and `opxbvp` in MAUI Mappable.
It verifies
that each package declares its snippets, ReadMe, AGENT.README and RELEASE-NOTES
assets, and that each asset exists. It expands the snippets with their declared
imports, then optionally restores only from already installed packages, verifies
provenance, compiles and runs the generated consumer.

The consumer references the actual Portable Mappable project and links the actual
MAUI Extensions.cs used by the scaffold. Interface comes through the published
package dependency. There is no Interface source-project or binary substitution.

The managed witness exercises portable-first and native-first construction,
shared XOP/XBA identity, an independent application BindingContext and headless
model admission. It creates no native handler or window and supplies no physical
input. These are separate checks from the 99 unit tests and from Android/iOS or
Windows native-handler runtime validation. The packaging declaration check does
not claim a signed nupkg was produced.

Without `-Compile`, only static asset checks and source expansion run; the JSON
summary marks compilation and runtime as NotRun. Every failing build stops the
script without launch or automatic retry. Debug builds disable strong-name
signing and warnings-as-errors on the command line, preserving project policy.

## Authored snippet sources

The authored input paths and the namespace adaptations for packaged copies are
recorded in [AUTHORED-SOURCES.md](AUTHORED-SOURCES.md). Source bodies and literal
defaults are retained. Static expansion supports the portable `contract` literal.

Use `-ResultsDirectory <path>` to keep static-check output in a chosen writable
folder. This refresh ran static asset checks and source expansion only; it did
not build shared outputs, invoke the optional compiler witness, generate a
package, change a version, or overwrite an existing release artifact.
