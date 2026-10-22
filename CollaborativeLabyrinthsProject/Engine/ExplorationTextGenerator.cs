namespace CollaborativeLabyrinthsProject.Engine;

public sealed class ExplorationTextGenerator
{
    public string Generate(string? lastCommand)
    {
        return lastCommand switch
        {
            "n" => "You have walked to the north.",
            "s" => "You have walked to the south.",
            "e" => "You have walked to the east.",
            "w" => "You have walked to the west.",
            "wall" => "You didn't move.",
            _ => ""
        };
    }
}