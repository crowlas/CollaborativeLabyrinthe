using CollaborativeLabyrinthsProject.Clab.Model.Instructions;
using CollaborativeLabyrinthsProject.Clab.Parser;
using CollaborativeLabyrinthsProject.Engine;
using CollaborativeLabyrinthsProject.Generation;

namespace CollaborativeLabyrinthsProject.Game;

public sealed class ExplorationGame
{
    private readonly Floor _floor;
    private readonly FloorRuntime _runtime;
    private readonly Player _player;
    private readonly FlagRegistry _registry;
    private readonly ClabInterpreter _interpreter;
    private readonly BufferedTextOutput _output;
    private readonly ExplorationTextGenerator _feedbackGenerator = new();
    private readonly MovementService _movementService = new();
    private string? _pendingTeleportDestination;
    private IReadOnlyList<IInstruction>? _pendingInstructions;
    private string? _requestedInputVariable;
    private string? _movementFeedback;
    private ViewMode _viewMode = ViewMode.Exploration;
    private readonly ExplorationRenderer _renderer = new();

    public ExplorationGame()
    {
        var source = File.ReadAllText(Path.Combine("Content", "cristal-maze.clab"));
        var configuration = new ClabParser().Parse(source);
        _runtime = new FloorRuntime(configuration);
        _floor = new MazeGenerator().Generate(configuration.EventCount);
        _player = new Player(_floor.EntryPosition);
        _registry = new FlagRegistry();
        _output = new BufferedTextOutput();
        _interpreter = new ClabInterpreter(_registry, _output);
        _runtime.ExecuteAt(_floor, _player.Position, _interpreter);
    }

    private void ResumePendingInstructions()
    {
        if (_pendingInstructions is null) return;

        var instructions = _pendingInstructions;
        _pendingInstructions = null;

        var outcome = _interpreter.Execute(instructions);
        if (outcome is not CompletedOutcome) _viewMode = ViewMode.Exploration;
    }

    public void Run()
    {
        while (true)
        {
            Render();
            var command = Console.ReadLine();
            switch (_viewMode)
            {
                case ViewMode.Input:
                    ReadPlayerInput(command);
                    continue;

                case ViewMode.Teleport:
                    HandleTeleport();
                    continue;

                case ViewMode.Map:
                case ViewMode.Flags:
                    _viewMode = ViewMode.Exploration;
                    continue;
            }

            if (HandleUtilityCommand(command)) continue;
            if (TryMove(command)) break;
        }
    }

    private void Render()
    {
        _renderer.Render(_viewMode, _floor, _player.Position,
            _registry, _output, _movementFeedback);
        _movementFeedback = null;
    }

    private void HandleTeleport()
    {
        var destination = _floor.GetPointOfInterest(_pendingTeleportDestination!);
        _player.MoveTo(destination);
        _pendingTeleportDestination = null;
        _viewMode = ViewMode.Exploration;
        ExecuteCurrentPosition();
    }

    private bool HandleUtilityCommand(string? command)
    {
        switch (command)
        {
            case GameCommands.Map: _viewMode = ViewMode.Map; return true;
            case GameCommands.Flags: _viewMode = ViewMode.Flags; return true;
            default: return false;
        }
    }

    private void ReadPlayerInput(string? command)
    {
        if (_viewMode != ViewMode.Input) return;

        _registry.Set(_requestedInputVariable!, command ?? string.Empty);
        _requestedInputVariable = null;
        _viewMode = ViewMode.Exploration;
        ResumePendingInstructions();
    }

    private InterpreterOutcome ExecuteCurrentPosition()
    {
        var outcome = _runtime.ExecuteAt(_floor, _player.Position, _interpreter);
        HandleInterpreterOutcome(outcome);
        return outcome;
    }

    private bool TryMove(string? command)
    {
        var previousPosition = _player.Position;
        var travelledTiles = _movementService.Move(_player, _floor, command);

        var outcome = ExecuteCurrentPosition();

        switch (outcome)
        {
            case TeleportOutcome:
            case InputRequestOutcome:
                return false;

            case CompletedOutcome completed:
                if (completed.MovementForbidden) _player.MoveTo(previousPosition);
                break;
        }

        _movementFeedback = _feedbackGenerator.Generate(command, travelledTiles);

        if (_player.Position == _floor.ExitPosition)
        {
            Console.Clear();
            ExplorationRenderer.DisplayBufferedMessages(_output);
            return true;
        }
        return false;
    }

    private void HandleInterpreterOutcome(InterpreterOutcome outcome)
    {
        switch (outcome)
        {
            case TeleportOutcome teleport:
                _pendingTeleportDestination = teleport.Destination;
                _viewMode = ViewMode.Teleport;
                return;

            case InputRequestOutcome input:
                _requestedInputVariable = input.VariableName;
                _pendingInstructions = input.RemainingInstructions;
                _viewMode = ViewMode.Input;
                return;

            case CompletedOutcome: return;

            default:
                throw new InvalidOperationException(
                    $"Unsupported outcome type: {outcome.GetType().Name}");
        }
    }

}
