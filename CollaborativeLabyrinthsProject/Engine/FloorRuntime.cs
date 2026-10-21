using CollaborativeLabyrinthsProject.Clab.Model;

namespace CollaborativeLabyrinthsProject.Engine;

public sealed class FloorRuntime
{
    private readonly FloorConfiguration _configuration;

    public FloorRuntime(FloorConfiguration configuration)
    {
        _configuration = configuration;
    }

    public EventDefinition? GetEvent(int eventNumber)
    {
        return _configuration.Events
            .FirstOrDefault(e => e.Number == eventNumber);
    }

    public BlockDefinition Exit =>
        _configuration.Exit;
}