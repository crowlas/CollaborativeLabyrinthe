using CollaborativeLabyrinthsProject.Clab.Model;
using CollaborativeLabyrinthsProject.Clab.Model.Instructions;
using CollaborativeLabyrinthsProject.Engine;

namespace CollaborativeLabyrinthsProject.Tests.Engine;

public sealed class FloorRuntimeTests
{
    [Fact]
    public void Should_Find_Event()
    {
        var runtime = CreateRuntime(new EventDefinition(1, []));
        var result = runtime.GetEvent(1);
        Assert.Equal(1, result.Number);
    }

    [Fact]
    public void Should_Return_Default_Event_For_Unknown_Event()
    {
        var runtime = CreateRuntime();
        var result = runtime.GetEvent(42);
        Assert.Equal(42, result.Number);
        Assert.Single(result.Instructions);
    }

    [Fact]
    public void Should_Find_All_Events()
    {
        var runtime = CreateRuntime(new EventDefinition(1, []), new EventDefinition(2, []));
        Assert.Equal(1, runtime.GetEvent(1).Number);
        Assert.Equal(2, runtime.GetEvent(2).Number);
    }

    [Fact]
    public void Should_Return_Same_Event_When_Defined()
    {
        var eventDefinition = new EventDefinition(7, []);
        var runtime = CreateRuntime(eventDefinition);
        var result = runtime.GetEvent(7);
        Assert.Same(eventDefinition, result);
    }

    [Fact]
    public void Should_Use_Custom_Text_For_Default_Event_Visits()
    {
        var configuration = new FloorConfiguration(
            new BlockDefinition([]),
            [
                new EventDefinition(EventNumbers.Entry, []),
                new EventDefinition(EventNumbers.Exit, [])
            ],
            new TextConfiguration(new Dictionary<string, string>
            {
                ["FIRST_VISIT"] = "First time in {eventNumber}",
                ["REVISIT"] = "Back in {eventNumber}"
            }));
        var runtime = new FloorRuntime(configuration);

        var firstVisit = Assert.IsType<DisplayTextInstruction>(
            runtime.GetEvent(42).Instructions.Single());
        var revisit = Assert.IsType<DisplayTextInstruction>(
            runtime.GetEvent(42).Instructions.Single());

        Assert.Equal("First time in 42", firstVisit.Text);
        Assert.Equal("Back in 42", revisit.Text);
    }

    private static FloorRuntime CreateRuntime(params EventDefinition[] events)
    {
        var configuration = new FloorConfiguration(
            new BlockDefinition([]),
            [
                new EventDefinition(EventNumbers.Entry, []),
                ..events,
                new EventDefinition(EventNumbers.Exit, [])
            ]);
        return new FloorRuntime(configuration);
    }
}