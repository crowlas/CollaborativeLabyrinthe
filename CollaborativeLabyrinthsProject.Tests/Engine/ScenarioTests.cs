using CollaborativeLabyrinthsProject.Clab.Parser;
using CollaborativeLabyrinthsProject.Engine;
using CollaborativeLabyrinthsProject.Tests.Fakes;

namespace CollaborativeLabyrinthsProject.Tests.Engine;

public sealed class ScenarioTests
{
    [Fact]
    public void Should_Propagate_State_Between_Events()
    {
        var source =
"""
ENTRY

EVENT 1

has_key = true

EVENT 2

IF has_key

door_open = true

EXIT
""";

        var configuration = ClabParser.Parse(source);
        var registry = new FlagRegistry();
        var output = new FakeTextOutput();
        var interpreter = new ClabInterpreter(registry, output);
        interpreter.Execute(configuration.Events.Single(e => e.Number == 1).Instructions);
        interpreter.Execute(configuration.Events.Single(e => e.Number == 2).Instructions);
        Assert.True(registry.GetBool("door_open"));
    }
}