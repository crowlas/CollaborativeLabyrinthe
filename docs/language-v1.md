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
