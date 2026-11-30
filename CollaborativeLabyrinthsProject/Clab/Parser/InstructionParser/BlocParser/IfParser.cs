using CollaborativeLabyrinthsProject.Clab.Language;
using CollaborativeLabyrinthsProject.Clab.Model.Instructions;

namespace CollaborativeLabyrinthsProject.Clab.Parser;

internal static class IfParser
{
    public static IfInstruction ParseIfInstruction(ParserContext context)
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
        return InstructionBlockParser.ParseUntil(context, IsIfBoundary);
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
            || context.CurrentLine == ClabKeywords.EndIf;
    }
}