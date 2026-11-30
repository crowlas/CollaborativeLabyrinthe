using CollaborativeLabyrinthsProject.Clab.Language;
using CollaborativeLabyrinthsProject.Clab.Model.Instructions;

namespace CollaborativeLabyrinthsProject.Clab.Parser;

internal static class WhileParser
{
    public static WhileInstruction ParseWhileInstruction(ParserContext context)
    {
        var line = context.CurrentLine;
        var conditionText = line.Replace(ClabKeywords.While, string.Empty);
        var condition = ConditionParser.Parse(conditionText);
        context.Next();
        var instructions = InstructionBlockParser.ParseUntil(context, IsWhileBoundary);
        if (!context.EndOfFile && context.CurrentLine == ClabKeywords.EndWhile) context.Next();
        return new WhileInstruction(condition, instructions);
    }

    private static bool IsWhileBoundary(ParserContext context)
    {
        return context.CurrentLine == ClabKeywords.EndWhile;
    }
}