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
}