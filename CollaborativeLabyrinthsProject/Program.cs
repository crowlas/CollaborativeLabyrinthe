using CollaborativeLabyrinthsProject.Engine;
using CollaborativeLabyrinthsProject.Generation;
using CollaborativeLabyrinthsProject.Clab.Parser;

var source = File.ReadAllText(Path.Combine("Content", "empty.clab"));
var configuration = new ClabParser().Parse(source);
var runtime = new FloorRuntime(configuration);

var floor = new MazeGenerator()
    .Generate(11, 5, configuration.Events.Count);

var player = new Player(floor.EntryPosition);

var registry = new FlagRegistry();
var interpreter = new ClabInterpreter(registry, new ConsoleTextOutput());

//Console.WriteLine("Collaborative Labyrinthe");
//Console.WriteLine($"Event count = {floor.Events.Count}");

runtime.ExecuteAt(floor, player.Position, interpreter);

while (true)
{
    Console.WriteLine();
    var description = new ExplorationTextGenerator().Generate(player.Position);

    Console.WriteLine(description);

    Console.WriteLine();

    Console.WriteLine("Passages:");

    foreach (var direction in new DirectionService()
            .GetAvailableDirections(floor, player.Position))
    {
        Console.WriteLine($"- {direction}");
    }

    Console.Write("> ");

    var command = Console.ReadLine();

    if (command == "map")
    {
        Console.WriteLine();

        Console.WriteLine(new DebugMapRenderer()
            .Render(floor, player.Position));

        continue;
    }

    if (command == "flags")
    {
        foreach (var flag in registry.GetAll())
        {
            Console.WriteLine($"{flag.Key} = {flag.Value}");
        }

        continue;
    }

    Position target = command switch
    {
        "n" => new Position(player.Position.X, player.Position.Y - 1),
        "s" => new Position(player.Position.X, player.Position.Y + 1),
        "e" => new Position(player.Position.X + 1, player.Position.Y),
        "w" => new Position(player.Position.X - 1, player.Position.Y),
        _ => player.Position
    };

    var previousPosition = player.Position;

    new MovementService().TryMove(player, floor, target);

    var result = runtime.ExecuteAt(
        floor, player.Position, interpreter);

    if (result.MovementForbidden)
    {
        player.MoveTo(previousPosition);
        continue;
    }

    if (player.Position == floor.ExitPosition)
    {
        Console.WriteLine();
        Console.WriteLine("Floor Complete.");
        break;
    }

}