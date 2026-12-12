# Lesson 08 — GDD Traceability Matrix

| Requirement / Reference | Implementation / Artifact | Verification / Evidence | Status | Notes |
| --- | --- | --- | --- | --- |
| AGB-FR-018 | `Room.Goblins`, `PlaceGoblin`, Workshop Goblin | Placement, unplaced direct-call, and visibility tests (expected) | PARTIAL | Current slice stores Goblins; broader creature variety remains. |
| AGB-FR-019 | `Goblin.GuardedDirection`, `FindGuard` | Registered, unplaced, remote, and unguarded cases (expected) | PARTIAL | Grue remains distinct; Goblin removal follows with Weapon. |
| AGB-FR-020 | `Player.ReceiveGoblinAttack`, `Goblin.TryBlockPassage` | First and repeated `GO EAST`, state assertions (expected) | PARTIAL | Wounding and defeat implemented; defeated-Goblin passage behavior is deferred. |
| AGB-FR-003–004 | Door-aware, Goblin-aware `Player.TryMove` | Blocked location and direction; post-retreat NORTH assertions (expected) | IMPLEMENTED—UNVERIFIED | Current lesson's movement slice only. |
| AGB-FR-024 | `Player.IsDefeated`, Program post-command termination | Fatal console test and inherited Grue tests (expected) | IMPLEMENTED—UNVERIFIED | Fatal Goblin path and existing Grue path end play. |
| AGB-FR-005–006; AGB-NFR-006 | Guarded room display; existing command-start Grue logic | Player-based dark-room display and Grue regression tests (expected) | IMPLEMENTED—UNVERIFIED | Creature details remain concealed without illumination. |
| AGB-RULE-003; AGB-NFR-002–003 | Player condition and clear encounter messages | Wounded retreat and malformed-command regressions (expected) | PARTIAL | Persistent Player condition is added; full-game rules remain in progress. |
| AGB-NFR-005 | Existing source project, test project, and run instructions | `dotnet build`, `dotnet test`, `dotnet run` (expected) | PARTIAL | Final repository delivery remains a later course requirement. |
