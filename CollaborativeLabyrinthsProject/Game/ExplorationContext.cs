using CollaborativeLabyrinthsProject.Clab.Model.Instructions;

namespace CollaborativeLabyrinthsProject.Game;

public sealed class ExplorationContext
{
    public ViewMode ViewMode { get; set; } = ViewMode.Exploration;
    public string? PendingTeleportDestination { get; set; }
    public IReadOnlyList<IInstruction>? PendingInstructions { get; set; }
    public string? RequestedInputVariable { get; set; }
    public string? MovementFeedback { get; set; }
}