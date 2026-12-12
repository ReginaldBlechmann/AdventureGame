# Lesson 06 — GDD Traceability Matrix

| Requirement ID | Status | Evidence (Component, Artifact, Source File) | Notes |
| --- | --- | --- | --- |
| AGB-FR-001–004 | IMPLEMENTED—UNVERIFIED | Storage connection, Door association, `Player.TryMove` (`Program.cs`, `Room.cs`, `Player.cs`, `DoorTests`, `GrueCommandTests`) | The Room graph remains reciprocal; movement is blocked while Door is closed. |
| AGB-FR-014 | PARTIAL | `Door.IsLocked`, `Door.IsOpen`, guarded `TryOpen` (`Door.cs`, `DoorTests`) | Locked Door implemented; the required treasure chest is not yet present. |
| AGB-FR-015 | PARTIAL | Compatible Item reference, `Door.TryOpen`, `OpenCommand` (`Door.cs`, `OpenCommand.cs`, `DoorTests`, `GrueCommandTests`) | Door slice supports inventory checking and unlocking; the final chest is not yet implemented. |
| AGB-FR-016 | PARTIAL | Unlocked and repeated Door opening (`Door.cs`, `DoorTests`, `GrueCommandTests`) | Door slice implemented; other openable objects are not yet built. |
| AGB-FR-005–007 | IMPLEMENTED—UNVERIFIED | Existing `HasLight`, Lamp, command-start hazard (`Program.cs`, `Lamp.cs`, `LampTests`, `GrueCommandTests`) | Inherited illumination and Grue behavior are preserved. |
| AGB-RULE-001–003 | IMPLEMENTED—UNVERIFIED | Existing item transfers, shared Door instance, guarded state (`Room.cs`, `Player.cs`, `Door.cs`, `DoorTests`) | Key remains carried, and Door state persists without duplicated objects. |
| AGB-RULE-004 | PARTIAL | `OpenCommand` ordinary target lookup and Door failures (`OpenCommand.cs`, `Door.cs`, `GrueCommandTests`) | OPEN handles unsupported targets; additional final-game capabilities remain. |
| AGB-NFR-002–003, AGB-NFR-006 | PARTIAL | OPEN feedback, grammar and interrupted-attempt narration (`OpenCommand.cs`, `Program.cs`, `DoorTests`, `GrueCommandTests`) | Other final-game commands remain deferred. |
| AGB-NFR-005 | PARTIAL | `AdventureGame.slnx`, `.csproj` files (`net11.0`) | Final repository delivery is a course-end requirement. |
