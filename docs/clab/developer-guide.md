# Event Design Guidelines

## Avoid Blocking Mandatory Progression

Events can contain IF, ELSE and FORBID_MOVE instructions.

An event that blocks movement may prevent the player from
reaching later events.

Example:

EVENT 1

IF lever_enabled

The gate opens.

ELSE

The gate is locked.

FORBID_MOVE

EVENT 2

lever_enabled = true

> Every labyrinth contains a default path:
>
> ENTRY -> EVENT 1 -> EVENT 2 -> ... -> EXIT
>
> To ensure that the labyrinth remains solvable, an event `N`
> should not require a flag, item, or state that can only be
> obtained from an event numbered after `N`.
