# Future of CLAB

## Philosophy

CLAB is an authoring language for game logic and content. It should allow
creators to produce a working experience much faster than implementing the
same behavior directly in C#.

Coding logic remains necessary for advanced behavior. CLAB reduces the amount
of engine code required by keeping reusable rules, state, conditions, and
instructions close to the adventure files.

## System Ownership

New gaming systems should be added to CLAB whenever they can be represented
effectively by content and commands.

Changes to the C# engine are appropriate for foundational capabilities that
CLAB cannot express safely or efficiently on its own.

The engine provides infrastructure: generation, movement, event execution,
interpreter behavior, and persistent state.
CLAB describes how a particular experience uses that infrastructure.

## Evolution

CLAB is expected to evolve according to real authoring needs.

Features should emerge from actual scenarios and creator requirements
rather than from theoretical possibilities.

## Method Imports

Import and call support will evolve beyond flat instruction libraries.

Future method imports should allow creators to import named reusable methods,
call them clearly, preserve namespaces, and control arguments and return values
without exposing arbitrary scripting or recursion hazards.
