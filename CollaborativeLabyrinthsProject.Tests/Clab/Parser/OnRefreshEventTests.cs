using CollaborativeLabyrinthsProject.Clab.Model;
using CollaborativeLabyrinthsProject.Clab.Model.Instructions;
using CollaborativeLabyrinthsProject.Engine;
using CollaborativeLabyrinthsProject.Tests.Fakes;

public sealed class ClabOnMoveIntegrationTests
{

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