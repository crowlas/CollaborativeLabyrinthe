using CollaborativeLabyrinthsProject.Engine;
using CollaborativeLabyrinthsProject.Generation;
using CollaborativeLabyrinthsProject.Clab.Model;
using CollaborativeLabyrinthsProject.Clab.Model.Instructions;
using CollaborativeLabyrinthsProject.Clab.Model.Conditions;

var floor = new MazeGenerator().Generate(11, 5);

var player = new Player(floor.EntryPosition);

var configuration =
    new FloorConfiguration(
        new BlockDefinition([]),
        [
            new EventDefinition(
                1,
                [
                    new IfInstruction(
                        new FlagCondition("has_key"),
                        [
                            new DisplayTextInstruction(
                                "You already have the key.")
                        ],
                        [
                            new DisplayTextInstruction(
                                "You find a rusty key."),
                            new FlagAssignmentInstruction(
                                "has_key", true)
                        ])
                ])
        ],
        new BlockDefinition(
        [
            new IfInstruction(
                new FlagCondition("has_key"),
                [
                    new DisplayTextInstruction("You escape from the labyrinth.")
                ],
                [
                    new DisplayTextInstruction("The door is locked."),
                    new ForbidMoveInstruction()
                ])
        ]));

var runtime = new FloorRuntime(configuration);
var registry = new FlagRegistry();
var interpreter = new ClabInterpreter(registry, new ConsoleTextOutput());

//Console.WriteLine($"Event count = {floor.Events.Count}");

Console.WriteLine("Collaborative Labyrinthe");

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

    new MovementService().TryMove(
        player,
        floor,
        target);

    var eventLocation = floor.GetEventAt(player.Position);

    if (eventLocation is not null)
    {
        var eventDefinition = runtime.GetEvent(eventLocation.EventNumber);

        if (eventDefinition is not null)
        {
            interpreter.Execute(
                eventDefinition.Instructions);

            Console.WriteLine();
            //Console.WriteLine($"Executed event {eventLocation.EventNumber}");
        }
    }

    if (player.Position == floor.ExitPosition)
    {
        var result = interpreter.Execute(runtime.Exit.Instructions);

        if (!result.MovementForbidden)
        {
            Console.WriteLine();
            Console.WriteLine("Floor Complete.");
            break;
        }
    }
}