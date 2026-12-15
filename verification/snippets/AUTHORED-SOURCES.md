# Authored snippet inputs

Updated December 14, 2026 from paths explicitly supplied by the maintainer.

| Packaged shortcut | Owning package | Authored file |
| --- | --- | --- |
| opportable | IVSoftware.OnePage.Portable.Mappable | one-page.snippet |
| opmaui | IVSoftware.OnePage.Maui.Mappable | one-page.snippet |
| opxbvp | IVSoftware.OnePage.Maui.Mappable | one-page.snippet |
| bvp | IVSoftware.OnePage.Portable.Mappable | ivsoftware-21.snippet |

Authored directory on ASTRALIS:
`D:\Github\IVSoftware\Portable\IVSoftware.Portable.CodeSnippets\IVSoftware.Portable.CodeSnippets`.

The package copies retain the authored Code bodies, headers, literal declarations,
and default values. Packaged imports preserve the Interface namespace migration:
`Portable.Mappable.Attributes` becomes `Portable.Interface.Mappable.Attributes`.
Existing Interface contract/PCI imports remain, and portable scaffolds explicitly
import `IVSoftware.Portable.Common.Attributes` for Agent metadata. No authored
input file is modified by the package refresh.

The refresh includes only the four owned shortcuts above, not unrelated entries
in either authored bundle. Existing package versions and artifacts are unchanged.
The portable XBA override requires an owning Mappable release that exposes the
virtual member; static expansion alone is not evidence of consumer compilation.

Input SHA256 at refresh:

- `one-page.snippet`: `0cf94aef139c863e0dde0b71b96328b0cf62180ff5a769bb4347e3d761d9d7f2`
- `ivsoftware-21.snippet`: `3e0e4c130c27774d6dfa6b837b41fd6808fd7039f0e133c3b16da49b9a77599d`
