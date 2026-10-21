using CollaborativeLabyrinthsProject.Clab.Model.Instructions;
using CollaborativeLabyrinthsProject.Clab.Parser;

namespace CollaborativeLabyrinthsProject.Tests.Clab.Parser;

public sealed class ClabParserTests
{
    [Fact]
    public void Should_Parse_Minimal_Floor()
    {
        var source =
"""
ENTRY

You enter the labyrinth.

EXIT

You escape.
""";

        var parser = new ClabParser();

        var result = parser.Parse(source);

        Assert.NotNull(result);
    }

    [Fact]
    public void Should_Parse_Entry_Text()
    {
        var source =
"""
ENTRY

You enter the labyrinth.

EXIT

You escape.
""";

        var parser = new ClabParser();

        var result = parser.Parse(source);

        Assert.Single(
            result.Entry.Instructions);
    }

    [Fact]
    public void Should_Parse_Exit_Text()
    {
        var source =
"""
ENTRY

You enter the labyrinth.

EXIT

You escape.
""";

        var parser = new ClabParser();

        var result = parser.Parse(source);

        Assert.Single(
            result.Exit.Instructions);
    }

    [Fact]
    public void Should_Parse_Flag_Assignment_True()
    {
        var source =
    """
ENTRY

has_key = true

EXIT
""";

        var parser = new ClabParser();

        var result = parser.Parse(source);

        var instruction =
            Assert.IsType<FlagAssignmentInstruction>(
                result.Entry.Instructions.Single());

        Assert.Equal("has_key", instruction.FlagName);
        Assert.True(instruction.Value);
    }

    [Fact]
    public void Should_Parse_Flag_Assignment_False()
    {
        var source =
    """
ENTRY

has_key = false

EXIT
""";

        var parser = new ClabParser();

        var result = parser.Parse(source);

        var instruction =
            Assert.IsType<FlagAssignmentInstruction>(
                result.Entry.Instructions.Single());

        Assert.Equal("has_key", instruction.FlagName);
        Assert.False(instruction.Value);
    }

    [Fact]
    public void Should_Parse_Forbid_Move()
    {
        var source =
    """
ENTRY

FORBID_MOVE

EXIT
""";

        var parser = new ClabParser();

        var result = parser.Parse(source);

        Assert.IsType<ForbidMoveInstruction>(
            result.Entry.Instructions.Single());
    }
}