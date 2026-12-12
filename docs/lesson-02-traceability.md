# Lesson 02 — GDD Traceability Matrix

| Requirement ID | Status | Evidence (Component, Artifact, Source File) | Notes |
| --- | --- | --- | --- |
| AGB-FR-008 | PARTIAL | `Room.Items`, `PlaceItem`, `ShowRoom` (`src/AdventureGame/Room.cs`, `Program.cs`), `ItemTests` | Several collectible items in one room. |
| AGB-FR-009 | PARTIAL | `Player.TryTake`, `TAKE` branch (`src/AdventureGame/Player.cs`, `Program.cs`), `TakeTests` | Current-room item selection and transfer. |
| AGB-FR-010 | PARTIAL | `Player.Inventory`, `ShowInventory` (`src/AdventureGame/Player.cs`, `Program.cs`), `TakeTests` | Multi-item possession and display. |
| AGB-FR-011 | PARTIAL | `Player.TryDrop`, `Room.PlaceItem`, `DROP` branch (`src/AdventureGame/Player.cs`, `Program.cs`), `TakeTests` | Transfer back to current room. |
| AGB-RULE-001 | PARTIAL | Initial placement and transfer operations (`Program.cs`, `Room.cs`, `Player.cs`) | Sample items occupy intended single locations. |
| AGB-RULE-002 | PARTIAL | `Player.TryTake`, `Player.TryDrop`, `TakeTests` | Successful transfers move original item references. |
| AGB-RULE-003 | PARTIAL | Persistent room and player collections, `TakeTests` | Item location changes persist across travel. |
| AGB-FR-002 | PARTIAL | Extended `ShowRoom` (`src/AdventureGame/Program.cs`) | Displays visible room description, exits, and items. |
| AGB-FR-001 | PARTIAL | Inherited `Room.Connect`, `RoomTests`, `RoomConnectionTests` | Three interconnected rooms remain available. |
| AGB-FR-003 | PARTIAL | Inherited `Player.TryMove`, `GO`, `PlayerTests` | Movement across available exits preserved. |
| AGB-FR-004 | PARTIAL | Inherited `Player.TryMove`, `GO`, `PlayerTests` | Invalid moves preserve location and state. |
| AGB-NFR-001 | PARTIAL | Console command loop (`src/AdventureGame/Program.cs`) | Text-based console interface. |
| AGB-NFR-002 | PARTIAL | `TryTake`, `TryDrop`, console messages | Clear explanatory feedback for valid and invalid actions. |
| AGB-NFR-003 | PARTIAL | `NormalizeInput`, argument checks, `InputTests` | Handles whitespace, casing, malformed arguments, and EOF. |
| AGB-NFR-005 | PARTIAL | `AdventureGame.slnx`, `.csproj` files (`net11.0`) | Solution builds and passes all automated tests. |
