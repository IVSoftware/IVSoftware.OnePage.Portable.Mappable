# IVSoftware.OnePage.Portable.Mappable 1.0.0-rc.0

This release candidate targets .NET Standard 2.0 and depends on
IVSoftware.OnePage.Portable.Interface 1.0.0-rc.1.

- Expand `opportable` to create a component contract and portable implementation.
  The companion shortcuts are `opbvp`, `opsvp`, `oplfx` and `opregionendregion`.
  Interface supplies the installer. Maui.Mappable owns the native templates.
- Await `Ready` for portable initialization. Portable-first construction starts
  self-binding before platform discovery. A supplied platform peer is retained.
- Genesis distributes the winning OPID across bound participants. A detached
  node can resolve identity before admission to the framework. Scoped lookups
  retire superseded automatic keys and honor `DualKeyLookupIgnore`.
- Use `OnePageTestableEpoch` to reset automatic ID allocation within a test.
  Outside that epoch the shared sequence continues as usual.

The packaged agent guide and typed skills explain the contract behind each step.
Platform rendering and native lifecycle readiness remain platform concerns.
