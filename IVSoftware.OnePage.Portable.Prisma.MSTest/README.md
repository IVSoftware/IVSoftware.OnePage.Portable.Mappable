# Handwritten portable baseline

`TestClass_Portable.Test_GenXOP` is copied from
`D:\Codex\IVSoftware\OnePage\IVSoftware.OnePage.HelloWorld\IVSoftware.OnePage.Portable.MSTest\TestClass_Portable.cs`.
The complete method, its two `subtest` local functions, inline XML expectations,
assertion messages, and `S U B T E S T S` region are preserved. Unused platform
imports and the unrelated methods and supporting classes are omitted. The
original source files remain unchanged.

The comparison helper copies the original `NormalizeResult` implementation from
`IVSoftware.WinOS.MSTest.Extensions` into this test project, avoiding clipboard and
Windows Forms dependencies. The test body does not change its comparison rules.
The project targets .NET 10 and runs through the direct executable MSTest runner.

The following existing suites are intentionally outside this low-level package:

- `Test_StdUnary` and `Test_OnePageSearchEntry` exercise obsolete unary classes or
  WinForms controls.
- `OnePage.Canonical.MSTest` constructs content decks and managers.
- Genesis tests named `Test_OnePageMappableImpl` and `Test_LateralInterop` exercise
  the obsolete `OnePageStdMappableOR`/`OnePageStdImpl` interface generation.
- Interop sketchpad tests exercise a separate legacy property-exchange fixture,
  rather than the extracted `OnePageMappableImpl`.

These omissions do not establish verification of those higher-level or legacy
capabilities. New low-level coverage belongs to the separate Nemesis peer suite.
