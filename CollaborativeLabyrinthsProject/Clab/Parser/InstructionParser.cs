using CollaborativeLabyrinthsProject.Clab.Language;
using CollaborativeLabyrinthsProject.Clab.Model.Instructions;

namespace CollaborativeLabyrinthsProject.Clab.Parser;

internal static class InstructionParser
{
    public static IInstruction Parse(string line)
    {
        if (line == ClabKeywords.ForbidMove)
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
}