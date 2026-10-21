using CollaborativeLabyrinthsProject.Clab.Parser;

namespace CollaborativeLabyrinthsProject.Tests.Clab.Parser;

public sealed class ClabFileParserTests
{
    [Fact]
    public void Should_Parse_File()
    {
        var source =
"""
ENTRY

Hello

EVENT 1

Event text

EXIT

Goodbye
""";

        var parser = new ClabParser();

        var configuration =
            parser.Parse(source);

        Assert.Single(
            configuration.Events);
    }
}