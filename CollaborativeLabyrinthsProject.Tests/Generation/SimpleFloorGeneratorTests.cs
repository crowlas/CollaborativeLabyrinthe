using CollaborativeLabyrinthsProject.Generation;

namespace CollaborativeLabyrinthsProject.Tests.Generation;

public sealed class SimpleFloorGeneratorTests
{
    [Fact]
    public void Should_Create_Floor()
    {
        var generator = new SimpleFloorGenerator();

        var floor = generator.Generate();

        Assert.NotNull(floor);
    }

    [Fact]
    public void Should_Create_Entry()
    {
        var generator = new SimpleFloorGenerator();

        var floor = generator.Generate();

        Assert.NotEqual(
            floor.EntryPosition,
            floor.ExitPosition);
    }

    [Fact]
    public void Should_Create_Event()
    {
        var generator = new SimpleFloorGenerator();

        var floor = generator.Generate();

        Assert.Single(floor.EventPositions);
    }
}