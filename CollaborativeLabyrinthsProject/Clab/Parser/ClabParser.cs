using CollaborativeLabyrinthsProject.Clab.Language;
using CollaborativeLabyrinthsProject.Clab.Model;
using CollaborativeLabyrinthsProject.Clab.Model.Instructions;
using CollaborativeLabyrinthsProject.Clab.Compiler;


namespace CollaborativeLabyrinthsProject.Clab.Parser;

public sealed class ClabParser
{
    public FloorConfiguration Parse(string source)
    {
        var context = new ParserContext(source.Split(
            Environment.NewLine, StringSplitOptions.None));

        List<IInstruction>? entryInstructions = null;
        List<IInstruction>? exitInstructions = null;
        var events = new List<EventDefinition>();

        while (!context.EndOfFile)
        {
            var line = context.CurrentLine;

            if (string.IsNullOrWhiteSpace(line))
            {
                context.Next();
                continue;
            }

            if (ClabSyntax.IsEntry(line))
            {
                context.Next();
                entryInstructions = ParseBlock(context);
                continue;
            }

            if (ClabSyntax.IsEvent(line))
            {
                events.Add(ParseEvent(context));
                continue;
            }

            if (ClabSyntax.IsExit(line))
            {
                context.Next();
                exitInstructions = ParseBlock(context);
                continue;
            }

            context.Next();
        }

        exitInstructions ??=
        [new DisplayTextInstruction(ClabDefaults.ExitText)];

        entryInstructions ??=
        [new DisplayTextInstruction(ClabDefaults.EntryText)];

        return new FloorConfiguration(
            new BlockDefinition(entryInstructions),
            events,
            new BlockDefinition(exitInstructions));
    }

    private static List<IInstruction> ParseBlock(ParserContext context)
    {
        var instructions = new List<IInstruction>();
        while (!context.EndOfFile)
        {
            if (string.IsNullOrWhiteSpace(context.CurrentLine))
            {
                context.Next();
                continue;
            }

            if (IsBlockBoundary(context.CurrentLine)) break;
            instructions.Add(ParseInstruction(context));
        }

        return new ControlFlowCompiler().Compile(instructions).ToList();
    }

    private static EventDefinition ParseEvent(ParserContext context)
    {
        var eventNumber = int.Parse(context.CurrentLine
            .Replace(ClabKeywords.Event, ""));

        context.Next();

        var instructions = ParseBlock(context);
        return new EventDefinition(eventNumber, instructions);
    }

    private static IInstruction ParseInstruction(ParserContext context)
    {
        var line = context.CurrentLine;
        if (ClabSyntax.IsIf(line)) return ParseIfInstruction(context);

        context.Next();

        return InstructionParser.Parse(line);
    }

    private static IfInstruction ParseIfInstruction(ParserContext context)
    {
        var line = context.CurrentLine;

        var conditionText = line.Replace(ClabKeywords.If, "");
        var condition = ConditionParser.Parse(conditionText);

        context.Next();

        var trueInstructions = ParseIfBranch(context);
        var falseInstructions = ParseElseBranchIfPresent(context);

        return new IfInstruction(condition, trueInstructions, falseInstructions);
    }

    private static List<IInstruction> ParseIfBranch(ParserContext context)
    {
        var instructions = new List<IInstruction>();
        while (!context.EndOfFile)
        {
            if (context.IsCurrentLineEmpty())
            {
                context.Next();
                continue;
            }
            if (IsIfBoundary(context)) break;
            instructions.Add(ParseInstruction(context));
        }
        return instructions;
    }

    private static List<IInstruction> ParseElseBranchIfPresent(ParserContext context)
    {
        // Is there an ELSE bloc ?
        if (context.EndOfFile) return [];

        if (context.CurrentLine == ClabKeywords.EndIf)
        {
            context.Next(); return [];
        }

        if (context.CurrentLine != ClabKeywords.Else) return [];

        // ELSE bloc
        context.Next();
        var instructions = ParseIfBranch(context);
        if (context.CurrentLine == ClabKeywords.EndIf) context.Next();
        return instructions;
    }

    private static bool IsIfBoundary(ParserContext context)
    {
        return context.CurrentLine == ClabKeywords.Else
            || context.CurrentLine == ClabKeywords.EndIf
            || IsBlockBoundary(context.CurrentLine);
    }

    private static bool IsBlockBoundary(string current)
    {
        return ClabSyntax.IsEntry(current) || ClabSyntax.IsExit(current) || ClabSyntax.IsEvent(current);
    }
}