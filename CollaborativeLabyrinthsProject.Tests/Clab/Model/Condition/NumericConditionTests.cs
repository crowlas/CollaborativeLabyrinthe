using CollaborativeLabyrinthsProject.Clab.Model.Conditions;
using CollaborativeLabyrinthsProject.Engine;

namespace CollaborativeLabyrinthsProject.Tests.Clab.Model.Conditions;

public sealed class NumericConditionTests
{
    [Theory]
    [InlineData(10, NumericOperator.GreaterOrEqual, 5, true)]
    [InlineData(5, NumericOperator.GreaterOrEqual, 5, true)]
    [InlineData(2, NumericOperator.GreaterOrEqual, 5, false)]

    [InlineData(10, NumericOperator.LessOrEqual, 5, false)]
    [InlineData(5, NumericOperator.LessOrEqual, 5, true)]
    [InlineData(2, NumericOperator.LessOrEqual, 5, true)]

    [InlineData(10, NumericOperator.Greater, 5, true)]
    [InlineData(5, NumericOperator.Greater, 5, false)]
    [InlineData(2, NumericOperator.Greater, 5, false)]

    [InlineData(10, NumericOperator.Less, 5, false)]
    [InlineData(5, NumericOperator.Less, 5, false)]
    [InlineData(2, NumericOperator.Less, 5, true)]
    public void Should_Evaluate_Numeric_Condition(
        int currentValue,
        NumericOperator numericOperator,
        int expectedValue,
        bool expectedResult)
    {
        var registry = new FlagRegistry();

        registry.Set("coins", currentValue);

        var condition = new NumericCondition(
            "coins",
            numericOperator,
            expectedValue);

        Assert.Equal(
            expectedResult,
            condition.Evaluate(registry));
    }
}