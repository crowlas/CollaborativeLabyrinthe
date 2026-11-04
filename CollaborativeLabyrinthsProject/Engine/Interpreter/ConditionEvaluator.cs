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
                _registry.GetBool(flag.FlagName),

            NumericCondition numeric =>
                _registry.GetInt(numeric.FlagName) >= numeric.Value,

            NotCondition not =>
                !Evaluate(not.InnerCondition),

            EmptyCondition empty =>
                string.IsNullOrWhiteSpace(_registry.GetText(empty.VariableName)),

            AndCondition and =>
                Evaluate(and.Left) && Evaluate(and.Right),

            OrCondition or =>
                Evaluate(or.Left) || Evaluate(or.Right),

            TextCondition text =>
                _registry.GetText(text.FlagName) == text.ExpectedValue,

            _ => throw new InvalidOperationException(
                $"Unsupported condition type: {condition.GetType().Name}")
        };
    }
}