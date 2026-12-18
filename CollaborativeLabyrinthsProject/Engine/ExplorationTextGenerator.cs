namespace CollaborativeLabyrinthsProject.Engine;

public sealed class ExplorationTextGenerator
{
    private readonly Clab.Model.TextConfiguration _text;

    public ExplorationTextGenerator(
        Clab.Model.TextConfiguration? text = null)
    {
        _text = text ?? new Clab.Model.TextConfiguration();
    }

    public string Generate(string? lastCommand, int travelledTiles)
    {
        if (string.IsNullOrWhiteSpace(lastCommand)) return string.Empty;
        if (travelledTiles == 0)
            return _text.Get("CANNOT_MOVE", "You cannot go that way.");

        return lastCommand switch
        {
            "n" => _text.Get("NORTH", "You have walked to the north."),
            "s" => _text.Get("SOUTH", "You have walked to the south."),
            "e" => _text.Get("EAST", "You have walked to the east."),
            "w" => _text.Get("WEST", "You have walked to the west."),

            _ => string.Empty
        };
    }

}
