# Lesson 05 — GDD Traceability Matrix

| Requirement ID | Status | Evidence (Component, Artifact, Source File) | Notes |
| --- | --- | --- | --- |
| AGB-FR-002, AGB-FR-005 | IMPLEMENTED—UNVERIFIED | `HasLight`, `ShowRoom(Player)`, `GoCommand`/`LookCommand` display calls (`Program.cs`, `LampTests`) | Both inventory and current-room `Lamp`s contribute illumination. |
| AGB-FR-006 | IMPLEMENTED—UNVERIFIED | Inline reactivation exception and centralized Grue branch (`Program.cs`, `GrueCommandTests`) | Light is checked before exceptional action tests. |
| AGB-FR-007 | IMPLEMENTED—UNVERIFIED | `Lamp.Toggle`, `Player.FindItem`, `UseCommand` (`Lamp.cs`, `Player.cs`, `UseCommand.cs`, `LampTests`) | `Lamp` must be carried to toggle, not to emit light. |
| AGB-FR-008–011; AGB-RULE-001–003 | IMPLEMENTED—UNVERIFIED | Inherited transfer methods and one `Lamp` instance (`LampTests`) | Transfers preserve `Lamp` identity and switch state. |
| AGB-FR-012–013; AGB-RULE-004–005 | PARTIAL | `USE` grammar and `Lamp`-specific operation (`UseCommand.cs`, `GrueCommandTests`) | Potion and Weapon use effects remain outside this lesson. |
| AGB-NFR-002–003, AGB-NFR-006 | PARTIAL | `USE` feedback and `DescribeInterruptedAttempt` (`UseCommand.cs`, `GrueCommandTests`) | The game still implements a subset of final commands and outcomes. |
| AGB-NFR-005 | PARTIAL | `AdventureGame.slnx`, `.csproj` files (`net11.0`) | Final repository delivery is a course-end requirement. |
