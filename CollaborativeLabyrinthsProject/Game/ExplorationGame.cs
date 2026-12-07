using CollaborativeLabyrinthsProject.Clab.Parser;
using CollaborativeLabyrinthsProject.Engine;
using CollaborativeLabyrinthsProject.Generation;

namespace CollaborativeLabyrinthsProject.Game;

public sealed class ExplorationGame
{
    private readonly ExplorationContext _context = new();

    private readonly InteractionStateMachine _interaction;

    private readonly Floor _floor;
    private readonly FloorRuntime _runtime;
    private readonly Player _player;
    private readonly FlagRegistry _registry = new();
    private readonly ClabInterpreter _interpreter;
    private readonly BufferedTextOutput _output = new();
    private readonly ExplorationRenderer _renderer = new();

    private readonly ExplorationTextGenerator _feedbackGenerator = new();
    private readonly MovementService _movementService = new();

    public ExplorationGame(String filename)
    {
        var source = File.ReadAllText(Path.Combine("Content", filename));
        var configuration = ClabParser.Parse(source);
        _runtime = new FloorRuntime(configuration);
        _floor = new MazeGenerator().Generate(configuration.EventCount);
        _player = new Player(_floor.EntryPosition);
        _interpreter = new ClabInterpreter(_registry, _output);
        _interaction = new InteractionStateMachine(_context, _player, _floor, _runtime, _interpreter, _registry);
        var outcome = _interpreter.Execute(configuration.Globals.Instructions);
        _interaction.HandleOutcome(outcome);
        outcome = _runtime.ExecuteAt(_floor, _player.Position, _interpreter);
        _interaction.HandleOutcome(outcome);
    }

    public void Run()
    {
        while (true)
        {
            Render();

            var command = Console.ReadLine();
            switch (_context.ViewMode)
            {
                case ViewMode.Input:
                    _interaction.ReadPlayerInput(command);
                    continue;

                case ViewMode.Teleport:
                    _interaction.HandleTeleport();
                    continue;

                case ViewMode.Map:
                case ViewMode.Flags:
                    _context.ViewMode = ViewMode.Exploration;
                    continue;
            }
            if (HandleUtilityCommand(command)) continue;
            if (TryMove(command)) break;
        }
    }

    private void Render()
    {
        _runtime.ExecuteOnTurnStart(_interpreter);
        _renderer.Render(_context.ViewMode, _floor, _player.Position,
            _registry, _output, _context.MovementFeedback);
        _context.MovementFeedback = null;
    }

    private bool HandleUtilityCommand(string? command)
    {
        switch (command)
        {
            case GameCommands.Map: _context.ViewMode = ViewMode.Map; return true;
            case GameCommands.Flags: _context.ViewMode = ViewMode.Flags; return true;
            default: return false;
        }
    }

    private InterpreterOutcome ExecuteOnMove(Position previousPosition)
    {
        var outcome = _runtime.ExecuteOnMove(_interpreter);
        _interaction.HandleOutcome(outcome);
        if (outcome is CompletedOutcome completed && completed.MovementForbidden)
            _player.MoveTo(previousPosition);
        return outcome;
    }

    private bool TryMove(string? command)
    {
        var previousPosition = _player.Position;
        var travelledTiles = _movementService.Move(_player, _floor, command);

        if (travelledTiles == 0) return false;

        var moveOutcome = ExecuteOnMove(previousPosition);
        if (moveOutcome is CompletedOutcome moveCompleted && moveCompleted.MovementForbidden) return false;

        var outcome = _runtime.ExecuteAt(_floor, _player.Position, _interpreter);
        _interaction.HandleOutcome(outcome);

        switch (outcome)
        {
            case TeleportOutcome:
            case InputRequestOutcome:
                return false;

            case CompletedOutcome completed:
                if (completed.MovementForbidden) _player.MoveTo(previousPosition);
                break;
        }

        _context.MovementFeedback = _feedbackGenerator.Generate(command, travelledTiles);

        if (_player.Position == _floor.ExitPosition)
        {
            Console.Clear();
            ExplorationRenderer.DisplayBufferedMessages(_output);
            return true;
        }
        return false;
    }

}
