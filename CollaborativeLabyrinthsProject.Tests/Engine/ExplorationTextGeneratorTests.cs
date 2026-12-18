using CollaborativeLabyrinthsProject.Clab.Model;
using CollaborativeLabyrinthsProject.Engine;

namespace CollaborativeLabyrinthsProject.Tests.Engine;

public sealed class ExplorationTextGeneratorTests
{
    [Fact]
    public void Should_Use_Custom_Text_For_Movement_And_Blocked_Movement()
    {
        var generator = new ExplorationTextGenerator(
            new TextConfiguration(new Dictionary<string, string>
            {
                ["NORTH"] = "You enter the northern passage.",
                ["CANNOT_MOVE"] = "The northern passage is sealed."
            }));

        Assert.Equal("You enter the northern passage.", generator.Generate("n", 1));
        Assert.Equal("The northern passage is sealed.", generator.Generate("n", 0));
    }

    [Fact]
    public void Should_Use_Default_Text_When_No_Custom_Text_Is_Set()
    {
        var generator = new ExplorationTextGenerator();

        Assert.Equal("You have walked to the north.", generator.Generate("n", 1));
        Assert.Equal("You cannot go that way.", generator.Generate("n", 0));
    }
}
