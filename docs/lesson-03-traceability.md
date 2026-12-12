# Lesson 03 — GDD Traceability Matrix

| Requirement ID | Status | Evidence (Component, Artifact, Source File) | Notes |
| --- | --- | --- | --- |
| AGB-FR-005 | PARTIAL | `Room.IsLit` and guarded `ShowRoom` (`src/AdventureGame/Room.cs`, `Program.cs`), `DarknessStateTests` | Visibility without a Lamp is implemented; active illumination is deferred. |
| AGB-FR-006 | PARTIAL | `Player.ReturnDirection`, Grue phase before domain effects (`src/AdventureGame/Player.cs`, `Program.cs`), `GrueCommandTests` | No-Lamp hazard slice implemented; Lamp exceptions and light-loss cases remain. |
| AGB-FR-003–004 | PARTIAL | Existing `Player.TryMove` with return tracking (`src/AdventureGame/Player.cs`), `DarknessStateTests` | Current room graph works; doors and blocked passages are later requirements. |
| AGB-FR-024 | PARTIAL | Grue defeat exits the command loop (`src/AdventureGame/Program.cs`), `GrueCommandTests` | Grue defeat is implemented; other causes of defeat are not introduced here. |
| AGB-FR-002 | PARTIAL | Lit-room `ShowRoom`, guarded dark displays (`src/AdventureGame/Program.cs`) | Full visibility behavior will include active light sources. |
| AGB-NFR-006 | IMPLEMENTED—UNVERIFIED | `DescribeGrueEncounter` with command-sensitive text (`src/AdventureGame/Program.cs`), `GrueCommandTests` | Exact wording is illustrative. |
| AGB-NFR-005 | PARTIAL | `AdventureGame.slnx`, `.csproj` files (`net11.0`) | Solution builds and passes all automated tests. |
