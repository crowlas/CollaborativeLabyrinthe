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
}