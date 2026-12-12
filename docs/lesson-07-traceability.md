# Lesson 07 — GDD Traceability Matrix

| Requirement / Reference | Implementation / Artifact | Verification / Evidence | Status | Notes |
| --- | --- | --- | --- | --- |
| AGB-FR-017 | Lever, `Room.PlaceLever`, `InteractCommand` | Direct state tests and console activation/repetition scenarios (expected) | IMPLEMENTED—UNVERIFIED | The Lever slice enables a previously unavailable passage; other interactive objects remain outside this lesson. |
| AGB-FR-001–004 | Workshop, validated reciprocal `Room.Connect`, inherited `TryMove` | Initial-null, reciprocal-identity, before/after GO, and post-interaction Door travel checks (expected) | IMPLEMENTED—UNVERIFIED | Connection creation is delegated to Room; existing movement and Door checks remain. |
| AGB-FR-002; AGB-FR-005 | Guarded `ShowRoom(Player)` with Lever status | Visible Storage and inherited dark Archive checks (expected) | IMPLEMENTED—UNVERIFIED | Every local Lever appears only through visible-room formatting. |
| AGB-FR-006; AGB-NFR-006 | Inherited central hazard and new interrupted INTERACT narration | Dark-Archive and malformed-command console tests (expected) | IMPLEMENTED—UNVERIFIED | INTERACT is unsafe in unlit darkness unless general established exceptions apply. |
| AGB-RULE-001; AGB-RULE-003 | Lever placement guard, derived `IsActivated`, persistent Room links | Local name lookup, remote command rejection, multiple placement, duplicate-name rejection, activation, and repeated-interaction checks (expected) | IMPLEMENTED—UNVERIFIED | Workshop is not recreated; connected Room identities persist. |
| AGB-RULE-004; AGB-NFR-002–003 | INTERACT syntax and unsupported-target feedback | Grammar and normal-failure checks (expected) | PARTIAL | Additional capabilities of the completed game remain unfinished. |
| AGB-NFR-005 | Existing source project, tests, and run instructions | `dotnet build`, `dotnet test`, `dotnet run` (expected) | PARTIAL | Final-repository delivery is a course-end requirement. |
