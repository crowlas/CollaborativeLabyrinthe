using CollaborativeLabyrinthsProject.Clab.Model;

namespace CollaborativeLabyrinthsProject.Tests.Clab.Model;

public sealed class FloorConfigurationTests
{
    [Fact]
    public void Empty_Configuration_Should_Behave_Correctly()
    {
        var configuration = CreateConfiguration();
        Assert.NotNull(configuration);
        Assert.Equal(0, configuration.EventCount);
        Assert.Equal(EventNumbers.Entry, configuration.Entry.Number);
        Assert.Equal(EventNumbers.Exit, configuration.Exit.Number);
    }

    [Fact]
    public void EventCount_Should_Be_Highest_Event_Number()
    {
        var configuration = CreateConfiguration(new EventDefinition(10, []));
        Assert.Equal(10, configuration.EventCount);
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