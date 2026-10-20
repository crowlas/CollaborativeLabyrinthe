# Technical Decisions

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

However, no current V1 requirement justifies their introduction.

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

