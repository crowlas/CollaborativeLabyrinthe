using CollaborativeLabyrinthsProject.Clab.Model.Conditions;

namespace CollaborativeLabyrinthsProject.Clab.Model.Instructions;

public sealed record IfInstruction(
    ICondition Condition,
    IReadOnlyList<IInstruction> TrueInstructions,
    IReadOnlyList<IInstruction> FalseInstructions)
    : IInstruction;