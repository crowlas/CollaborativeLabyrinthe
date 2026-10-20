# CLAB File Specification

## File Structure

A configuration file contains:

- One ENTRY block
- Zero or more EVENT blocks
- One EXIT block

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
