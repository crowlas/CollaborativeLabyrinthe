namespace CollaborativeLabyrinthsProject.Engine;

public sealed record CompletedOutcome(
    bool MovementForbidden,
    bool ExplorationEnded)
    : InterpreterOutcome
{
    public static readonly CompletedOutcome None = new(false, false);
}