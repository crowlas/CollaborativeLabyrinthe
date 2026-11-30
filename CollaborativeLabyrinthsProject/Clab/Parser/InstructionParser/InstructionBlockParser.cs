using CollaborativeLabyrinthsProject.Clab.Language;
using CollaborativeLabyrinthsProject.Clab.Model.Instructions;
using CollaborativeLabyrinthsProject.Clab.Parser;

internal static class InstructionBlockParser
{
    public static IReadOnlyList<IInstruction> Parse(ParserContext context)
    {
        return ParseUntil(context, c => IsBlockBoundary(c.CurrentLine));
    }

    private static List<IInstruction> ParseUntil(ParserContext context, Func<ParserContext, bool> stopCondition)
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
        if (ClabSyntax.IsIf(line)) return ParseIfInstruction(context);
        if (ClabSyntax.IsWhile(line)) return ParseWhileInstruction(context);
        context.Next();
        return InstructionParser.Parse(line);
    }

    private static WhileInstruction ParseWhileInstruction(ParserContext context)
    {
        var line = context.CurrentLine;
        var conditionText = line.Replace(ClabKeywords.While, string.Empty);
        var condition = ConditionParser.Parse(conditionText);
        context.Next();
        var instructions = ParseWhileBody(context);
        if (!context.EndOfFile && context.CurrentLine == ClabKeywords.EndWhile) context.Next();
        return new WhileInstruction(condition, instructions);
    }

    private static List<IInstruction> ParseWhileBody(ParserContext context)
    {
        return ParseUntil(context, IsWhileBoundary);
    }

    private static bool IsWhileBoundary(ParserContext context)
    {
        return context.CurrentLine == ClabKeywords.EndWhile;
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
        return ParseUntil(context, IsIfBoundary);
    }

    private static List<IInstruction> ParseElseBranchIfPresent(ParserContext context)
    {
        // Is there an ELSE bloc ?
        if (context.EndOfFile) return [];

        if (context.CurrentLine == ClabKeywords.EndIf)
        {
            context.Next();
            return [];
        }

        if (context.CurrentLine != ClabKeywords.Else) return [];

        // ELSE bloc
        context.Next();
        var instructions = ParseIfBranch(context);
        if (!context.EndOfFile && context.CurrentLine == ClabKeywords.EndIf) context.Next();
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