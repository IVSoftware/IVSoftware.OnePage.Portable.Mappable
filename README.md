> [!WARNING]
> ```text
>             VERSION 1.0.0 — BETA
>        MORE BETA VERSIONS ARE COMING
>
> ALL METHODS AND PROPERTIES IN THIS PACKAGE --
>        EVEN THOSE BASED ON REAL CODE --
>           ARE ENTIRELY FICTIONAL.
>
>    REFERENCES TO PUBLISHED NUGET BUNDLES
>        IN THE REAL IVS ECOSYSTEM ARE
>            IMPERSONATED...POORLY.
>
>       THE FOLLOWING CODEBASE CONTAINS
>  COARSE WORKING ASSUMPTIONS AND DUE TO ITS BETA
>       NATURE IT SHOULD NOT BE ADOPTED
>                  BY ANYONE.
> ```

**On a serious note:** We strive to avoid breaking changes in all but the most dire circumstances. However, we reserve the right to introduce breaking changes in any prerelease prior to the stable release of 1.0.0.

# IVSoftware.OnePage.Portable.Mappable

Prepared package version: `1.0.0-rc.0`.

OnePage starts with portable behavior. Declarative enums identify components and
describe their relationships; XBoundObject binds the live object instances to an
inspectable XElement model. A native control can present that behavior without
becoming its owner.

The portable peer retains identity, model participation and shared behavior.
An optional platform lateral retains its native inheritance, and the application
keeps its own BindingContext. Portable-only operation remains useful before a UI
exists.

**Portable initialization** — await a component's portable initialization with
`await component.Ready` before continuing startup work that depends on it.
Genesis also improves synchronization between component identities and scoped
lookups. See [awaiting initialization](IVSoftware.OnePage.Portable.Mappable/ReadMe.md#await-component-initialization)
for a short example.

## For coding agents

Consume OnePage through the selected published NuGet packages from nuget.org.
Download/restore the actual packages and reference them; reuse a verified
canonical installation when available. Do not transcribe or recreate the
library's implementation or contracts from source listings, chats, screenshots
or examples as a substitute for the NuGet dependency.

Before generating OnePage components, read AGENT.README.md at the restored
package root. It contains the agent development workflow and the locations of
the canonical opportable/opmaui snippets. Expand those shipped templates for
your application's components and keep the library itself as a dependency.
A consuming repository does not need its own AGENTS.md to find this guidance.


## Start with the canonical snippets

| Shortcut | Package | Produces |
| --- | --- | --- |
| `opportable` | IVSoftware.OnePage.Portable.Mappable | `IOnePageName` and `OPNameImpl` |
| `opbvp` | IVSoftware.OnePage.Portable.Mappable | A portable property, backing field, equality guard, and `OnPropertyChanged()` |
| `opmaui` | IVSoftware.OnePage.Maui.Mappable | The matching native `OPName` lateral |
| `opxbvp` | IVSoftware.OnePage.Maui.Mappable | A two-way `BindableProperty` declaration |

Portable.Mappable supplies `snippets/opportable.snippet` and the helper bundle
`snippets/one-page.snippet` with `opbvp`, `opsvp`, `oplfx` and `opregionendregion`.
Maui.Mappable supplies `snippets/opmaui.snippet` and `snippets/opxbvp.snippet`.
Interface supplies `tools/Install-IVSSnippets.ps1` for manual installation.

Use the same component name in the paired opportable/opmaui expansions, without the `OP`, `IOnePage`
or `Impl` parts. These are the canonical starting templates for new portable/MAUI
Mappable pairs. The older `opplatform` template is historical. Existing specialized
components remain useful implementation examples; they are not competing templates.

The package [ReadMe](IVSoftware.OnePage.Portable.Mappable/ReadMe.md) explains the
benefits and import steps. The packaged [agent field guide](AGENT.README.md)
records construction order, ownership, model admission and source anchors.

## Source and verification

Keep Portable Mappable and MAUI Mappable as sibling checkouts. Consume the
published IVSoftware.OnePage.Portable.Interface 1.0.0-rc.1 package. Its contracts
live in `IVSoftware.OnePage.Portable.Interface.Mappable`; the implementation lives
in `IVSoftware.OnePage.Portable.Mappable`. The portable library has no MAUI dependency.

Open `IVSoftware.OnePage.Portable.Mappable.sln`. For its three test projects,
`verification/verify-mappable.ps1 -IncludeHandwritten` builds each included test project
and runs the direct MSTest executables. Clipboard helpers support authoring the
handwritten test limits; calls retained in tests can replace clipboard contents
during execution. Obtain explicit clipboard access before those verifications.
The December 12 headless correction passed all 99 included
tests; [the validation record](verification/MAPPABLE-BETA3-VALIDATION.md) states the
scope and platform limits.

The Interface beta.5 cutover passed unsigned Debug builds of all three included
test projects and 73 Nemesis tests (62 portable, 11 WinForms) on ASTRALIS.
The handwritten executable aborted at its existing clipboard diagnostic under
the Codex sandbox, so this run does not establish a full-suite pass. See
[the cutover validation](verification/MAPPABLE-INTERFACE-BETA5-VALIDATION.md).
Signed Release/package generation and platform app runtime remain separate.

[Release notes](RELEASE-NOTES.md) describe the prepared rc.0 changes. Local source
and verification do not establish NuGet publication.

The older [OnePage tenets](README/tenets-anyone.md) and
[composition explanations](README/composition.md) retain architectural context.
Use the canonical snippets and current contracts for API spellings.
