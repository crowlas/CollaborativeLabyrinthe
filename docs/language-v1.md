# Collaborative Labyrinthe - Language V1

## Philosophy

The first version of Collaborative Labyrinthe intentionally contains very few concepts.

The engine only understands:

- Floors
- Events
- Boolean flags
- Conditions

Everything else is built from those primitives.

Examples:

- A key can be represented by a flag.
- A monster can be represented by a flag.
- A quest can be represented by a flag.
- A puzzle can be represented by a set of flags.

The objective is to keep the language accessible while allowing creators to build complex adventures.

---

## Floor Structure

A floor configuration contains:

- One `ENTRY`
- Zero or more numbered `EVENT`
- One `EXIT`

Example:

```text
ENTRY

You enter the labyrinth.

EVENT 1

You discover a torch.

EVENT 5

An ancient altar stands before you.

EXIT

You escape the labyrinth.
```

The highest event number determines the minimum size of the floor.

In the previous example, the floor contains at least:

```text
ENTRY -> 1 -> 2 -> 3 -> 4 -> 5 -> EXIT
```

Undefined events are considered empty events.

This allows creators to easily increase the minimum floor size without defining every event.

---

## Events

An event is executed every time the player enters it.

Example:

```text
EVENT 2

You hear distant noises.
```

Events are not automatically disabled after execution.

If an event must react differently after a previous visit, the creator must manage that behaviour using flags and conditions.

---

## Flags

Flags are named boolean values.

### Assign a value

```text
visited_altar = true
```

```text
visited_altar = false
```

### Examples

```text
has_key = true
```

```text
door_open = true
```

```text
has_key = false
```

---

## Conditions

Conditions allow events to react to the current state of flags.

### Simple condition

```text
IF has_key

    The door opens.
```

### Negation

```text
IF NOT has_key

    The door remains closed.
```

### AND

```text
IF has_key AND knows_password

    The vault opens.
```

### OR

```text
IF has_key OR lockpicked_door

    You can proceed.
```

### Combined expressions

```text
IF (has_key AND knows_password) OR has_master_access

    The vault opens.
```

---

## ELSE

An alternative branch may be provided.

```text
IF has_key

    The door opens.

ELSE

    The door remains closed.
```

---

## FORBID_MOVE

`FORBID_MOVE` cancels the player's movement.

The player remains on the previous position and the event is not entered.

Example:

```text
EVENT 3

IF has_key

    The key turns inside the lock.

ELSE

    The iron door is locked.

    FORBID_MOVE
```

This instruction is typically used to create doors, puzzles, progression gates, and other obstacles.

---

## Example Floor

```text
ENTRY

You wake up in an underground ruin.

EVENT 1

You find a rusty key.

has_key = true

EVENT 5

IF has_key

    The gate opens.

    gate_open = true

ELSE

    The gate remains closed.

    FORBID_MOVE

EXIT

You leave the labyrinth.
```
