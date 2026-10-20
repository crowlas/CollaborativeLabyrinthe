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

## Version 1

Version 1 supports loading and playing a single floor.

Example:

```text
tutorial.clab
```

or

```text
floor1.clab
```

The concept of an adventure already exists, but transitions between floors are not yet implemented.

---

## Future Versions

Future versions may support:

- Floor transitions
- Campaign progression
- Shared state between floors
- Adventure packaging
- Adventure publishing

These features are intentionally out of scope for Version 1.
```
