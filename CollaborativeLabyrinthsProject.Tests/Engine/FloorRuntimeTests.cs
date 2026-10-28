using CollaborativeLabyrinthsProject.Clab.Model;
using CollaborativeLabyrinthsProject.Clab.Model.Instructions;
using CollaborativeLabyrinthsProject.Engine;

namespace CollaborativeLabyrinthsProject.Tests.Engine;

public sealed class FloorRuntimeTests
{
    [Fact]
    public void Should_Find_Event()
    {
        var configuration = new FloorConfiguration(
            new BlockDefinition([]),
                [
                    new EventDefinition(1,
                        [new DisplayTextInstruction("Find a key")])
                ],
                new BlockDefinition([]));

        var runtime = new FloorRuntime(configuration);
        var result = runtime.GetEvent(1);

        Assert.Equal(1, result.Number);
    }

    [Fact]
    public void Should_Return_Default_Event_For_Unknown_Event()
    {
        var configuration = new FloorConfiguration(
                new BlockDefinition([]), [], new BlockDefinition([]));

        var runtime = new FloorRuntime(configuration);
        var result = runtime.GetEvent(42);

        Assert.Equal(42, result.Number);
        Assert.Single(result.Instructions);
    }

    [Fact]
    public void Should_Find_All_Events()
    {
        var configuration = new FloorConfiguration(
                new BlockDefinition([]),
                [new EventDefinition(1, []), new EventDefinition(2, [])],
                new BlockDefinition([]));

        var runtime = new FloorRuntime(configuration);

        Assert.Equal(1, runtime.GetEvent(1).Number);
        Assert.Equal(2, runtime.GetEvent(2).Number);
    }

    [Fact]
    public void Should_Return_Same_Event_When_Defined()
    {
        var eventDefinition = new EventDefinition(7,
                [new DisplayTextInstruction("Treasure")]);

        var configuration = new FloorConfiguration(
                new BlockDefinition([]), [eventDefinition],
                new BlockDefinition([]));

        var runtime = new FloorRuntime(configuration);
        var result = runtime.GetEvent(7);

        Assert.Same(eventDefinition, result);
    }
}
