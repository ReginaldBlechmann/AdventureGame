# Lesson 01 — GDD Traceability Matrix

| Requirement ID | Status | Evidence (Component, Artifact, Source File) | Notes |
| --- | --- | --- | --- |
| AGB-FR-001 | PARTIAL | `Room` constructor & `Connect`, `RoomTests`, `RoomConnectionTests` (`src/AdventureGame/Room.cs`) | Three-room baseline (*Entrance*, *Gallery*, *Archive*) |
| AGB-FR-002 | PARTIAL | `Program.ShowRoom`, `LOOK` and `GO` flow (`src/AdventureGame/Program.cs`) | Visible room description and exits displayed |
| AGB-FR-003 | PARTIAL | `Player.TryMove`, `GO` command (`src/AdventureGame/Player.cs`, `src/AdventureGame/Program.cs`) | Movement across existing exits |
| AGB-FR-004 | PARTIAL | `Player.TryMove`, `Program` command validation (`src/AdventureGame/Player.cs`, `src/AdventureGame/Program.cs`) | Missing exits, invalid directions, and malformed commands preserve room |
| AGB-RULE-003 | PARTIAL | `Player.CurrentRoom`, `RoomTests`, `PlayerTests` | World state and room identities persist across turns |
| AGB-NFR-001 | PARTIAL | Console command loop (`src/AdventureGame/Program.cs`) | Text-based console interface |
| AGB-NFR-002 | PARTIAL | `Program` & `Player` feedback messages | Clear feedback for valid and invalid inputs |
| AGB-NFR-003 | PARTIAL | `Program.NormalizeInput`, argument checks, `InputTests` | Handles whitespace, casing, unknown verbs, and EOF cleanly |
| AGB-NFR-005 | PARTIAL | `AdventureGame.slnx`, `.csproj` files, `.gitignore` | Solution builds and runs in .NET |
