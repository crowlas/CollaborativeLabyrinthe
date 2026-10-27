using CollaborativeLabyrinthsProject.Clab.Model.Conditions;
using CollaborativeLabyrinthsProject.Clab.Model.Instructions;
using CollaborativeLabyrinthsProject.Clab.Parser;
using CollaborativeLabyrinthsProject.Engine;
using CollaborativeLabyrinthsProject.Tests.Fakes;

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

    [Fact]
    public void Should_Parse_If_Instruction()
    {
        var source =
    """
ENTRY

IF has_key

You escape.

ELSE

The door is locked.

EXIT
""";

        var parser = new ClabParser();

        var result = parser.Parse(source);

        var instruction =
            Assert.IsType<IfInstruction>(
                result.Entry.Instructions.Single());

        Assert.IsType<FlagCondition>(
            instruction.Condition);
    }

    [Fact]
    public void Should_Parse_Else_Branch()
    {
        var source =
    """
ENTRY

IF has_key

You escape.

ELSE

The door is locked.

EXIT
""";

        var parser = new ClabParser();

        var result = parser.Parse(source);

        var instruction =
            Assert.IsType<IfInstruction>(
                result.Entry.Instructions.Single());

        Assert.Single(
            instruction.TrueInstructions);

        Assert.Single(
            instruction.FalseInstructions);
    }

    [Fact]
    public void Should_Parse_And_Execute_If()
    {
        var source =
    """
ENTRY

IF has_key

door_open = true

ELSE

blocked = true

EXIT
""";

        var parser = new ClabParser();

        var configuration =
            parser.Parse(source);

        var registry = new FlagRegistry();

        registry.Set("has_key", true);

        var output = new FakeTextOutput();

        var interpreter =
            new ClabInterpreter(
                registry,
                output);

        interpreter.Execute(
            configuration.Entry.Instructions);

        Assert.True(
            registry.Get("door_open"));
    }


}