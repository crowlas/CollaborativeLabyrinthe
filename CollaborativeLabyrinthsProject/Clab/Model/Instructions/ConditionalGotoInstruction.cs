using CollaborativeLabyrinthsProject.Clab.Model.Conditions;
using CollaborativeLabyrinthsProject.Engine;

namespace CollaborativeLabyrinthsProject.Clab.Model.Instructions;

/// <summary>
/// Jumps to a label when the condition evaluates
/// to true.
/// </summary>
public sealed record ConditionalGotoInstruction(
    ICondition Condition, string TargetLabel) : GotoInstruction(TargetLabel)
{
    public override bool ShouldJump(ConditionEvaluator evaluator)
    {
        return evaluator.Evaluate(Condition);
    }
}