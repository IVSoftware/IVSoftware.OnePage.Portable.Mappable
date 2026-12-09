# Standing ticket for agents

Every agent working in this repository must check the `AgentGuidance` in a
declaration's `[Agent(...)]` annotation before editing it. Check annotations on
any enclosing declarations the edit would affect.

- `ExplicitlyNotApproved` means invariantly preserve the annotated code and report
  any attempts to change it. If the ticket requires a change there, report the
  exact blocker and continue independent work in scope.
- `AskForApproval` means show the exact proposed edit and obtain the maintainer's
  explicit approval before applying it. Approval covers the described edit.
- `ApprovedForNonCriticalChanges` lets agents make routine decisions on the
  declaration within the active ticket and report consequential decisions in
  the handoff. Obtain the maintainer's explicit approval before acting on
  critical safety or security issues. Honor all other approval requirements.

Untagged declarations follow the existing ticket and repository rules. Where
multiple annotations apply, honor every applicable restriction. Preserve the
annotations as part of the maintainer's instructions.

The maintained Mappable NuGet project is read-only unless the maintainer explicitly
approves the specific write. `ApprovedForNonCriticalChanges` applies within that
boundary. Tool approval is separate from the maintainer's approval.
