namespace CollaborativeLabyrinthsProject.Engine;

public sealed record InterpreterResult(
    bool MovementForbidden,
    bool ExplorationEnded,
    string? TeleportDestination,
    string? TeleportMessage
);
