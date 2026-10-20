using CollaborativeLabyrinthsProject.Clab.Model;

namespace CollaborativeLabyrinthsProject.Engine;

public sealed class FloorRuntime
{
    private readonly Dictionary<int, EventDefinition> _events;

    public FloorRuntime(IEnumerable<EventDefinition> events)
    {
        _events = events.ToDictionary(e => e.Number);
    }

    public EventDefinition? GetEvent(int eventNumber)
    {
        return _events.GetValueOrDefault(eventNumber);
    }
}