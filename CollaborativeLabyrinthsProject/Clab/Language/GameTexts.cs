namespace CollaborativeLabyrinthsProject.Game;

internal static class GameTexts
{
    public const string Passages = "Passages:";

    public const string PressEnterToReturn = "Press ENTER to return.";

    public static string FirstVisit(int eventNumber)
    {
        return
            $"You found a mark left by a previous adventurer. \"{eventNumber}\"";
    }

    public static string Revisit(int eventNumber)
    {
        return
            $"This place is marked with the number {eventNumber}.";
    }
}