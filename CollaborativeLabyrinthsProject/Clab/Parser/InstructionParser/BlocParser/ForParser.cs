using CollaborativeLabyrinthsProject.Clab.Language;
using CollaborativeLabyrinthsProject.Clab.Model.Instructions;

namespace CollaborativeLabyrinthsProject.Clab.Parser;

internal static class ForParser
{
    public static ForInstruction ParseForInstruction(ParserContext context)
    {
        var line = context.CurrentLine;
        var definition = line.Replace(ClabKeywords.For, string.Empty);
        var parts = definition.Split(" TO ", StringSplitOptions.None);
        var leftPart = parts[0];
        var endValue = int.Parse(parts[1]);
        var assignmentParts = leftPart.Split('=', 2, StringSplitOptions.None);
        var variableName = assignmentParts[0].Trim();
        var startValue = int.Parse(assignmentParts[1].Trim());
        context.Next();
        var instructions = InstructionBlockParser.ParseUntil(context, IsForBoundary);
        if (!context.EndOfFile && context.CurrentLine == ClabKeywords.EndFor) context.Next();
        return new ForInstruction(variableName, startValue, endValue, instructions);
    }

    private static bool IsForBoundary(ParserContext context)
    {
        return context.CurrentLine == ClabKeywords.EndFor;
    }
}