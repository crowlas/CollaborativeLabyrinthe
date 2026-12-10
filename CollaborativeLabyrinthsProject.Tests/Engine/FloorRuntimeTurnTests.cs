using CollaborativeLabyrinthsProject.Clab.Model.Instructions;
using CollaborativeLabyrinthsProject.Clab.Parser;
using CollaborativeLabyrinthsProject.Engine;
using CollaborativeLabyrinthsProject.Generation;
using CollaborativeLabyrinthsProject.Tests.Fakes;

public sealed class FloorRuntimeTurnTests
{
    [Fact]
    public void Should_Add_OnTurnStart_Instructions()
    {
        var configuration = ClabParser.Parse(
        """
        ON_TURN_START

        turn = true
        """);

        var runtime = new FloorRuntime(configuration);
        var floor = new MazeGenerator().Generate(configuration.EventCount);
        var instructions = runtime.CreateTurnInstructions(floor, floor.EntryPosition);

        Assert.Contains(instructions,
            i => i is FlagAssignmentInstruction assignment && assignment.FlagName == "turn");
    }

    [Fact]
    public void Should_Add_OnMove_Instructions()
    {
        var configuration = ClabParser.Parse(
        """
        ON_MOVE

        moved = true
        """);

        var runtime = new FloorRuntime(configuration);
        var floor = new MazeGenerator().Generate(configuration.EventCount);
        var instructions = runtime.CreateTurnInstructions(floor, floor.EntryPosition);

        Assert.Contains(instructions,
            i => i is FlagAssignmentInstruction assignment && assignment.FlagName == "moved");
    }

    [Fact]
    public void Should_Add_Exit_Instructions()
    {
        var configuration =
            ClabParser.Parse(
            """
        EXIT

        Goodbye
        """);

        var runtime =
            new FloorRuntime(
                configuration);

        var floor =
            new MazeGenerator()
                .Generate(
                    configuration.EventCount);

        var instructions =
            runtime.CreateTurnInstructions(
                floor,
                floor.ExitPosition);

        Assert.Contains(
            instructions,
            i => i is DisplayTextInstruction
                 text
                 && text.Text == "Goodbye");
    }

}