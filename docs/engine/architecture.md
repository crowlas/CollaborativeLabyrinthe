# Architecture

## Core Concepts

### Floor

Represents a generated labyrinth.

Responsibilities:

- Store traversable cells
- Store walls
- Store entry position
- Store exit position
- Store event positions

---

### Player

Represents the explorer.

Responsibilities:

- Store current position

All progression is handled through flags.

---

### Flag Registry

Stores the state of the current run.

Examples:

- has_key
- door_open
- found_secret

Responsibilities:

- Read flag values
- Modify flag values

---

### Floor Configuration

Represents a parsed `.clab` file.

Responsibilities:

- Store ENTRY content
- Store EVENT content
- Store EXIT content

---

### Script Interpreter

Executes CLAB instructions.

Responsibilities:

- Display text
- Update flags
- Evaluate conditions
- Apply FORBID_MOVE

---

### Labyrinth Generator

Creates playable floors.

Responsibilities:

- Generate the maze
- Place ENTRY
- Place EXIT
- Place events
- Guarantee progression
