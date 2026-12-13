# Canonical snippet verification

Run `./verification/snippets/verify.ps1 -Compile` from the Portable Mappable
repository. The script uses the actual packaged opportable/opmaui files, with a
shared name and a ContentView native base, and generates its consumer under the
ignored verification/results folder.

It verifies that those are the only two snippet files across the two repositories,
that each package declares its snippet, ReadMe, AGENT.README and RELEASE-NOTES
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
