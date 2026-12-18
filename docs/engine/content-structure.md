# Content Structure

## Philosophy

A `.clab` file describes exactly one floor.

A complete adventure may contain multiple floors.

This keeps floor design simple while allowing larger experiences to be built by combining several floors.

---

## Adventure Structure

Example:

```text
The Lost Temple/
├─ floor1.clab
├─ floor2.clab
├─ floor3.clab
└─ README.md
```

Each floor is generated independently.

---

## Current support

The current engine loads and plays a single floor.

Example:

```text
tutorial.clab
```

or

```text
floor1.clab
```

Floor-to-floor transitions are not implemented yet.

---

## Planned adventure support

The planned adventure support includes:

- Floor transitions
- Campaign progression
- Shared state between floors
- Adventure packaging
- Adventure publishing

These features require linking CLAB files into a larger adventure structure.
