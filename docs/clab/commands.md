# Command Reference

This page lists the commands implemented by the application and the CLAB
language.

## Launch commands

Run from the repository root:

```powershell
dotnet run --project .\CollaborativeLabyrinthsProject\CollaborativeLabyrinthsProject.csproj
```

Start a named adventure:

```powershell
dotnet run --project .\CollaborativeLabyrinthsProject\CollaborativeLabyrinthsProject.csproj -- test
```

The adventure argument may include or omit `.clab`. It is resolved relative to
the application's `Content/` directory.

## Player commands

| Command | Behavior |
|---|---|
| `n` | Move north |
| `s` | Move south |
| `e` | Move east |
| `w` | Move west |
| `map` | Show the full generated map in a Debug build |
| `flags` | Show all current flags and values |

The long forms `north`, `south`, `east`, `west`, `help`, and `quit` are not
implemented.

## Floor blocks

| Command | Purpose |
|---|---|
| `ENTRY` | Instructions executed when the player starts the floor |
| `EVENT n` | Instructions executed when the player enters event `n` |
| `EXIT` | Instructions executed when the player reaches the exit |
| `ON_MOVE` | Event or block instructions executed after movement |
| `ON_TURN_START` | Event or block instructions executed at turn start |

Event numbers determine the minimum floor size. Undefined event numbers are
empty events.

## Conditions

| Command | Purpose |
|---|---|
| `IF condition` | Execute the following block when the condition is true |
| `ELSE` | Execute the alternative block |
| `END_IF` | End an `IF` block |
| `NOT` | Negate a condition |
| `EMPTY` | Test whether a text value is empty |

Boolean conditions support `AND`, `OR`, and parentheses.

Numeric conditions support `==`, `>=`, `<=`, `>`, and `<`.

## Values

| Syntax | Purpose |
|---|---|
| `name = true` | Set a boolean flag to true |
| `name = false` | Set a boolean flag to false |
| `name = value` | Assign a numeric or text value |
| `name += number` | Increase a numeric value |
| `name -= number` | Decrease a numeric value |
| `ASK_PLAYER_INPUT name` | Ask the player for input and store it |

## Control flow

| Command | Purpose |
|---|---|
| `LABEL name` | Define a jump label |
| `GOTO name` | Jump to a label |
| `WHILE condition` | Repeat a block while the condition is true |
| `END_WHILE` | End a `WHILE` block |
| `FOR variable = start TO end` | Repeat a block for a numeric range |
| `END_FOR` | End a `FOR` block |
| `IMPORT path/to/file.clab` | Import a flat CLAB instruction library |
| `CALL filename` | Expand the instructions imported from `filename.clab` |

## Game instructions

| Command | Purpose |
|---|---|
| `FORBID_MOVE` | Cancel the movement that triggered the event |
| `END_EXPLORATION` | End the current exploration |
| `TELEPORT ENTRY` | Move the player to the entry position |
| `TELEPORT EXIT` | Move the player to the exit position |
| `TELEPORT EVENT n` | Move the player to event `n` |

Plain text lines that are not recognized as instructions are displayed to the
player.

## Default text personalization

A `TEXT` block replaces engine-generated interface and event text. Keys that
are not defined keep their engine defaults.

```text
TEXT
ENTRY = Welcome to the crypt
EXIT = The crypt is behind you
PASSAGES = Tunnels
PRESS_ENTER_TO_RETURN = Press a key
CANNOT_MOVE = The path is blocked
NORTH = You advance into the darkness
SOUTH = You descend deeper
EAST = You turn east
WEST = You turn west
NORTH_LABEL = North tunnel
SOUTH_LABEL = South tunnel
EAST_LABEL = East tunnel
WEST_LABEL = West tunnel
FIRST_VISIT = You discover room {eventNumber}
REVISIT = Room {eventNumber} is familiar
```

Values may be quoted or unquoted. The parser currently supports the
`{eventNumber}` placeholder in `FIRST_VISIT` and `REVISIT`.

## Imports and calls

An imported file is a flat instruction library. It does not contain `ENTRY`,
`EVENT`, or `EXIT` blocks.

```text
IMPORT Test/Import/LIB_2.clab

CALL LIB_2
```

`IMPORT` loads the file relative to `Content/`. `CALL` uses the imported
filename without its directory or `.clab` extension.

Variables and labels from an imported library are namespaced with the library
name. For example, `LIB_2::counter` refers to `counter` inside `LIB_2.clab`.

Currently, `CALL` expands the imported instructions at the call position.
Recursive calls and `CALL`/`RETURN` return values are not implemented.

Import and call support will be redesigned in a future version to support
method imports with named reusable methods.
