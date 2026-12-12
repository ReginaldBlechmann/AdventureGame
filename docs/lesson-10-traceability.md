# Lesson 10 — GDD Traceability Matrix

| Requirement / Reference | Implementation / Artifact | Verification / Evidence | Status | Notes |
| --- | --- | --- | --- | --- |
| AGB-FR-021 | `TreasureChest`, `Room.PlaceChest`, Inner Hall setup | Initial containment and locked-state tests (expected) | IMPLEMENTED—UNVERIFIED | Chest contains Treasure before release. |
| AGB-FR-022 | `TreasureChest.TryOpen`, `Room.PlaceItem`, inherited TAKE | Pre-opening rejection, single release, transfer tests (expected) | IMPLEMENTED—UNVERIFIED | Treasure is inaccessible to TAKE until release. |
| AGB-FR-023 | `Player.Carries(treasure)` in `Program.Main` | Winning console path and no-premature-win test (expected) | IMPLEMENTED—UNVERIFIED | Victory uses designated object identity. |
| AGB-FR-014, AGB-FR-015, AGB-FR-016 | `IOpenable`, Door, TreasureChest, OpenCommand | Missing/wrong Key, repeat OPEN, Door regression (expected) | IMPLEMENTED—UNVERIFIED | Door behavior is preserved; Chest Key is not consumed. |
| AGB-FR-009–011 | `Room.Items`, `Player.TryTake`, `Player.Inventory` | Treasure transfer and noncollectible Chest cases (expected) | IMPLEMENTED—UNVERIFIED | Uses inherited Item-transfer operations. |
| AGB-RULE-001–003 | Contained reference, Room collection, Player inventory | Identity/location assertions and repeated OPEN (expected) | IMPLEMENTED—UNVERIFIED | Same Treasure instance persists across locations. |
| AGB-RULE-004–005 | `IOpenable` shared capability with distinct implementations | Interface lookup and unsupported TAKE/OPEN cases (expected) | IMPLEMENTED—UNVERIFIED | Objects differ in applicable actions and effects. |
| AGB-FR-005–006 | Existing Grue check and guarded `ShowRoom(Player)` | Dark OPEN, malformed OPEN, hidden-Chest tests (expected) | IMPLEMENTED—UNVERIFIED | Inherited behavior receives targeted regression checks. |
| AGB-FR-020; AGB-FR-024 | Inherited Goblin and Program defeat path | Weapon traversal and fatal-Goblin paths (expected) | IMPLEMENTED—UNVERIFIED | No new movement or Goblin code required. |
| AGB-FR-025 | Existing QUIT branch | Separate quit scenario and post-Victory QUIT suppression (expected) | IMPLEMENTED—UNVERIFIED | QUIT remains normal game control. |
| AGB-NFR-002–003 | OPEN error and success feedback | Console and domain rejection cases (expected) | IMPLEMENTED—UNVERIFIED | Recognized but unavailable targets do not cause ordinary crashes. |
| AGB-NFR-004 | Full winning route and separate Grue/Goblin/QUIT paths | Repeatable manual scenarios provided, not yet executed | PARTIAL | Demonstration paths must be run and recorded. |
| AGB-NFR-005 | Existing solution plus build/run commands | `dotnet build`, `dotnet test`, `dotnet run` specified | PARTIAL | Final repository submission and build verification remain required. |
