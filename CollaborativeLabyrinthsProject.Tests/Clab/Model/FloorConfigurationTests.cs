using CollaborativeLabyrinthsProject.Clab.Model;

namespace CollaborativeLabyrinthsProject.Tests.Clab.Model;

public sealed class FloorConfigurationTests
{
    [Fact]
    public void Should_Create_Floor_Configuration()
    {
        var floor = CreateConfiguration();
        Assert.NotNull(floor);
    }

    [Fact]
    public void EventCount_Should_Be_Highest_Event_Number()
    {
        var configuration = CreateConfiguration(new EventDefinition(10, []));
        Assert.Equal(10, configuration.EventCount);
    }

    [Fact]
    public void EventCount_Should_Be_Zero_When_No_User_Event_Exists()
    {
        var configuration = CreateConfiguration();
        Assert.Equal(0, configuration.EventCount);
    }

    [Fact]
    public void Should_Return_Entry_Event()
    {
        var configuration = CreateConfiguration();
        Assert.Equal(EventNumbers.Entry, configuration.Entry.Number);
    }

    [Fact]
    public void Should_Return_Exit_Event()
    {
        var configuration = CreateConfiguration();
        Assert.Equal(EventNumbers.Exit, configuration.Exit.Number);
    }

    private static FloorConfiguration CreateConfiguration(params EventDefinition[] events)
    {
        var allEvents = new List<EventDefinition>
        { new(EventNumbers.Entry, []) };
        allEvents.AddRange(events);
        allEvents.Add(new EventDefinition(EventNumbers.Exit, []));
        return new FloorConfiguration(new BlockDefinition([]), allEvents);
    }
}