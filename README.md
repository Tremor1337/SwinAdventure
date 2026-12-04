# SwinAdventure Final Iteration

A .NET 8 console adventure game that models players, locations, paths, items, bags, and command-driven exploration. This repository contains the final Week 7 iteration selected from the surrounding coursework snapshots, together with its NUnit test project.

## Features

- Player identity and descriptions
- Inventory and nested bag support
- Identifiable game objects and short descriptions
- Connected locations with directional paths
- `look` and movement command processing
- Castle-themed sample world with rooms, items, and routes
- NUnit tests for inventory, items, locations, paths, players, and commands

## Technology

- C#
- .NET 8
- SDK-style projects
- NUnit and NUnit3 test adapter

## Project structure

```text
Iteration/             Main console game
SwinAdventureTests/    Automated unit tests
Iteration.sln          Visual Studio solution
```

## Run

```bash
dotnet run --project Iteration/Iteration.csproj
```

Enter a player name and description, then use commands such as `look` and movement directions at the prompt.

## Test

```bash
dotnet test Iteration.sln
```

## Scope

This is an educational console-game implementation focused on object-oriented design, inventories, world navigation, and command processing. Persistence, graphics, networking, and authentication are outside the current scope.

## Author

Redwan Ibney Hasan

