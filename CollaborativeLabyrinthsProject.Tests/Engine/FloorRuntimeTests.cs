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
        new EventDefinition(
            1,
            [
                new DisplayTextInstruction("Find a key")
            ])
    ],
    new BlockDefinition([]));

        var runtime = new FloorRuntime(configuration);

        var result = runtime.GetEvent(1);

        Assert.NotNull(result);
    }

    [Fact]
    public void Should_Return_Null_For_Unknown_Event()
    {
        var configuration = new FloorConfiguration(
    new BlockDefinition([]),
    [],
    new BlockDefinition([]));

        var runtime = new FloorRuntime(configuration);

        var result = runtime.GetEvent(42);

        Assert.Null(result);
    }

    [Fact]
    public void Should_Find_All_Events()
    {
        var configuration =
            new FloorConfiguration(
                new BlockDefinition([]),
                [
                    new EventDefinition(1, []),
                new EventDefinition(2, [])
                ],
                new BlockDefinition([]));

        var runtime =
            new FloorRuntime(configuration);

        Assert.NotNull(runtime.GetEvent(1));
        Assert.NotNull(runtime.GetEvent(2));
    }
}