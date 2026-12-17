namespace CollaborativeLabyrinthsProject.Game;

public sealed class AdventureSelector
{
    private readonly string _contentDirectory;

    private readonly TextReader _input;
    private readonly TextWriter _output;

    public AdventureSelector(string contentDirectory, TextReader? input = null, TextWriter? output = null)
    {
        _contentDirectory = contentDirectory;
        _input = input ?? Console.In;
        _output = output ?? Console.Out;
    }

    public string? Select(string[] args)
    {
        if (!Directory.Exists(_contentDirectory))
        {
            Console.WriteLine("Content directory not found.");
            return null;
        }
        var adventures = Directory.GetFiles(_contentDirectory, "*.clab")
            .OrderBy(Path.GetFileName).ToArray();
        if (adventures.Length == 0)
        {
            Console.WriteLine("No CLAB adventures found.");
            return null;
        }
        if (args.Length > 0) return SelectFromArgument(args[0]);
        return SelectInteractively(adventures);
    }

    private string? SelectFromArgument(string argument)
    {
        var filename = argument.EndsWith(".clab", StringComparison.OrdinalIgnoreCase)
            ? argument : argument + ".clab";
        var path = Path.Combine(_contentDirectory, filename);
        if (File.Exists(path)) return filename;
        Console.WriteLine($"Adventure '{filename}' not found.");
        return null;
    }

    private string? SelectInteractively(string[] adventures)
    {
        _output.WriteLine("Welcome to Collaborative Labyrinths!");
        _output.WriteLine();
        _output.WriteLine("Available adventures:");
        _output.WriteLine();
        for (var i = 0; i < adventures.Length; i++)
            _output.WriteLine($"{i + 1}. {Path.GetFileName(adventures[i])}");

        _output.WriteLine();
        while (true)
        {
            _output.Write($"Select an adventure (1-{adventures.Length}): ");
            var input = _input.ReadLine();
            if (input is null) return null;
            if (int.TryParse(input, out var selection) && selection >= 1 && selection <= adventures.Length)
                return Path.GetFileName(adventures[selection - 1]);
            _output.WriteLine("Invalid selection. Please try again.");
        }
    }

}
