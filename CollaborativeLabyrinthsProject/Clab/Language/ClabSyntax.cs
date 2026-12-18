namespace CollaborativeLabyrinthsProject.Clab.Language;

public static class ClabSyntax
{
    public static bool IsText(string line)
    {
        return line == ClabKeywords.Text;
    }

    public static bool IsEntry(string line)
    {
        return line == ClabKeywords.Entry;
    }

    public static bool IsExit(string line)
    {
        return line == ClabKeywords.Exit;
    }

    public static bool IsOnMove(string line)
    {
        return line == ClabKeywords.OnMove;
    }

    public static bool IsOnTurnStart(string line)
    {
        return line == ClabKeywords.OnTurnStart;
    }

    public static bool IsEvent(string line)
    {
        return line.StartsWith(ClabKeywords.Event);
    }

    public static bool IsIf(string line)
    {
        return line.StartsWith(ClabKeywords.If);
    }

    public static bool IsWhile(string line)
    {
        return line.StartsWith(ClabKeywords.While);
    }

    public static bool IsFor(string line)
    {
        return line.StartsWith(ClabKeywords.For);
    }
}