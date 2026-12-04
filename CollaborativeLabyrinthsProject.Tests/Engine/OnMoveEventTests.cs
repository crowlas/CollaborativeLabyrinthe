using CollaborativeLabyrinthsProject.Clab.Model;
using CollaborativeLabyrinthsProject.Clab.Model.Instructions;
using CollaborativeLabyrinthsProject.Engine;
using CollaborativeLabyrinthsProject.Tests.Fakes;

namespace CollaborativeLabyrinthsProject.Tests.Engine;

public sealed class OnMoveEventTests
{
    [Fact]
    public void Should_Return_Empty_OnMove_When_Not_Defined()
    {
        var runtime = CreateRuntime();
        Assert.Empty(runtime.OnMove.Instructions);
    }

    [Fact]
    public void Should_Return_Defined_OnMove()
    {
        var onMove = new EventDefinition(EventNumbers.OnMove,
            [new DisplayTextInstruction("Moving")]);
        var runtime = CreateRuntime(onMove);
        Assert.Same(onMove, runtime.OnMove);
    }

    [Fact]
    public void Should_Execute_OnMove_Event()
    {
        var runtime = CreateRuntime(new EventDefinition(EventNumbers.OnMove,
            [new FlagAssignmentInstruction("moved", true)]));
        var registry = new FlagRegistry();
        var interpreter = new ClabInterpreter(registry, new FakeTextOutput());
        runtime.ExecuteOnMove(interpreter);
        Assert.True(registry.GetBool("moved"));
    }

    private static FloorRuntime CreateRuntime(params EventDefinition[] events)
    {
        var configuration = new FloorConfiguration(new BlockDefinition([]), events);
        return new FloorRuntime(configuration);
    }
}