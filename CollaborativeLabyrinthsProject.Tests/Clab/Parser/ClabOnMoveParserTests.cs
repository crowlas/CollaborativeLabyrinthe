using CollaborativeLabyrinthsProject.Clab.Parser;
using CollaborativeLabyrinthsProject.Clab.Model.Instructions;

namespace CollaborativeLabyrinthsProject.Tests.Clab.Parser;

public sealed class ClabOnMoveParserTests
{
    [Fact]
    public void Should_Parse_OnMove_Block()
    {
        var source =
        """
        ON_MOVE

        FORBID_MOVE

        ENTRY

        Hello

        EXIT
        """;

        var configuration = ClabParser.Parse(source);
        Assert.Contains(configuration.OnMove.Instructions, i => i is ForbidMoveInstruction);
    }
}