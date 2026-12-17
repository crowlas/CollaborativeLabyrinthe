using CollaborativeLabyrinthsProject.Game;

var contentDirectory = Path.Combine(AppContext.BaseDirectory, "Content");

if (!Directory.Exists(contentDirectory))
{
    Console.WriteLine("Content directory not found.");
    return;
}

var adventures = Directory.GetFiles(contentDirectory, "*.clab");

if (adventures.Length == 0)
{
    Console.WriteLine("No CLAB adventures found in the Content directory.");
    return;
}

string selectedAdventure;

if (args.Length > 0)
{
    selectedAdventure = args[0];

    if (!selectedAdventure.EndsWith(".clab", StringComparison.OrdinalIgnoreCase))
        selectedAdventure += ".clab";

    var selectedPath = Path.Combine(contentDirectory, selectedAdventure);

    if (!File.Exists(selectedPath))
    {
        Console.WriteLine($"Adventure '{selectedAdventure}' not found.");
        return;
    }
}
else
{
    Console.WriteLine("Welcome to Collaborative Labyrinths!");
    Console.WriteLine();
    Console.WriteLine("Available adventures:");
    Console.WriteLine();

    for (var i = 0; i < adventures.Length; i++)
        Console.WriteLine($"{i + 1}. {Path.GetFileName(adventures[i])}");

    Console.WriteLine();

    while (true)
    {
        Console.Write($"Select an adventure (1-{adventures.Length}): ");
        var input = Console.ReadLine();
        if (int.TryParse(input, out var selection) && selection >= 1 && selection <= adventures.Length)
        {
            selectedAdventure = Path.GetFileName(adventures[selection - 1]);
            break;
        }
        Console.WriteLine("Invalid selection. Please try again.");
    }
}

new ExplorationGame(selectedAdventure).Run();