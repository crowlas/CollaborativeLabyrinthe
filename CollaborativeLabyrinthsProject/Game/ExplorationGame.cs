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

    private bool _waitingForInput;

    private IReadOnlyList<IInstruction>? _pendingInstructions;
    private string? _requestedInputVariable;

    private string? _feedback;

    private ViewMode _viewMode = ViewMode.Exploration;

    public ExplorationGame()
    {
        var source = File.ReadAllText(Path.Combine("Content", "ask-name.clab"));

        var configuration = new ClabParser().Parse(source);

        _runtime = new FloorRuntime(configuration);

        _floor = new MazeGenerator().Generate(configuration.EventCount);
        _player = new Player(_floor.EntryPosition);

        _registry = new FlagRegistry();
        _output = new BufferedTextOutput();
        _interpreter = new ClabInterpreter(_registry, _output);

        _runtime.ExecuteAt(_floor, _player.Position, _interpreter);
    }

    public void Run()
    {
        while (true)
        {
            Render();

            var command = Console.ReadLine();

            if (_waitingForInput)
            {
                ReadPlayerInput(command);
                continue;
            }

            if (_viewMode == ViewMode.Teleport)
            {
                HandleTeleport();
                continue;
            }

            if (_viewMode != ViewMode.Exploration)
            {
                ReturnToExploration();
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

        if (!string.IsNullOrWhiteSpace(_feedback))
        {
            Console.WriteLine(_feedback);
            Console.WriteLine();
        }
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
        _runtime.ExecuteAt(_floor, _player.Position, _interpreter);
    }

    private bool HandleUtilityCommand(string? command)
    {
        switch (command)
        {
            case GameCommands.Map: OpenMap(); return true;
            case GameCommands.Flags: OpenFlags(); return true;
            default: return false;
        }
    }

    private void ReadPlayerInput(string? command)
    {
        if (!_waitingForInput) return;

        _feedback = null;
        _registry.Set(_requestedInputVariable!, command ?? string.Empty);
        _waitingForInput = false;
        _requestedInputVariable = null;

        if (_pendingInstructions is null) return;

        var result = _interpreter.Execute(_pendingInstructions);
        _pendingInstructions = null;
        if (!HandleInterpreterResult(result)) _viewMode = ViewMode.Exploration;
    }

    private void OpenMap()
    {
        _viewMode = ViewMode.Map;
        _feedback = null;
    }

    private void OpenFlags()
    {
        _viewMode = ViewMode.Flags;
        _feedback = null;
    }

    private void ReturnToExploration()
    {
        _viewMode = ViewMode.Exploration;
        _feedback = null;
    }

    private bool TryMove(string? command)
    {
        var previousPosition = _player.Position;
        var travelledTiles = _movementService.Move(_player, _floor, command);

        var result = _runtime.ExecuteAt(
            _floor, _player.Position, _interpreter);

        if (HandleInterpreterResult(result)) return false;


        if (result.MovementForbidden) _player.MoveTo(previousPosition);

        _feedback = _feedbackGenerator.Generate(command, travelledTiles);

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

    private bool HandleInterpreterResult(InterpreterResult result)
    {
        if (result.TeleportDestination is not null)
        {
            _pendingTeleportDestination = result.TeleportDestination;
            _viewMode = ViewMode.Teleport;
            return true;
        }

        if (result.RequestedInputVariable is not null)
        {
            _waitingForInput = true;
            _requestedInputVariable = result.RequestedInputVariable;
            _pendingInstructions = result.RemainingInstructions;
            _viewMode = ViewMode.Input;
            return true;
        }

        return false;
    }

}
