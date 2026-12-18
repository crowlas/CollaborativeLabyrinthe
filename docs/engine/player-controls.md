# Player Controls

## Start a floor

Run the application from the repository root:

```powershell
dotnet run --project .\CollaborativeLabyrinthsProject\CollaborativeLabyrinthsProject.csproj
```

When no filename is supplied, the application displays the adventures found in
`CollaborativeLabyrinthsProject/Content/` and asks for a selection.

To start one directly:

```powershell
dotnet run --project .\CollaborativeLabyrinthsProject\CollaborativeLabyrinthsProject.csproj -- test
```

The argument may include or omit `.clab`.

## Exploration

The player starts at `ENTRY`. After each move, the engine displays the available
passages and waits for the next command.

| Command | Action |
|---|---|
| `n` | Move north |
| `s` | Move south |
| `e` | Move east |
| `w` | Move west |
| `map` | Show the full map in a Debug build |
| `flags` | Show the current flags |

Only these commands are implemented. `north`, `south`, `east`, `west`, `help`,
and `quit` are not player commands.

## Movement

The renderer lists the available cardinal directions. Moving into a wall or
issuing an unknown command does not move the player.

Events run when the player enters their tile and can display text, change
flags, request input, teleport the player, or prevent movement.

## Blocked movement

If an event executes `FORBID_MOVE`, the attempted movement is cancelled and the
player returns to the previous position.

## Utility commands

### Map

`map` is available in Debug builds only:

```text
map
```

Press Enter to return to exploration.

### Flags

`flags` displays the current flag registry:

```text
flags
```

Press Enter to return to exploration.

In CLAB, flags are the variables used by the adventure: boolean, numeric, and
text values assigned or requested while it runs all share this registry.
For example, `has_key = true`, `score = 10`, and
`ASK_PLAYER_INPUT player_name` are all visible through the `flags` command
once they have been set.

This visibility is temporary debugging-oriented behavior. The intended future
UI will replace the generic flag list with custom mechanics and labels chosen
by the adventure creator, so players should not rely on raw variable names as
a permanent interface.
