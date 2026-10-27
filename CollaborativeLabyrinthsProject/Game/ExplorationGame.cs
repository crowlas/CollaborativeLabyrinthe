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
    private int _travelledTiles;



    public ExplorationGame()
    {
        var source = File.ReadAllText(
            Path.Combine("Content", "many-event.clab"));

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
            if (HandleUtilityCommand(command)) { continue; }
            if (TryMove(command)) { break; }
        }
    }

    private void Render()
    {
        Console.Clear();
        Console.SetCursorPosition(0, 0);

        DisplayBufferedMessages();

        var description = new ExplorationTextGenerator()
            .Generate(_lastCommand, _travelledTiles);

        if (!string.IsNullOrWhiteSpace(description))
        {
            Console.WriteLine(description);
            Console.WriteLine();
        }

        Console.WriteLine("Passages:");

        foreach (var direction in new DirectionService()
            .GetAvailableDirections(_floor, _player.Position))
        {
            Console.WriteLine($"- {direction}");
        }

        Console.WriteLine();
        Console.Write("> ");
    }



    private bool HandleUtilityCommand(string? command)
    {
        if (command == "map")
        {
            Console.WriteLine();
            Console.WriteLine(new DebugMapRenderer()
                .Render(_floor, _player.Position));

            Console.ReadKey();

            return true;
        }

        if (command == "flags")
        {
            Console.WriteLine();

            foreach (var flag in _registry.GetAll())
            {
                Console.WriteLine($"{flag.Key} = {flag.Value}");
            }

            Console.ReadKey();
            return true;
        }
        return false;
    }

    private bool TryMove(string? command)
    {
        var previousPosition = _player.Position;
        _travelledTiles = ExecuteMovement(command);

        var result = _runtime.ExecuteAt(
            _floor, _player.Position, _interpreter);

        if (result.MovementForbidden)
        {
            _player.MoveTo(previousPosition);
        }

        _lastCommand = _travelledTiles > 0 ? command : "wall";

        if (_player.Position == _floor.ExitPosition)
        {
            Console.Clear();
            DisplayBufferedMessages();
            return true;
        }

        return false;
    }



    private int ExecuteMovement(string? command)
    {
        return command switch
        {
            "N" => Travel(0, -1),
            "S" => Travel(0, 1),
            "E" => Travel(1, 0),
            "W" => Travel(-1, 0),

            _ => MoveOneTile(command)
        };
    }

    private int Travel(int deltaX, int deltaY)
    {
        return new AutoTravelService()
            .Travel(_player, _floor, deltaX, deltaY);
    }

    private int MoveOneTile(string? command)
    {
        var previousPosition = _player.Position;
        var target = command switch
        {
            "n" => new Position(
                previousPosition.X,
                previousPosition.Y - 1),

            "s" => new Position(
                previousPosition.X,
                previousPosition.Y + 1),

            "e" => new Position(
                previousPosition.X + 1,
                previousPosition.Y),

            "w" => new Position(
                previousPosition.X - 1,
                previousPosition.Y),

            _ => previousPosition
        };

        new MovementService().TryMove(_player, _floor, target);
        return _player.Position != previousPosition ? 1 : 0;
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