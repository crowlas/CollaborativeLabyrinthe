using CollaborativeLabyrinthsProject.Clab.Language;
using CollaborativeLabyrinthsProject.Clab.Model;
using CollaborativeLabyrinthsProject.Clab.Model.Instructions;
using CollaborativeLabyrinthsProject.Game;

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
        return FindEvent(eventNumber) ?? CreateDefaultEvent(eventNumber);
    }

    public EventDefinition OnMove =>
        FindEvent(EventNumbers.OnMove) ?? new EventDefinition(EventNumbers.OnMove, []);

    public EventDefinition OnTurnStart => _configuration.OnTurnStart;

    public InterpreterOutcome ExecuteOnMove(ClabInterpreter interpreter)
    {
        return interpreter.Execute(OnMove.Instructions);
    }

    public InterpreterOutcome ExecuteOnTurnStart(ClabInterpreter interpreter)
    {
        return interpreter.Execute(OnTurnStart.Instructions);
    }

    private EventDefinition CreateDefaultEvent(int eventNumber)
    {
        var firstVisit = _visitedDefaultEvents.Add(eventNumber);
        return new EventDefinition(eventNumber,
            [
                new DisplayTextInstruction(firstVisit ?
                    ClabDefaultsTexts.FirstVisit(eventNumber) : ClabDefaultsTexts.Revisit(eventNumber))
            ]);
    }

    public InterpreterOutcome ExecuteAt(Floor floor, Position position, ClabInterpreter interpreter)
    {
        if (position == floor.EntryPosition)
            return interpreter.Execute(_configuration.Entry.Instructions);

        if (position == floor.ExitPosition)
            return interpreter.Execute(_configuration.Exit.Instructions);

        var eventLocation = floor.GetEventAt(position);
        if (eventLocation is null) return CompletedOutcome.None;

        return interpreter.Execute(GetEvent(eventLocation.EventNumber).Instructions);
    }

    private EventDefinition? FindEvent(int eventNumber)
    {
        return _configuration.Events.FirstOrDefault(
            e => e.Number == eventNumber);
    }

}