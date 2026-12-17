using CollaborativeLabyrinthsProject.Debugging;
using CollaborativeLabyrinthsProject.Engine;

namespace CollaborativeLabyrinthsProject.Game;

public sealed class InteractionStateMachine
{
    private readonly ExplorationContext _context;
    private readonly Player _player;
    private readonly Floor _floor;
    private readonly FloorRuntime _runtime;
    private readonly ClabInterpreter _interpreter;
    private readonly FlagRegistry _registry;

    public InteractionStateMachine(ExplorationContext context, Player player, Floor floor,
        FloorRuntime runtime, ClabInterpreter interpreter, FlagRegistry registry)
    {
        _context = context;
        _player = player;
        _floor = floor;
        _runtime = runtime;
        _interpreter = interpreter;
        _registry = registry;
    }

    public void HandleOutcome(InterpreterOutcome outcome)
    {
        switch (outcome)
        {
            case TeleportOutcome teleport:
                _context.PendingTeleportDestination = teleport.Destination;
                _context.ViewMode = ViewMode.Teleport;
                return;

            case InputRequestOutcome input:
                _context.RequestedInputVariable = input.VariableName;
                _context.PendingInstructions = input.Instructions;
                _context.PendingInstructionIndex = input.NextInstructionIndex;
                _context.ViewMode = ViewMode.Input;
                return;

            case EndExplorationOutcome:
                _context.ExplorationEnded = true;
                return;

            case ForbidMoveOutcome:
            case ExecutionCompletedOutcome:
                return;

            default:
                throw new InvalidOperationException(
                    $"Unsupported outcome type: {outcome.GetType().Name}");
        }
    }

    public void HandleTeleport()
    {
        var destination = _floor.GetPointOfInterest(_context.PendingTeleportDestination!);
        _player.MoveTo(destination);
        _context.PendingTeleportDestination = null;
        _context.ViewMode = ViewMode.Exploration;
        var outcome = _runtime.ExecuteAt(_floor, _player.Position, _interpreter);
        HandleOutcome(outcome);
    }

    public void ReadPlayerInput(string? command)
    {
        ArgumentNullException.ThrowIfNull(_context.RequestedInputVariable);
        _registry.Set(_context.RequestedInputVariable, command ?? string.Empty);
        _context.RequestedInputVariable = null;
        _context.ViewMode = ViewMode.Exploration;
        ResumePendingInstructions();
    }

    private void ResumePendingInstructions()
    {
        if (_context.PendingInstructions is null) return;
        DebugLogger.Log($"RESUME index={_context.PendingInstructionIndex}");
        var instructions = _context.PendingInstructions;
        var instructionIndex = _context.PendingInstructionIndex;
        _context.PendingInstructions = null;
        _context.PendingInstructionIndex = 0;
        var outcome = _interpreter.Execute(instructions, instructionIndex);
        HandleOutcome(outcome);
    }


}