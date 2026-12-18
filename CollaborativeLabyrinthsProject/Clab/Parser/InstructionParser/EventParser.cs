using CollaborativeLabyrinthsProject.Clab.Language;
using CollaborativeLabyrinthsProject.Clab.Model;
using CollaborativeLabyrinthsProject.Clab.Model.Instructions;

/// <summary>
/// Parses CLAB event blocks.
///
/// A CLAB file exposes three event types:
/// - ENTRY
/// - EVENT n
/// - EXIT
///
/// Internally they are all represented as <see cref="EventDefinition"/>
/// instances. ENTRY and EXIT are translated to the special event
/// numbers defined in <see cref="EventNumbers"/>.
///
/// This class centralizes all event-related parsing logic so that
/// <see cref="ClabParser"/> only has to distinguish between:
/// - global instructions
/// - event blocks
/// </summary>
internal static class EventParser
{
    /// <summary>
    /// Ensures that ENTRY and EXIT events always exist.
    ///
    /// When a CLAB file does not explicitly define one of these blocks,
    /// a default implementation is injected using the default texts
    /// from <see cref="ClabDefaults"/>.
    /// </summary>
    public static void AddMissingDefaults(
        List<EventDefinition> events, TextConfiguration text)
    {
        if (!events.Any(e => e.Number == EventNumbers.Entry))
        {
            events.Add(new EventDefinition(EventNumbers.Entry,
                [new DisplayTextInstruction(text.Get("ENTRY", ClabDefaultsTexts.EntryText))]));
        }

        if (!events.Any(e => e.Number == EventNumbers.Exit))
        {
            events.Add(new EventDefinition(EventNumbers.Exit,
                [new DisplayTextInstruction(text.Get("EXIT", ClabDefaultsTexts.ExitText))]));
        }
    }

    /// <summary>
    /// Determines whether the current line starts an event block.
    ///
    /// Supported syntaxes:
    /// ENTRY
    /// EVENT n
    /// EXIT
    /// </summary>
    public static bool IsEventBlock(string line)
    {
        return ClabSyntax.IsEntry(line) || ClabSyntax.IsExit(line) || ClabSyntax.IsEvent(line)
            || ClabSyntax.IsOnMove(line) || ClabSyntax.IsOnTurnStart(line);
    }

    /// <summary>
    /// Converts a CLAB event declaration into its internal event number.
    ///
    /// ENTRY becomes EventNumbers.Entry.
    /// EXIT becomes EventNumbers.Exit.
    /// EVENT n becomes n.
    /// </summary>
    public static int ParseEventNumber(string line)
    {
        return line switch
        {
            ClabKeywords.Entry => EventNumbers.Entry,
            ClabKeywords.Exit => EventNumbers.Exit,
            ClabKeywords.OnMove => EventNumbers.OnMove,
            ClabKeywords.OnTurnStart => EventNumbers.OnTurnStart,
            _ => int.Parse(line.Replace(ClabKeywords.Event, string.Empty))
        };
    }
}