# Collaborative Labyrinths

Collaborative Labyrinths is a game engine for creating procedural text-based adventures.

Instead of building every room by hand, creators define reusable events using a simple scripting language. The engine generates labyrinths automatically and populates them with those events.

Launch command : dotnet run -c Release

## Vision

Create an accessible platform where anyone can design exploration experiences without programming knowledge.

A creator writes events.

The engine builds the labyrinth.

Every playthrough becomes unique.

## Core Concepts

### Procedural Labyrinths

Each floor is generated automatically.

A guaranteed path always exists between the entry and the exit.

Additional paths may emerge naturally from the maze generation.

### Event-Driven Exploration

Events define what happens during exploration.

Examples:

- Discover treasure
- Fight monsters
- Solve puzzles
- Trigger story scenes
- Find keys and unlock doors

### Accessible Scripting

The project aims to provide a human-readable language that allows non-programmers to create content.

## Design Principles

### Accessible Creation

Creating content should be possible without programming knowledge.

### Emergent Exploration

The labyrinth is different every time.
The experience emerges from the combination of procedural generation and creator-defined events.

### Reusable Content

Events should be reusable across multiple floors and configurations.

### Collaborative Creativity

Anyone can contribute events, encounters, stories, puzzles, or mechanics that can be combined with the work of others.

### Separation of Roles

The engine generates the labyrinth.
Creators define the experiences.
Players explore the result.

## License

Collaborative Labyrinths is open-source software licensed under the
[MIT License](LICENSE).

You are free to use, modify, distribute, and build commercial projects
based on this software, provided the original copyright and license
notices are preserved.
