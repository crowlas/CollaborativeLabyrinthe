namespace CollaborativeLabyrinthsProject.Engine;

public sealed record InterpreterResult(
    bool MovementForbidden,
    bool ExplorationEnded,
    string? TeleportDestination)
{
    public static readonly InterpreterResult None = new(false, false, null);
}