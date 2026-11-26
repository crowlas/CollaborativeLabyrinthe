using CollaborativeLabyrinthsProject.Clab.Language;
using CollaborativeLabyrinthsProject.Clab.Model;
using CollaborativeLabyrinthsProject.Clab.Model.Instructions;

internal static class EventParser
{
    public static void AddMissingDefaults(List<EventDefinition> events)
    {
        if (!events.Any(e => e.Number == EventNumbers.Entry))
        {
            events.Add(new EventDefinition(EventNumbers.Entry,
                [new DisplayTextInstruction(ClabDefaultsTexts.EntryText)]));
        }

        if (!events.Any(e => e.Number == EventNumbers.Exit))
        {
            events.Add(new EventDefinition(EventNumbers.Exit,
                [new DisplayTextInstruction(ClabDefaultsTexts.ExitText)]));
        }
    }

    public static bool IsEventBlock(string line)
    {
        return ClabSyntax.IsEntry(line) || ClabSyntax.IsExit(line) || ClabSyntax.IsEvent(line);
    }

    public static int ParseEventNumber(string line)
    {
        return line switch
        {
            ClabKeywords.Entry => EventNumbers.Entry,
            ClabKeywords.Exit => EventNumbers.Exit,
            _ => int.Parse(line.Replace(ClabKeywords.Event, string.Empty))
        };
    }
}