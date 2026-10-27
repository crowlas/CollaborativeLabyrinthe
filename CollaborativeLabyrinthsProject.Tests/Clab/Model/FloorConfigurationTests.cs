using CollaborativeLabyrinthsProject.Clab.Model;

namespace CollaborativeLabyrinthsProject.Tests.Clab.Model;

public class FloorConfigurationTests
{
    [Fact]
    public void Should_Create_Floor_Configuration()
    {
        var entry = new BlockDefinition([]);
        var exit = new BlockDefinition([]);

        var floor = new FloorConfiguration(
            entry,
            [],
            exit);

        Assert.NotNull(floor);
    }

    [Fact]
    public void EventCount_Should_Be_Highest_Event_Number()
    {
        var configuration =
            new FloorConfiguration(
                new BlockDefinition([]),
                [
                    new EventDefinition(10, [])
                ],
                new BlockDefinition([]));

        Assert.Equal(
            10,
            configuration.EventCount);
    }

    [Fact]
    public void EventCount_Should_Be_Zero_When_No_Events_Exist()
    {
        var configuration =
            new FloorConfiguration(
                new BlockDefinition([]),
                [],
                new BlockDefinition([]));

        Assert.Equal(
            0,
            configuration.EventCount);
    }
}