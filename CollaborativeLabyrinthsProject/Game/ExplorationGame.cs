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

    private string? _lastCommand;

    public ExplorationGame()
    {
        var source = File.ReadAllText(
            Path.Combine("Content", "ordered.clab"));

        var configuration = new ClabParser().Parse(source);

        _runtime = new FloorRuntime(configuration);

        _floor = new MazeGenerator()
                .Generate(11, 5, configuration.Events.Count);

        _player =
            new Player(
                _floor.EntryPosition);

        _registry =
            new FlagRegistry();

        _output = new BufferedTextOutput();

        _interpreter =
            new ClabInterpreter(
                _registry,
                _output);

        _runtime.ExecuteAt(
            _floor,
            _player.Position,
            _interpreter);
    }

    public void Run()
    {
        while (true)
        {
            Render();

            var command =
                Console.ReadLine();

            if (HandleUtilityCommand(command))
            {
                continue;
            }

            if (TryMove(command))
            {
                break;
            }
        }
    }

    private void Render()
    {
        Console.Clear();

        DisplayBufferedMessages();

        var description =
            new ExplorationTextGenerator()
                .Generate(_lastCommand);

        if (!string.IsNullOrWhiteSpace(description))
        {
            Console.WriteLine(description);
            Console.WriteLine();
        }

        Console.WriteLine("Passages:");

        foreach (var direction in new DirectionService()
                     .GetAvailableDirections(
                         _floor,
                         _player.Position))
        {
            Console.WriteLine($"- {direction}");
        }

        Console.WriteLine();
        Console.Write("> ");
    }

    private bool HandleUtilityCommand(
        string? command)
    {
        if (command == "map")
        {
            Console.WriteLine();
            Console.WriteLine(
                new DebugMapRenderer()
                    .Render(
                        _floor,
                        _player.Position));

            Console.ReadKey();

            return true;
        }

        if (command == "flags")
        {
            Console.WriteLine();

            foreach (var flag in _registry.GetAll())
            {
                Console.WriteLine(
                    $"{flag.Key} = {flag.Value}");
            }

            Console.ReadKey();

            return true;
        }

        return false;
    }

    private bool TryMove(
        string? command)
    {
        var target =
            command switch
            {
                "n" => new Position(
                    _player.Position.X,
                    _player.Position.Y - 1),

                "s" => new Position(
                    _player.Position.X,
                    _player.Position.Y + 1),

                "e" => new Position(
                    _player.Position.X + 1,
                    _player.Position.Y),

                "w" => new Position(
                    _player.Position.X - 1,
                    _player.Position.Y),

                _ => _player.Position
            };

        var previousPosition =
            _player.Position;

        new MovementService()
            .TryMove(
                _player,
                _floor,
                target);

        var result =
            _runtime.ExecuteAt(
                _floor,
                _player.Position,
                _interpreter);

        if (result.MovementForbidden)
        {
            _player.MoveTo(previousPosition);
        }

        _lastCommand = _player.Position != previousPosition ? command : "wall";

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

        foreach (var message in messages)
        {
            Console.WriteLine(message);
        }

        if (messages.Count > 0)
        {
            Console.WriteLine();
        }
    }
}