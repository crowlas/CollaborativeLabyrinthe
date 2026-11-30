using CollaborativeLabyrinthsProject.Clab.Model.Conditions;

namespace CollaborativeLabyrinthsProject.Clab.Model.Instructions;

public sealed record WhileInstruction(
    ICondition Condition, IReadOnlyList<IInstruction> Instructions)
    : IInstruction;