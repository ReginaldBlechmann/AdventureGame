# Lesson 09 — GDD Traceability Matrix

| Requirement / Reference | Implementation / Artifact | Verification / Evidence | Status | Notes |
| --- | --- | --- | --- | --- |
| AGB-FR-012 | `Item.TryUse`, `UseCommand.Execute`, Player inventory selection | `ItemUseTests`, `GrueCommandTests` (expected) | IMPLEMENTED—UNVERIFIED | A well-formed USE delegates to the selected carried Item. |
| AGB-FR-013 | `Lamp.TryUse`, `Potion.TryUse`, `Weapon.TryUse`, `Player.TryRecoverWithPotion` | `ItemUseTests`, `GrueCommandTests` (expected) | IMPLEMENTED—UNVERIFIED | Healing consumes Potion only on success. |
| AGB-FR-020 | `Weapon.TryUse`, `Room.RemoveGoblin`, existing `FindGuard`, `Player.TryMove` | `ItemUseTests`, `GrueCommandTests` (expected) | IMPLEMENTED—UNVERIFIED | The previously guarded exit becomes passable. |
| AGB-FR-006–007 | Existing Grue check, Lamp exception, `Lamp.TryUse` | `GrueCommandTests`, `ItemUseTests`, `LampTests` (expected) | IMPLEMENTED—UNVERIFIED | Grue evaluation remains before normal use. |
| AGB-FR-009–011; AGB-RULE-001–002 | Room placements (`storage`, `workshop`) and Player TAKE/DROP/consumption | `ItemUseTests`, `GrueCommandTests` (expected) | IMPLEMENTED—UNVERIFIED | Consumed Potion leaves inventory; ordinary transfers remain. |
| AGB-RULE-003–005 | Player and Goblin state transitions; base fallback and overrides | `ItemUseTests`, `GrueCommandTests` (expected) | IMPLEMENTED—UNVERIFIED | Different Items respond differently to USE. |
| AGB-NFR-002–004 | USE feedback; automated and manual scenarios | Expected normal, rejected, and interrupted outcomes | PARTIAL | Demonstrations are specified; full course scenario includes Treasure and Victory. |
| AGB-NFR-005 | Cumulative source and build instructions | `dotnet build` and `dotnet test` prescribed; not executed here | PARTIAL | Final repository buildability remains a course-end deliverable. |
