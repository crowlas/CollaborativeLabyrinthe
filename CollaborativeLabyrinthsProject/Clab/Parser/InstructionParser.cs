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

        if (line.StartsWith(ClabKeywords.teleport))
        {
            var parts = line.Split(" : ", 2, StringSplitOptions.None);
            var destination = parts[0].Replace(ClabKeywords.teleport, "");
            var message = parts.Length > 1 ? parts[1] : null;
            return new TeleportInstruction(destination, message);
        }

        if (line.Contains(" += "))
        {
            var parts = line.Split(" += ");
            return new NumericDeltaInstruction(parts[0], int.Parse(parts[1]));
        }

        if (line.Contains(" -= "))
        {
            var parts = line.Split(" -= ");
            return new NumericDeltaInstruction(parts[0], -int.Parse(parts[1]));
        }

        if (line.Contains(" = "))
        {
            var parts = line.Split(" = ");

            if (bool.TryParse(parts[1], out var boolValue))
            {
                return new FlagAssignmentInstruction(parts[0], boolValue);
            }

            if (int.TryParse(parts[1], out var intValue))
            {
                return new NumericAssignmentInstruction(parts[0], intValue);
            }
        }
        return new DisplayTextInstruction(line);
    }
}