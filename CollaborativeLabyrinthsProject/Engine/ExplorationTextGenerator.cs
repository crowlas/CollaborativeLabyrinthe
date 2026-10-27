namespace CollaborativeLabyrinthsProject.Engine;

public sealed class ExplorationTextGenerator
{
    public string Generate(string? lastCommand, int travelledTiles)
    {
        return lastCommand switch
        {
            "n" => BuildTravelMessage("north", travelledTiles),
            "s" => BuildTravelMessage("south", travelledTiles),
            "e" => BuildTravelMessage("east", travelledTiles),
            "w" => BuildTravelMessage("west", travelledTiles),

            "wall" => "You cannot go that way.",

            _ => string.Empty
        };
    }

    private static string BuildTravelMessage(string direction, int travelledTiles)
    {
        return travelledTiles <= 1
            ? $"You travelled {direction}."
            : $"You travelled {direction} for {travelledTiles} tiles.";
    }
}