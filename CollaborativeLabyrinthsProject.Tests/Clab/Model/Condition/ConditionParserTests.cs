using CollaborativeLabyrinthsProject.Clab.Model.Conditions;
using CollaborativeLabyrinthsProject.Clab.Parser;

namespace CollaborativeLabyrinthsProject.Tests.Clab.Parser;

public sealed class ConditionParserTests
{
    [Fact]
    public void Should_Parse_Flag_Condition()
    {
        var result = ConditionParser.Parse("has_key");

        Assert.IsType<FlagCondition>(result);
    }

    [Fact]
    public void Should_Parse_Not_Condition()
    {
        var result = ConditionParser.Parse("NOT has_key");

        Assert.IsType<NotCondition>(result);
    }

    [Theory]
    [InlineData("coins >= 5", NumericOperator.GreaterOrEqual)]
    [InlineData("coins <= 5", NumericOperator.LessOrEqual)]
    [InlineData("coins > 5", NumericOperator.Greater)]
    [InlineData("coins < 5", NumericOperator.Less)]
    public void Should_Parse_Numeric_Condition(
        string expression,
        NumericOperator expectedOperator)
    {
        var result = ConditionParser.Parse(expression);

        var numeric = Assert.IsType<NumericCondition>(result);

        Assert.Equal("coins", numeric.FlagName);
        Assert.Equal(expectedOperator, numeric.Operator);
        Assert.Equal(5, numeric.Value);
    }

    [Theory]
    [InlineData("coins == 5", "coins", "5")]
    [InlineData("playerName == Samuel", "playerName", "Samuel")]
    [InlineData("doorOpen == true", "doorOpen", "true")]
    public void Should_Parse_Equality_As_Text_Condition(
        string expression,
        string expectedFlag,
        string expectedValue)
    {
        var result = ConditionParser.Parse(expression);

        var text = Assert.IsType<TextCondition>(result);

        Assert.Equal(expectedFlag, text.FlagName);
        Assert.Equal(expectedValue, text.ExpectedValue);
    }

    [Fact]
    public void Should_Parse_And_Condition()
    {
        var condition = ConditionParser.Parse(
            "blue_crystal AND red_crystal");

        Assert.IsType<AndCondition>(condition);
    }

    [Theory]
    [InlineData("temperature < -5", NumericOperator.Less, -5)]
    [InlineData("temperature >= -10", NumericOperator.GreaterOrEqual, -10)]
    [InlineData("temperature <= -2", NumericOperator.LessOrEqual, -2)]
    public void Should_Parse_Negative_Numeric_Values(string expression, NumericOperator expectedOperator, int expectedValue)
    {
        var result = ConditionParser.Parse(expression);

        var condition = Assert.IsType<NumericCondition>(result);

        Assert.Equal("temperature", condition.FlagName);
        Assert.Equal(expectedOperator, condition.Operator);
        Assert.Equal(expectedValue, condition.Value);
    }
}