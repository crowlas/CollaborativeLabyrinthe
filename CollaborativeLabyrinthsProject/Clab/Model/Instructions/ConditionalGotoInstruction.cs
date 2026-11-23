using CollaborativeLabyrinthsProject.Clab.Model.Conditions;

namespace CollaborativeLabyrinthsProject.Clab.Model.Instructions;

/// <summary>
/// Jumps to a label when the condition evaluates
/// to true.
/// </summary>
public sealed record ConditionalGotoInstruction(
    ICondition Condition, string TargetLabel)
    : IInstruction;