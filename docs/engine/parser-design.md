# Parser Design

## Objective

Convert a `.clab` file into an in-memory representation that can be executed by the game engine.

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

↓

```text
FloorConfiguration
```

---

## Responsibilities

The parser is responsible for:

- Reading a `.clab` file
- Validating its syntax
- Producing a `FloorConfiguration`
- Reporting parsing errors

The parser is not responsible for:

- Generating a labyrinth
- Executing events
- Modifying flags
- Displaying text

These responsibilities belong to other engine components.

---

## Floor Configuration

A parsed floor.

```text
FloorConfiguration
├─ Entry
├─ Events
└─ Exit
```

Example:

```text
FloorConfiguration
├─ Entry
├─ Event 1
└─ Exit
```

---

## Blocks

A block represents one of the three sections supported by the language:

- ENTRY
- EVENT N
- EXIT

Structure:

```text
BlockDefinition
├─ Type
└─ Instructions
```

---

## Block Types

```text
ENTRY
EVENT
EXIT
```

---

## Event Definition

Represents a numbered event.

Structure:

```text
EventDefinition
├─ Number
└─ Instructions
```

Example:

```text
EVENT 5

An ancient altar stands before you.
```

becomes:

```text
EventDefinition
├─ Number = 5
└─ Instructions
```

---

## Instructions

Every executable element becomes an instruction.

```text
Instruction
```

The current implementation supports:

```text
DisplayTextInstruction
```

```text
FlagAssignmentInstruction
```

```text
IfInstruction
```

```text
ForbidMoveInstruction
```

---

## Display Text

Represents any text shown to the player.

Example:

```text
You find a rusty key.
```

Structure:

```text
DisplayTextInstruction
├─ Text
```

---

## Flag Assignment

Represents:

```text
has_key = true
```

or

```text
has_key = false
```

Structure:

```text
FlagAssignmentInstruction
├─ FlagName
└─ Value
```

Example:

```text
has_key = true
```

becomes:

```text
FlagAssignmentInstruction
├─ FlagName = has_key
└─ Value = true
```

---

## IF Instruction

Represents a conditional branch.

Example:

```text
IF has_key

    The door opens.

ELSE

    The door remains closed.
```

Structure:

```text
IfInstruction
├─ Condition
├─ TrueInstructions
└─ FalseInstructions
```

---

## FORBID_MOVE

Represents:

```text
FORBID_MOVE
```

Structure:

```text
ForbidMoveInstruction
```

---

## Conditions

Conditions are boolean expressions.

Examples:

```text
has_key
```

```text
NOT has_key
```

```text
has_key AND knows_password
```

```text
has_key OR lockpicked_door
```

```text
(has_key AND knows_password) OR master_access
```

---

## Condition Tree

Conditions are represented as a tree.

Example:

```text
(has_key AND knows_password)
OR master_access
```

becomes:

```text
OR
├─ AND
│  ├─ has_key
│  └─ knows_password
└─ master_access
```

This representation supports complex conditions while remaining easy to evaluate.

---

## Error Reporting

The parser should report clear errors.

Examples:

### Missing ENTRY

```text
EVENT 1

Hello.
```

Error:

```text
Missing ENTRY block.
```

### Missing EXIT

```text
ENTRY

Hello.
```

Error:

```text
Missing EXIT block.
```

### Invalid Assignment

```text
has_key = maybe
```

Error:

```text
Expected 'true' or 'false'.
```

### Invalid Condition

```text
IF AND has_key
```

Error:

```text
Invalid condition.
```

---

## Parser Result

A successful parse produces a complete `FloorConfiguration`.

This configuration can then be consumed by:

- The labyrinth generator
- The script interpreter
- The game engine
