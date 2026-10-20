# What is Collaborative Labyrinthe?

Collaborative Labyrinthe is an engine for creating procedural exploration experiences.

Creators do not build maps.

Creators build events.

The engine generates labyrinths and distributes those events throughout the floor.

A single event can be encountered in many different contexts.
A single floor configuration can produce many different adventures.

The long-term objective is to create a community-driven ecosystem where creators can publish reusable content and players can combine that content into unique exploration experiences.

---

## Design Principles

### Accessible Creation

Creating content should be possible without programming knowledge.

### Emergent Exploration

The labyrinth is different every time.
The experience emerges from the combination of procedural generation and creator-defined events.

### Reusable Content

Events should be reusable across multiple floors and configurations.

### Collaborative Creativity

Anyone can contribute events, stories, puzzles or mechanics that can be combined with the work of others.

### Separation of Roles

The engine generates the labyrinth.
Creators define the experiences.
Players explore the result.

---

## Creator Building Blocks

The first version of Collaborative Labyrinthe intentionally limits the number of concepts.

Creators can define:

- Event descriptions
- Boolean flags
- Conditional text
- Progression blockers

Everything else emerges from these primitives.

Items, enemies, quests, puzzles and inventories can all be simulated using flags and conditions.

---

## Version 1 Philosophy

The first version intentionally contains very few concepts.

The engine only understands:

- Floors
- Events
- Flags

Everything else is created through combinations of those concepts.

A sword is a flag.

A defeated monster is a flag.

A completed quest is a flag.

A puzzle is a combination of flags.

This minimalist approach keeps content creation accessible while allowing surprisingly complex adventures to emerge.
