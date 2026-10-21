using CollaborativeLabyrinthsProject.Clab.Model;
using CollaborativeLabyrinthsProject.Clab.Model.Conditions;
using CollaborativeLabyrinthsProject.Clab.Model.Instructions;

namespace CollaborativeLabyrinthsProject.Clab.Parser;

public sealed class ClabParser
{
    public FloorConfiguration Parse(string source)
    {
        var context = new ParserContext(
            source.Split(Environment.NewLine, StringSplitOptions.None));

        var entryInstructions = new List<IInstruction>();
        var exitInstructions = new List<IInstruction>();
        var events = new List<EventDefinition>();

        while (!context.EndOfFile)
        {
            var line = context.CurrentLine;

            if (string.IsNullOrWhiteSpace(line))
            {
                context.Next();
                continue;
            }

            if (IsEntry(line))
            {
                context.Next();
                entryInstructions.AddRange(ParseBlock(context));
                continue;
            }

            if (IsEvent(line))
            {
                events.Add(ParseEvent(context));
                continue;
            }

            if (IsExit(line))
            {
                context.Next();
                exitInstructions.AddRange(ParseBlock(context));
                continue;
            }

            context.Next();
        }

        return new FloorConfiguration(
            new BlockDefinition(entryInstructions), events,
            new BlockDefinition(exitInstructions));
    }

    private static List<IInstruction> ParseBlock(ParserContext context)
    {
        var instructions = new List<IInstruction>();

        while (!context.EndOfFile)
        {
            var line = context.CurrentLine;

            if (string.IsNullOrWhiteSpace(line))
            {
                context.Next();
                continue;
            }

            if (IsEntry(line) || IsExit(line) || IsEvent(line))
            {
                break;
            }

            instructions.Add(
    ParseInstruction(
        context));

            context.Next();
        }

        return instructions;
    }

    private static EventDefinition ParseEvent(
        ParserContext context)
    {
        var line = context.CurrentLine;
        var eventNumber = int.Parse(line.Replace("EVENT ", ""));

        context.Next();

        var instructions = ParseBlock(context);
        return new EventDefinition(eventNumber, instructions);
    }

    private static IInstruction ParseInstruction(
    ParserContext context)
    {
        var line = context.CurrentLine;

        if (line.StartsWith("IF "))
        {
            return ParseIfInstruction(context);
        }

        context.Next();

        if (line == "FORBID_MOVE")
        {
            return new ForbidMoveInstruction();
        }

        if (line.Contains(" = "))
        {
            var parts = line.Split(" = ");

            return new FlagAssignmentInstruction(
                parts[0],
                bool.Parse(parts[1]));
        }

        return new DisplayTextInstruction(line);
    }

    private static IfInstruction ParseIfInstruction(
    ParserContext context)
    {
        var line = context.CurrentLine;

        var conditionText =
            line.Replace("IF ", "");

        var condition =
            ParseCondition(conditionText);

        context.Next();

        var trueInstructions =
            new List<IInstruction>();

        while (!context.EndOfFile)
        {
            var current =
                context.CurrentLine;

            if (string.IsNullOrWhiteSpace(current))
            {
                context.Next();
                continue;
            }

            if (current == "ELSE")
            {
                context.Next();
                break;
            }

            if (IsEntry(current)
                || IsExit(current)
                || IsEvent(current))
            {
                break;
            }

            trueInstructions.Add(
                ParseInstruction(context));
        }

        var falseInstructions =
            new List<IInstruction>();

        while (!context.EndOfFile)
        {
            var current =
                context.CurrentLine;

            if (string.IsNullOrWhiteSpace(current))
            {
                context.Next();
                continue;
            }

            if (IsEntry(current)
                || IsExit(current)
                || IsEvent(current))
            {
                break;
            }

            falseInstructions.Add(
                ParseInstruction(context));
        }

        return new IfInstruction(
            condition,
            trueInstructions,
            falseInstructions);
    }

    private static ICondition ParseCondition(string text)
    {
        text = text.Trim();

        if (text.StartsWith("NOT "))
        {
            return new NotCondition(new FlagCondition(text.Replace("NOT ", "")));
        }

        return new FlagCondition(text);
    }

    private static bool IsEntry(string line)
    {
        return line == "ENTRY";
    }

    private static bool IsExit(string line)
    {
        return line == "EXIT";
    }

    private static bool IsEvent(string line)
    {
        return line.StartsWith("EVENT ");
    }
}
