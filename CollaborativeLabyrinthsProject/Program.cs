using CollaborativeLabyrinthsProject.Engine;
using CollaborativeLabyrinthsProject.Generation;

var floor = new SimpleFloorGenerator().Generate();

var player = new Player(floor.EntryPosition);

Console.WriteLine("Collaborative Labyrinthe");

while (true)
{
    Console.WriteLine();
    var description =
    new ExplorationTextGenerator()
        .Generate(player.Position);

    Console.WriteLine(description);

    Console.WriteLine();

    Console.WriteLine("Passages:");

    foreach (var direction in
             new DirectionService()
                 .GetAvailableDirections(
                     floor,
                     player.Position))
    {
        Console.WriteLine($"- {direction}");
    }

    Console.Write("> ");

    var command = Console.ReadLine();

    Position target = command switch
    {
        "n" => new Position(player.Position.X, player.Position.Y - 1),
        "s" => new Position(player.Position.X, player.Position.Y + 1),
        "e" => new Position(player.Position.X + 1, player.Position.Y),
        "w" => new Position(player.Position.X - 1, player.Position.Y),
        _ => player.Position
    };

    new MovementService().TryMove(
        player,
        floor,
        target);

    if (player.Position == floor.ExitPosition)
    {
        Console.WriteLine("Exit reached!");
        break;
    }
}