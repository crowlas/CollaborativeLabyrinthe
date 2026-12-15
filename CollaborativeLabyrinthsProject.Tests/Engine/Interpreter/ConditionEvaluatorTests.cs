using CollaborativeLabyrinthsProject.Clab.Model.Conditions;
using CollaborativeLabyrinthsProject.Clab.Parser;
using CollaborativeLabyrinthsProject.Engine;

namespace CollaborativeLabyrinthsProject.Tests.Engine;

public sealed class ConditionEvaluatorTests
{
    [Fact]
    public void Should_Evaluate_Flag_Condition()
    {
        var registry = new FlagRegistry();
        registry.Set("has_key", true);

        var evaluator = new ConditionEvaluator(registry);

        Assert.True(evaluator.Evaluate(new FlagCondition("has_key")));
    }

    [Fact]
    public void Should_Evaluate_Not_Condition()
    {
        var registry = new FlagRegistry();
        registry.Set("has_key", true);

        var evaluator = new ConditionEvaluator(registry);

        Assert.False(evaluator.Evaluate(new NotCondition(
            new FlagCondition("has_key"))));
    }

    [Fact]
    public void Should_Evaluate_And_Condition()
    {
        var registry = new FlagRegistry();

        registry.Set("a", true);
        registry.Set("b", true);

        var evaluator = new ConditionEvaluator(registry);

        Assert.True(evaluator.Evaluate(new AndCondition(
            new FlagCondition("a"), new FlagCondition("b"))));
    }

    [Fact]
    public void Should_Return_False_When_Left_And_Is_False()
    {
        var registry = new FlagRegistry();

        registry.Set("a", false);
        registry.Set("b", true);

        var evaluator = new ConditionEvaluator(registry);

        Assert.False(evaluator.Evaluate(new AndCondition(
            new FlagCondition("a"), new FlagCondition("b"))));
    }

    [Fact]
    public void Should_Evaluate_Or_Condition()
    {
        var registry = new FlagRegistry();

        registry.Set("a", false);
        registry.Set("b", true);

        var evaluator = new ConditionEvaluator(registry);

        Assert.True(evaluator.Evaluate(new OrCondition(
            new FlagCondition("a"), new FlagCondition("b"))));
    }

    [Fact]
    public void Should_Evaluate_Numeric_Condition()
    {
        var registry = new FlagRegistry();

        registry.Set("coins", 5);

        var evaluator = new ConditionEvaluator(registry);

        var condition = new NumericCondition("coins", NumericOperator.GreaterOrEqual, 5);

        var result = evaluator.Evaluate(condition);

        Assert.True(result);
    }

    [Fact]
    public void Should_Return_False_When_Number_Is_Too_Low()
    {
        var registry = new FlagRegistry();

        registry.Set("coins", 2);

        var evaluator = new ConditionEvaluator(registry);

        var condition = new NumericCondition("coins", NumericOperator.GreaterOrEqual, 5);

        var result = evaluator.Evaluate(condition);

        Assert.False(result);
    }

    [Theory]
    [InlineData("coins >= 5", 5, true)]
    [InlineData("coins <= 5", 5, true)]
    [InlineData("coins > 5", 5, false)]
    [InlineData("coins < 5", 5, false)]

    [InlineData("coins > 5", 10, true)]
    [InlineData("coins < 5", 2, true)]

    [InlineData("coins <= 5", 10, false)]
    [InlineData("coins >= 5", 2, false)]
    public void Should_Evaluate_Parsed_Numeric_Conditions(string expression, int coins, bool expectedResult)
    {
        var registry = new FlagRegistry();
        registry.Set("coins", coins);

        var evaluator = new ConditionEvaluator(registry);
        var condition = ConditionParser.Parse(expression);

        Assert.Equal(expectedResult, evaluator.Evaluate(condition));
    }


}