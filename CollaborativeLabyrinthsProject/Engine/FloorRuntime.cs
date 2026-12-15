using CollaborativeLabyrinthsProject.Clab.Language;
using CollaborativeLabyrinthsProject.Clab.Model;
using CollaborativeLabyrinthsProject.Clab.Model.Instructions;
using CollaborativeLabyrinthsProject.Debugging;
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
        return interpreter.Execute(CreateTurnInstructions(floor, position));
    }

    private EventDefinition? FindEvent(int eventNumber)
    {
        return _configuration.Events.FirstOrDefault(e => e.Number == eventNumber);
    }

    public IReadOnlyList<IInstruction> CreateTurnInstructions(Floor floor, Position position)
    {
        var instructions = new List<IInstruction>();
        instructions.AddRange(_configuration.OnTurnStart.Instructions);
        instructions.AddRange(GetLocationInstructions(floor, position));
        instructions.AddRange(_configuration.OnMove.Instructions);
        foreach (var instruction in instructions)
        {
            DebugLogger.Log(instruction.ToString());
        }
        return instructions;
    }

    private IReadOnlyList<IInstruction> GetLocationInstructions(Floor floor, Position position)
    {
        if (position == floor.EntryPosition) return _configuration.Entry.Instructions;
        if (position == floor.ExitPosition)
            return [.. _configuration.Exit.Instructions, new EndExplorationInstruction()];

        var eventLocation = floor.GetEventAt(position);
        return eventLocation is not null ? GetEvent(eventLocation.EventNumber).Instructions : [];
    }

}