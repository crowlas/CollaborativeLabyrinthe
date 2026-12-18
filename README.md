# Collaborative Labyrinths

Collaborative Labyrinths is a .NET console game engine for generating and
exploring procedural text-based labyrinths. Creators describe entry, exit,
and event behavior in `.clab` files.

## Run

From the repository root:

```powershell
dotnet run --project .\CollaborativeLabyrinthsProject\CollaborativeLabyrinthsProject.csproj
```

The application lists the `.clab` files found in `Content/`. To start a floor
directly, pass its filename or filename without the extension:

```powershell
dotnet run --project .\CollaborativeLabyrinthsProject\CollaborativeLabyrinthsProject.csproj -- test
```

## Create a floor

A `.clab` floor contains `ENTRY`, numbered `EVENT` blocks, and `EXIT` blocks.
The engine generates the labyrinth and executes matching event instructions.

See the [CLAB command reference](docs/commands.md) for the complete language
and the [developer guide](docs/clab-developer-guide.md) for authoring guidance.

## Explore

- `n`, `s`, `e`, `w`: move
- `map`: display the generated map in a Debug build
- `flags`: display the current flag values

All `.clab` adventures shipped with the project are under
`CollaborativeLabyrinthsProject/Content/`.

## Test

```powershell
dotnet test .\CollaborativeLabyrinthsProject.sln
```

## Documentation

- [Architecture](docs/architecture.md)
- [CLAB command reference](docs/commands.md)
- [CLAB language specification](docs/clab-specification.md)
- [Player controls](docs/player-controls.md)
- [Technical decisions](docs/technical-decisions.md)

## License

Collaborative Labyrinths is open-source software licensed under the
[MIT License](LICENSE).
