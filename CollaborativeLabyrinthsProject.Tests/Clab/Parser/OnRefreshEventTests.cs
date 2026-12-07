using CollaborativeLabyrinthsProject.Clab.Model;
using CollaborativeLabyrinthsProject.Clab.Model.Instructions;
using CollaborativeLabyrinthsProject.Engine;
using CollaborativeLabyrinthsProject.Tests.Fakes;

public sealed class ClabOnMoveIntegrationTests
{
    [Fact]
    public void Should_Execute_OnRefresh_Event()
    {
        var runtime = CreateRuntime(new EventDefinition(
            EventNumbers.OnTurnStart, [new FlagAssignmentInstruction("refreshed", true)]));
        var registry = new FlagRegistry();
        var interpreter = new ClabInterpreter(registry, new FakeTextOutput());
        runtime.ExecuteOnTurnStart(interpreter);

        Assert.True(registry.GetBool("refreshed"));
    }

    [Fact]
    public void Should_Return_Empty_OnTurnStart_When_Missing()
    {
        var runtime = CreateRuntime();
        Assert.Empty(runtime.OnTurnStart.Instructions);
    }

    private static FloorRuntime CreateRuntime(params EventDefinition[] events)
    {
        var configuration = new FloorConfiguration(new BlockDefinition([]), events);
        return new FloorRuntime(configuration);
    }
}