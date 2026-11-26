namespace CollaborativeLabyrinthsProject.Clab.Language;

public static class ClabDefaultsTexts
{
    public const string EntryText =
        "You are at your starting point.";

    public const string ExitText =
        "Congratulations. You reached the end successfully!";

    public const string Passages = "Passages:";

    public const string PressEnterToReturn = "Press ENTER to return.";

    public static string FirstVisit(int eventNumber)
    {
        return $"You found a mark left by a previous adventurer. \"{eventNumber}\"";
    }

    public static string Revisit(int eventNumber)
    {
        return $"This place is marked with the number {eventNumber}.";
    }
}