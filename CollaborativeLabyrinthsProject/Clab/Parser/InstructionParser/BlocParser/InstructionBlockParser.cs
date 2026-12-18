using CollaborativeLabyrinthsProject.Clab.Language;
using CollaborativeLabyrinthsProject.Clab.Model.Instructions;
using CollaborativeLabyrinthsProject.Clab.Parser;

internal static class InstructionBlockParser
{
    public static IReadOnlyList<IInstruction> Parse(ParserContext context)
    {
        return ParseUntil(context, c => IsBlockBoundary(c.CurrentLine));
    }

    public static List<IInstruction> ParseUntil(ParserContext context, Func<ParserContext, bool> stopCondition)
    {
        var instructions = new List<IInstruction>();
        while (!context.EndOfFile)
        {
            if (context.IsCurrentLineEmpty())
            {
                context.Next();
                continue;
            }
            if (stopCondition(context)) break;
            instructions.Add(ParseInstruction(context));
        }
        return instructions;
    }

    private static IInstruction ParseInstruction(ParserContext context)
    {
        var line = context.CurrentLine;
        if (ClabSyntax.IsIf(line)) return IfParser.ParseIfInstruction(context);
        if (ClabSyntax.IsWhile(line)) return WhileParser.ParseWhileInstruction(context);
        if (ClabSyntax.IsFor(line)) return ForParser.ParseForInstruction(context);
        context.Next();
        return InstructionParser.Parse(line);
    }

    private static bool IsBlockBoundary(string current)
    {
        return ClabSyntax.IsEntry(current) || ClabSyntax.IsExit(current) || ClabSyntax.IsEvent(current)
            || ClabSyntax.IsOnMove(current) || ClabSyntax.IsOnTurnStart(current)
            || ClabSyntax.IsText(current);
    }
}