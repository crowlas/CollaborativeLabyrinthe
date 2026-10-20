using CollaborativeLabyrinthsProject.Clab.Model.Instructions;

namespace CollaborativeLabyrinthsProject.Clab.Model;

public sealed record BlockDefinition(
    IReadOnlyList<IInstruction> Instructions);