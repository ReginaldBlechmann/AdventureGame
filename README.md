# Adventure Game

Adventure Game is a console-based C#/.NET application built with object-oriented domain modeling, command dispatch, and an xUnit test suite targeting `net11.0`.

## Repository layout

- `AdventureGame.slnx`: solution file
- `src/AdventureGame/`: console entry point (`Program.cs`), rooms, items, doors, levers, hazards, interactive capabilities (`IOpenable`, `IInteractable`), `TreasureChest`, player, and commands
- `tests/AdventureGame.Tests/`: xUnit test suite covering command dispatch, Grue/Goblin/item/lever/interaction rules, and `TreasureChest` and victory behavior
- `docs/`: lesson specifications and traceability documentation (`lesson-01-traceability.md` through `lesson-10-traceability.md`)

## Prerequisites and Development configuration

Verify your local tooling before building or running tests:

- .NET SDK (`net11.0`) — check with `dotnet --info` and `dotnet --version`
- Git — check with `git --version` and `git status`

From the repository root, inspect your baseline or create the Lesson 10 branch:

```cmd
git show -s HEAD
git switch -c lesson-10
```

## Database and application

This project uses in-memory rooms, items, containers, and player state rather than an external database. From the repository root:

```cmd
dotnet build
dotnet run --project src/AdventureGame
```

Enter `QUIT` to exit cleanly, or press `Ctrl+C` to stop the console session.

## Automated tests

The test suite exercises gameplay rules, command behavior, console I/O scenarios, and `TreasureChest` / `IInteractable` / Victory logic. From the repository root:

```cmd
dotnet test
dotnet test tests\AdventureGame.Tests\AdventureGame.Tests.csproj --logger "console;verbosity=minimal"
```

## Security, error handling, and operational docs

- Well-formed unsafe actions in darkness are interrupted by the command-start Grue check before normal command execution.
- Malformed or unrecognized commands are safely rejected with clear feedback without corrupting room, item, container, or player state.
- `TreasureChest` encapsulates `IsLocked`, `IsOpen`, and `_containedTreasure`, requires the exact compatible key reference (`_requiredKey`), and releases the single `Treasure` reference into `Room.Items` at most once.
- Victory is derived from `player.Carries(treasure)` inside the `Program` command loop after normal command execution and `player.IsDefeated` checks, ending the session immediately without a separate mutable win flag.
- See `docs/lesson-10-traceability.md` and the Lesson 10 specification for GDD requirements, manual verification scenarios, and traceability evidence.

## Release and deployment (Lesson 10)

- **Release Baseline:** Lesson 10 (`Treasure Chests and Victory` v1.9.0) on branch `lesson-10` after verifying build, automated tests, and manual gameplay scenarios.
- **Terminal & Objective Rules:** Opening the `Treasure Chest` releases `Treasure` into `Inner Hall`; `TAKE TREASURE` transfers that exact `Item` reference to the `Player` and ends the game in Victory, while `QUIT` and Grue/Goblin defeat paths remain distinct.
- **Local Release Build & Publish:**
  ```cmd
  dotnet build -c Release
  dotnet publish src\AdventureGame\AdventureGame.csproj -c Release -o .artifacts\AdventureGame-Release
  ```
- See `docs/lesson-10-traceability.md` for verified commit details, test evidence, and GDD requirement mappings.
