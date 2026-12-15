using CollaborativeLabyrinthsProject.Engine;

namespace CollaborativeLabyrinthsProject.Clab.Model.Conditions;

public sealed class NumericCondition : ICondition
{
    public string FlagName { get; }
    public NumericOperator Operator { get; }
    public int Value { get; }

    public NumericCondition(string flagName, NumericOperator @operator, int value)
    {
        FlagName = flagName;
        Operator = @operator;
        Value = value;
    }

    public bool Evaluate(FlagRegistry registry)
    {
        var currentValue = registry.GetInt(FlagName);
        return Operator switch
        {
            NumericOperator.Greater => currentValue > Value,
            NumericOperator.GreaterOrEqual => currentValue >= Value,
            NumericOperator.Less => currentValue < Value,
            NumericOperator.LessOrEqual => currentValue <= Value,
            _ => throw new InvalidOperationException($"Unsupported operator {Operator}")
        };
    }
}