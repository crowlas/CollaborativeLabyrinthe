namespace CollaborativeLabyrinthsProject.Engine;

public sealed class ExplorationTextGenerator
{
    private static readonly string[] Texts =
    [
        "You are standing in a narrow corridor.",
        "You are standing in a damp corridor.",
        "You are standing in a silent corridor.",
        "You are standing at a crossroads."
    ];

    public string Generate(Position position)
    {
        return Texts[
            Math.Abs(position.GetHashCode())
            % Texts.Length];
    }
}