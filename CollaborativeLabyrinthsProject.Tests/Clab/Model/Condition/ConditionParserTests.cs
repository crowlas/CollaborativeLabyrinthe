using CollaborativeLabyrinthsProject.Clab.Model.Conditions;
using CollaborativeLabyrinthsProject.Clab.Parser;

namespace CollaborativeLabyrinthsProject.Tests.Clab.Parser;

public sealed class ConditionParserTests
{
    [Fact]
    public void Should_Parse_Flag_Condition()
    {
        var result =
            ConditionParser.Parse("has_key");

        Assert.IsType<FlagCondition>(result);
    }

    [Fact]
    public void Should_Parse_Not_Condition()
    {
        var result =
            ConditionParser.Parse("NOT has_key");

        Assert.IsType<NotCondition>(result);
    }

    [Fact]
    public void Should_Parse_Numeric_Condition()
    {
        var result =
            ConditionParser.Parse("coins >= 5");

        var numeric =
            Assert.IsType<NumericCondition>(result);

        Assert.Equal(
            "coins",
            numeric.FlagName);

        Assert.Equal(
            5,
            numeric.Value);
    }

    [Fact]
    public void Should_Parse_And_Condition()
    {
        var condition = ConditionParser.Parse(
            "blue_crystal AND red_crystal");

        Assert.IsType<AndCondition>(condition);
    }

}