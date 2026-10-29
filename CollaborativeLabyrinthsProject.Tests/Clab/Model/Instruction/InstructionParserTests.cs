using CollaborativeLabyrinthsProject.Clab.Model.Instructions;
using CollaborativeLabyrinthsProject.Clab.Parser;

namespace CollaborativeLabyrinthsProject.Tests.Clab.Parser;

public sealed class InstructionParserTests
{
    [Fact]
    public void Should_Parse_Boolean_Assignment()
    {
        var result =
            InstructionParser.Parse(
                "has_key = true");

        var assignment =
            Assert.IsType<FlagAssignmentInstruction>(
                result);

        Assert.Equal(
            "has_key",
            assignment.FlagName);

        Assert.True(
            assignment.Value);
    }

    [Fact]
    public void Should_Parse_Numeric_Assignment()
    {
        var result =
            InstructionParser.Parse(
                "coins = 5");

        var assignment =
            Assert.IsType<NumericAssignmentInstruction>(
                result);

        Assert.Equal(
            "coins",
            assignment.FlagName);

        Assert.Equal(
            5,
            assignment.Value);
    }
}