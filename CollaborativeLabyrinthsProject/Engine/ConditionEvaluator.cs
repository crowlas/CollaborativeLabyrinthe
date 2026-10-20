using CollaborativeLabyrinthsProject.Clab.Model.Conditions;

namespace CollaborativeLabyrinthsProject.Engine;

public sealed class ConditionEvaluator
{
    private readonly FlagRegistry _registry;

    public ConditionEvaluator(FlagRegistry registry)
    {
        _registry = registry;
    }

    public bool Evaluate(ICondition condition)
    {
        return condition switch
        {
            FlagCondition flag =>
                _registry.Get(flag.FlagName),

            NotCondition not =>
                !Evaluate(not.InnerCondition),

            AndCondition and =>
                Evaluate(and.Left)
                && Evaluate(and.Right),

            OrCondition or =>
                Evaluate(or.Left)
                || Evaluate(or.Right),

            _ => throw new InvalidOperationException(
                $"Unsupported condition type: {condition.GetType().Name}")
        };
    }
}