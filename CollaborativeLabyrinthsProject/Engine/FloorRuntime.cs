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
        return _configuration.Events.FirstOrDefault(e => e.Number == eventNumber);
    }

    public BlockDefinition Exit => _configuration.Exit;

    public InterpreterResult ExecuteAt(Floor floor, Position position, ClabInterpreter interpreter)
    {
        if (position == floor.EntryPosition)
        {
            return interpreter.Execute(_configuration.Entry.Instructions);
        }

        if (position == floor.ExitPosition)
        {
            return interpreter.Execute(_configuration.Exit.Instructions);
        }

        var eventLocation = floor.GetEventAt(position);

        if (eventLocation is null)
        {
            return new InterpreterResult(false, false);
        }

        var eventDefinition = GetEvent(eventLocation.EventNumber);

        if (eventDefinition is null)
        {
            return new InterpreterResult(false, false);
        }

        return interpreter.Execute(eventDefinition.Instructions);
    }

}