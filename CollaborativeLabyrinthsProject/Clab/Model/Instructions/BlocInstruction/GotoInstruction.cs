using CollaborativeLabyrinthsProject.Engine;

namespace CollaborativeLabyrinthsProject.Clab.Model.Instructions;

public record GotoInstruction(string TargetLabel) : IInstruction
{
    public virtual bool ShouldJump(ConditionEvaluator evaluator)
    {
        return true;
    }
}