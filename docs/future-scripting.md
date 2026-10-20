# Future Scripting Capabilities

This document lists scripting capabilities that may be added in future versions.

The goal is not to commit to these features but to record ideas and ensure current design decisions remain compatible with future evolution.

---

## Creator Metadata

Future versions may expose information about the generated labyrinth.

Examples:

current_event.number

current_event.position

floor.event_count

These values would allow creators to adapt content to the generated floor.

---

## First Visit Detection

Future versions may expose:

current_event.first_visit

Example:

IF current_event.first_visit

    You discover a forgotten altar.

ELSE

    The altar stands silently.

---

## Player Choices

Version 2 may introduce player decisions.

Example:

CHOICE

    Open the chest

        opened_chest = true

    Ignore the chest

        ignored_chest = true

---

## Event Templates

Version 2 may allow reusable content.

Example:

TEMPLATE LockedDoor

IF has_key

    The door opens.

ELSE

    The door is locked.

    FORBID_MOVE

END_TEMPLATE

EVENT 5

USE LockedDoor

---

## Exploration Templates

Version 2 may allow replacing the default exploration text generator.

Example:

THEME AncientRuins

THEME HauntedCastle

THEME ForgottenMine

This would allow creators to control the atmosphere of a floor.
