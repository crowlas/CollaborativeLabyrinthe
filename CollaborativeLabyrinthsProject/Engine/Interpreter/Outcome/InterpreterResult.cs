using CollaborativeLabyrinthsProject.Clab.Model.Instructions;

namespace CollaborativeLabyrinthsProject.Engine;

public sealed record InterpreterResult(
    bool MovementForbidden,
    bool ExplorationEnded,
    string? TeleportDestination,
    string? RequestedInputVariable,
    IReadOnlyList<IInstruction>? RemainingInstructions)
{
    public static readonly InterpreterResult None = new(false, false, null, null, null);
}