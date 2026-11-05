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
        Console.Clear();
        Console.WriteLine();
        switch (_viewMode)
        {
            case ViewMode.Map: RenderMap(); break;
            case ViewMode.Flags: RenderFlags(); break;
            case ViewMode.Teleport: RenderTeleport(); break;
            case ViewMode.Input: RenderInput(); break;
            default: RenderExploration(); break;
        }
    }

    private void RenderTeleport()
    {
        DisplayBufferedMessages();
        Console.WriteLine();
        PressToReturn();
    }

    private void RenderExploration()
    {
        DisplayBufferedMessages();
        RenderMovementFeedback();
        RenderPassages();
        Console.WriteLine();
        Console.Write("> ");
    }

    private void RenderPassages()
    {
        Console.WriteLine(GameTexts.Passages);
        foreach (var direction in new DirectionService()
            .GetAvailableDirections(_floor, _player.Position))
        {
            Console.WriteLine($"- {direction}");
        }
    }

    private void RenderMap()
    {
        Console.WriteLine(new DebugMapRenderer()
            .Render(_floor, _player.Position));
        PressToReturn();
    }

    private void RenderFlags()
    {
        foreach (var flag in _registry.GetAll())
            Console.WriteLine($"{flag.Key} = {flag.Value}");
        PressToReturn();
    }

    private void RenderInput()
    {
        DisplayBufferedMessages();
        Console.WriteLine();
        Console.Write("> ");
    }

    private static void PressToReturn()
    {
        Console.WriteLine();
        Console.WriteLine(GameTexts.PressEnterToReturn);
        Console.WriteLine();
        Console.Write("> ");
    }

    private void HandleTeleport()
    {
        var destination = _floor.GetPointOfInterest(_pendingTeleportDestination!);
        _player.MoveTo(destination);
        _pendingTeleportDestination = null;
        _viewMode = ViewMode.Exploration;
        ExecuteCurrentPosition();
    }

    private void RenderMovementFeedback()
    {
        if (string.IsNullOrWhiteSpace(_movementFeedback)) return;

        Console.WriteLine(_movementFeedback);
        Console.WriteLine();

        _movementFeedback = null;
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
            DisplayBufferedMessages();
            return true;
        }
        return false;
    }

    private void DisplayBufferedMessages()
    {
        var messages = _output.Consume();
        foreach (var message in messages) Console.WriteLine(message);
        if (messages.Count > 0) Console.WriteLine();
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
