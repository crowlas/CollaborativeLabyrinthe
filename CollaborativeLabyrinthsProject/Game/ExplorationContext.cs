using CollaborativeLabyrinthsProject.Clab.Model.Instructions;

namespace CollaborativeLabyrinthsProject.Game;

public sealed class ExplorationContext
{
    public ViewMode ViewMode { get; set; } = ViewMode.Exploration;
    public IReadOnlyList<IInstruction>? PendingInstructions { get; set; }
    public string? PendingTeleportDestination { get; set; }
    public int PendingInstructionIndex { get; set; } = 0;
    public string? RequestedInputVariable { get; set; }
    public string? MovementFeedback { get; set; }
    public bool ExplorationEnded { get; set; }
}