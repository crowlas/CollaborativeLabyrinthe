# Technical Decisions

This file records general implementation decisions. Individual records are
kept in chronological order and describe the behavior that documentation and
tests should reflect.

## TD-001 - Configuration Format

Floor files use the `.clab` extension.

Reason:
Provides a dedicated format for Collaborative Labyrinthe
and allows future tooling support.

Status:
Accepted

---

## TD-002 - Event Execution

Events execute every time the player enters them.

Reason:
Keeps the engine simple.
Creators can manage repeated visits using flags.

Status:
Accepted

---

## TD-003 - Floor Size

The highest event number defines the minimum floor size.

Missing event numbers are considered empty events.

Status:
Accepted

---

## TD-004 - Player Experience

Players navigate using textual descriptions.

The complete map is available only in debug mode.

Status:
Accepted

---

## TD-005 - Progression Blocking

The FORBID_MOVE instruction prevents entry into an event.

Status:
Accepted

---

## TD-006 - Text Identifiers

Status:
Deferred

Reason:
Potential uses have been identified
(localisation, text reuse, UI targeting).

However, no current requirement justifies their introduction.

Text identifiers will be reconsidered when a concrete use case emerges.

---

## TD-007 - Event Realism

Status:
Accepted

Problem:

Some events may represent physical obstacles such as doors,
while the generated geometry may place them in locations that
do not feel realistic.

Decision:

The engine accepts this abstraction.

Events are situations, not physical objects.

The generator will not attempt to infer the nature of an event.

Future versions may expose generation metadata to creators,
allowing them to adapt their content to the generated layout.

Reason:

Keeps the generation algorithm simple and avoids introducing
special-case rules for specific event types.

---

## TD-008 - Variable Visibility

Status:
Accepted for the current version

Boolean, numeric, and text variables are stored in a shared flag registry.
The `flags` command displays the variables that have been assigned or read
from player input during the current run.

Decision:

The generic flag registry is exposed for debugging and development in the
current version.

Future versions should replace this generic view with creator-defined player
mechanics and presentation.

Reason:

Raw variable names are useful while developing CLAB adventures, but they are
not intended to remain the final player-facing representation of inventory,
statistics, objectives, or other game concepts.

---

## TD-009 - Import and Call

Status:
Accepted for the current version

Problem:

Creators need reusable sets of CLAB instructions without duplicating them
across adventures.

Decision:

Imported files are flat instruction libraries resolved relative to `Content/`.
They do not support floor-level `ENTRY`, `EVENT`, or `EXIT` blocks.

`CALL` expands the instructions of an imported file. The library namespace is
the imported filename without its directory or `.clab` extension.

Recursive calls and `CALL`/`RETURN` return values are not supported.

Future versions will improve import and call support to provide method-style
imports. This should allow reusable named methods while preserving clear
namespaces and avoiding the current flat-library behavior.

Reason:

Instruction expansion provides reusable behavior while keeping the current
parser and interpreter implementation simple.

---

## TD-010 - Default Text Personalization

Status:
Accepted

Problem:

Engine-generated interface and exploration text prevents creators from
localizing an adventure or applying a consistent theme.

Decision:

CLAB files may define a `TEXT` block containing named replacements for
default text. Unspecified keys use the engine default.

The initial keys cover entry and exit text, passage presentation, movement
feedback, utility prompts, direction labels, and generated event text.

Reason:

A named text configuration keeps localization and theme customization in
content rather than C# while preserving engine fallbacks for older or simple
CLAB files.

