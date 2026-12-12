# Lesson 04 — GDD Traceability Matrix

| Requirement ID | Status | Evidence (Component, Artifact, Source File) | Notes |
| --- | --- | --- | --- |
| AGB-FR-001–004 | PARTIAL | Inherited Room/Player operations; `GoCommand` and `LookCommand` (`src/AdventureGame/`) | Existing dungeon slice retained; blocked doors are later requirements. |
| AGB-FR-005–006 | PARTIAL | Inherited lighting and return direction; centralized Grue branch (`Program.cs`) | Lamp illumination and reactivation remain deferred. |
| AGB-FR-008–011; AGB-RULE-001–003 | IMPLEMENTED—UNVERIFIED | Player inventory and transfers delegated by `TakeCommand`/`DropCommand`, `CommandDispatchTests` | No new physical-item representation or transfer rule. |
| AGB-FR-024 | PARTIAL | Existing Grue termination in `Program.Main`, `GrueCommandTests` | Grue defeat only; other defeat conditions remain outside this slice. |
| AGB-FR-025 | IMPLEMENTED—UNVERIFIED | `QUIT` retained in `Program.Main`, `GrueCommandTests`, `InputTests` | Same voluntary end-of-session behavior. |
| AGB-NFR-001–003 | PARTIAL | Verb lookup (`FindCommand`), per-command `HasValidArguments`, preserved domain errors | Current six-command vocabulary only. |
| AGB-NFR-006 | IMPLEMENTED—UNVERIFIED | `ICommand.DescribeInterruptedAttempt` implementations, `GrueCommandTests` | Narration is command-sensitive; exact wording remains illustrative. |
| AGB-NFR-005 | IMPLEMENTED—UNVERIFIED | `AdventureGame.slnx`, `.csproj` files (`net11.0`) | Solution builds and passes all automated tests. |
