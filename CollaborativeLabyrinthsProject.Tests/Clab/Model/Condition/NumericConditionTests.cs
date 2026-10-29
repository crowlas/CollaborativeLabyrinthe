using CollaborativeLabyrinthsProject.Clab.Model.Conditions;
using CollaborativeLabyrinthsProject.Engine;

namespace CollaborativeLabyrinthsProject.Tests.Clab.Model.Conditions;

public sealed class NumericConditionTests
{
    [Fact]
    public void Should_Be_True_When_Value_Is_Greater()
    {
        var registry = new FlagRegistry();

        registry.Set("coins", 10);

        var condition =
            new NumericCondition(
                "coins",
                5);

        Assert.True(
            condition.Evaluate(registry));
    }

    [Fact]
    public void Should_Be_True_When_Value_Is_Equal()
    {
        var registry = new FlagRegistry();

        registry.Set("coins", 5);

        var condition =
            new NumericCondition(
                "coins",
                5);

        Assert.True(
            condition.Evaluate(registry));
    }

    [Fact]
    public void Should_Be_False_When_Value_Is_Smaller()
    {
        var registry = new FlagRegistry();

        registry.Set("coins", 2);

        var condition =
            new NumericCondition(
                "coins",
                5);

        Assert.False(
            condition.Evaluate(registry));
    }
}