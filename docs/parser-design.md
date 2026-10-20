# Parser Design

## Objective

Convert a `.clab` file into an in-memory representation that can be executed by the game engine.

Example:

ENTRY

You enter the labyrinth.

EVENT 1

You find a rusty key.

has_key = true

EXIT

IF has_key

    The key turns inside the lock.
    You escape from the labyrinth.

ELSE

    The iron door is locked.

    FORBID_MOVE

↓

FloorConfiguration
