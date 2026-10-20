# CLAB File Specification

## File Structure

A configuration file contains:

- One `ENTRY` block
- Zero or more `EVENT` blocks
- One `EXIT` block

Example:

```text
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
```

---

## Blocks

Three block types exist.

### ENTRY

Executed when the player starts the floor.

```text
ENTRY

You enter the labyrinth.
```

### EVENT N

Executed whenever the player enters event `N`.

```text
EVENT 5

You discover an altar.
```

Events are executed every time they are entered.

### EXIT

Executed when the player attempts to leave the floor.

```text
EXIT

You escape.
```

---

## Event Numbering

Event numbers define the logical progression of a floor.

Example:

```text
ENTRY

EVENT 1

EVENT 5

EXIT
```

The highest event number determines the minimum size of the floor.

The previous example produces a floor containing at least:

```text
ENTRY -> 1 -> 2 -> 3 -> 4 -> 5 -> EXIT
```

Undefined events are considered empty events.

This allows creators to increase the minimum floor size without defining every intermediate event.

---

## Text

Any line that is not recognized as an instruction is considered visible text.

Example:

```text
You discover an altar.
```

The text is displayed to the player.

---

## Flags

Flags are named boolean values.

### Assign True

```text
has_key = true
```

### Assign False

```text
has_key = false
```

### Examples

```text
door_open = true
```

```text
boss_defeated = false
```

---

## Conditions

Conditions allow content to react to the current state of flags.

### IF

```text
IF has_key

    The door opens.
```

### ELSE

```text
IF has_key

    The door opens.

ELSE

    The door remains closed.
```

---

## Boolean Operators

### NOT

```text
IF NOT has_key
```

### AND

```text
IF has_key AND knows_password
```

### OR

```text
IF has_key OR lockpicked_door
```

### Parentheses

```text
IF (has_key AND knows_password) OR master_access
```

---

## Multiple Conditions

An event may contain multiple independent conditions.

```text
EVENT 3

IF has_torch

    The corridor is illuminated.

IF found_note

    Strange symbols match the note.

IF has_torch AND found_note

    A hidden message appears.
```

---

## Movement Control

### FORBID_MOVE

```text
FORBID_MOVE
```

Cancels the attempted movement.

The player remains on the previous tile.

Example:

```text
EXIT

IF has_key

    The key turns inside the lock.
    You escape from the labyrinth.

ELSE

    The iron door is locked.

    FORBID_MOVE
```

---

## Instruction Recognition

Instructions are recognized only when they appear at the beginning of a line.

Example:

```text
IF has_key
```

is interpreted as an instruction.

However:

```text
The sign reads: IF YOU ENTER, YOU MAY NEVER RETURN
```

is interpreted as text.

This rule keeps the language easy to read while simplifying parsing.

---

## Complete Example

```text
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
```

---

## Version 1 Philosophy

Version 1 intentionally contains very few concepts:

- ENTRY
- EVENT
- EXIT
- Boolean flags
- IF / ELSE
- Boolean operators
- FORBID_MOVE

Everything else should emerge from combining these primitives.

Examples:

- A key can be represented by a flag.
- A monster can be represented by a flag.
- A quest can be represented by a flag.
- A puzzle can be represented by a set of flags.
- A locked door can be represented using a condition and `FORBID_MOVE`.

This minimalist approach keeps content creation accessible while allowing creators to build surprisingly rich exploration experiences.
