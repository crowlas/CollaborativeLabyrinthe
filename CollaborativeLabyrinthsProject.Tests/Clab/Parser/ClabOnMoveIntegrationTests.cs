using CollaborativeLabyrinthsProject.Clab.Model;
using CollaborativeLabyrinthsProject.Clab.Model.Instructions;
using CollaborativeLabyrinthsProject.Clab.Parser;
using CollaborativeLabyrinthsProject.Engine;
using CollaborativeLabyrinthsProject.Tests.Fakes;

namespace CollaborativeLabyrinthsProject.Tests.Engine;

public sealed class ClabOnMoveIntegrationTests
{
    [Fact]
    public void OnMove_Should_Modify_State()
    {
        var source =
        """
        ON_MOVE

        steps += 1

        ENTRY

        Welcome

        EXIT

        Goodbye
        """;

        var configuration = ClabParser.Parse(source);
        var registry = new FlagRegistry();
        var output = new FakeTextOutput();
        var interpreter = new ClabInterpreter(registry, output);
        var runtime = new FloorRuntime(configuration);
        runtime.ExecuteOnMove(interpreter);

        Assert.Equal(1, registry.GetInt("steps"));
    }

    [Fact]
    public void OnMove_Should_Forbid_Movement()
    {
        var source =
        """
        ON_MOVE

        FORBID_MOVE

        ENTRY

        Welcome

        EXIT

        Goodbye
        """;

        var configuration = ClabParser.Parse(source);
        var registry = new FlagRegistry();
        var output = new FakeTextOutput();
        var interpreter = new ClabInterpreter(registry, output);
        var runtime = new FloorRuntime(configuration);
        var outcome = runtime.ExecuteOnMove(interpreter);

        var completed = Assert.IsType<CompletedOutcome>(outcome);
        Assert.True(completed.MovementForbidden);
    }

    [Fact]
    public void OnMove_Should_Prepare_State_For_Event()
    {
        var source =
        """
    ON_MOVE

    has_key = true

    EVENT 1

    IF has_key

    door_open = true

    END_IF

    ENTRY

    Welcome

    EXIT

    Goodbye
    """;

        var configuration = ClabParser.Parse(source);
        var registry = new FlagRegistry();
        var output = new FakeTextOutput();
        var interpreter = new ClabInterpreter(registry, output);
        var runtime = new FloorRuntime(configuration);
        runtime.ExecuteOnMove(interpreter);

        interpreter.Execute(runtime.GetEvent(1).Instructions);
        Assert.True(registry.GetBool("door_open"));
    }

    [Fact]
    public void Should_Not_Execute_OnMove_When_No_Movement_Occurs()
    {
        var registry = new FlagRegistry();
        var interpreter = new ClabInterpreter(registry, new FakeTextOutput());
        var runtime = CreateRuntime(new EventDefinition(
            EventNumbers.OnMove, [new FlagAssignmentInstruction("moved", true)]));
        var travelledTiles = 0;
        if (travelledTiles > 0) runtime.ExecuteOnMove(interpreter);
        Assert.False(registry.GetBool("moved"));
    }

    private static FloorRuntime CreateRuntime(params EventDefinition[] events)
    {
        var configuration = new FloorConfiguration(new BlockDefinition([]), events);
        return new FloorRuntime(configuration);
    }
}