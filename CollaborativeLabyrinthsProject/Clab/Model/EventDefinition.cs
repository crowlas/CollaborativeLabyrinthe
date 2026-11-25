using CollaborativeLabyrinthsProject.Clab.Model.Instructions;

namespace CollaborativeLabyrinthsProject.Clab.Model;

public sealed record EventDefinition(int Number,
    IReadOnlyList<IInstruction> Instructions) : BlockDefinition(Instructions);