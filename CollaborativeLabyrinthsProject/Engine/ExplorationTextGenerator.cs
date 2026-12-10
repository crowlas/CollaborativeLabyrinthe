namespace CollaborativeLabyrinthsProject.Engine;

public sealed class ExplorationTextGenerator
{
    public string Generate(string? lastCommand, int travelledTiles)
    {
        if (string.IsNullOrWhiteSpace(lastCommand)) return string.Empty;
        if (travelledTiles == 0) return "You cannot go that way.";

        return lastCommand switch
        {
            "n" => "You have walked to the north.",
            "s" => "You have walked to the south.",
            "e" => "You have walked to the east.",
            "w" => "You have walked to the west.",

            _ => string.Empty
        };
    }

}
