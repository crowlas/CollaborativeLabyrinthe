using CollaborativeLabyrinthsProject.Clab.Model;
using CollaborativeLabyrinthsProject.Clab.Model.Instructions;

namespace CollaborativeLabyrinthsProject.Engine;

public sealed class FloorRuntime
{
    private readonly FloorConfiguration _configuration;

    private readonly HashSet<int> _visitedDefaultEvents = [];


    public FloorRuntime(FloorConfiguration configuration)
    {
        _configuration = configuration;
    }

    public EventDefinition GetEvent(int eventNumber)
    {
        return _configuration.Events
            .FirstOrDefault(e => e.Number == eventNumber)
            ?? CreateDefaultEvent(eventNumber);
    }

    private EventDefinition CreateDefaultEvent(
    int eventNumber)
    {
        var firstVisit = _visitedDefaultEvents.Add(eventNumber);

        return new EventDefinition(
            eventNumber,
            [
                new DisplayTextInstruction(firstVisit ?
                    $"You found a mark left by a previous adventurer. \"{eventNumber}\""
                    : $"This place is marked with the number {eventNumber}.")
            ]);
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
            return new InterpreterResult(false, false, null, null);
        }

        var eventDefinition = GetEvent(eventLocation.EventNumber);

        if (eventDefinition is null)
        {
            return new InterpreterResult(false, false, null, null);
        }

        return interpreter.Execute(eventDefinition.Instructions);
    }

}