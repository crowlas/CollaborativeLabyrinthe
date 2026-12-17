using CollaborativeLabyrinthsProject.Clab.Language;
using CollaborativeLabyrinthsProject.Clab.Model.Instructions;

namespace CollaborativeLabyrinthsProject.Clab.Parser;

internal static class InstructionParser
{
    public static IInstruction Parse(string line)
    {
        if (line == ClabKeywords.ForbidMove) return new ForbidMoveInstruction();
        if (line == ClabKeywords.EndExploration) return new EndExplorationInstruction();

        if (line.StartsWith("//") || line.StartsWith("#")) return new CommentInstruction(line);

        var importInstruction = ParseImport(line);
        if (importInstruction is not null) return importInstruction;

        var callInstruction = ParseCall(line);
        if (callInstruction is not null) return callInstruction;

        var askPlayerInput = ParseAskPlayerInput(line);
        if (askPlayerInput is not null) return askPlayerInput;

        var teleport = ParseTeleport(line);
        if (teleport is not null) return teleport;

        var delta = ParseNumericDelta(line);
        if (delta is not null) return delta;

        var assignment = ParseAssignment(line);
        if (assignment is not null) return assignment;

        var gotoInstruction = ParseGoto(line);
        if (gotoInstruction is not null) return gotoInstruction;

        var label = ParseLabel(line);
        if (label is not null) return label;

        return new DisplayTextInstruction(line);
    }

    private static ImportInstruction? ParseImport(string line)
    {
        if (!line.StartsWith(ClabKeywords.Import)) return null;
        var fileName = line.Replace(ClabKeywords.Import, string.Empty);
        return new ImportInstruction(fileName);
    }

    private static CallInstruction? ParseCall(string line)
    {
        if (!line.StartsWith(ClabKeywords.Call)) return null;
        var methodName = line.Replace(ClabKeywords.Call, string.Empty);
        return new CallInstruction(methodName);
    }

    private static LabelInstruction? ParseLabel(string line)
    {
        if (!line.StartsWith(ClabKeywords.Label)) return null;
        var label = line.Replace(ClabKeywords.Label, string.Empty);
        return new LabelInstruction(label);
    }

    private static TeleportInstruction? ParseTeleport(string line)
    {
        if (!line.StartsWith(ClabKeywords.Teleport)) return null;
        var destination = line.Replace(ClabKeywords.Teleport, string.Empty);
        return new TeleportInstruction(destination);
    }

    private static GotoInstruction? ParseGoto(string line)
    {
        if (!line.StartsWith(ClabKeywords.Goto)) return null;
        var target = line.Replace(ClabKeywords.Goto, string.Empty);
        return new GotoInstruction(target);
    }

    private static NumericDeltaInstruction? ParseNumericDelta(string line)
    {
        if (TrySplit(line, ClabOperators.Increment, out var flag, out var value))
            return new NumericDeltaInstruction(flag, int.Parse(value));

        if (TrySplit(line, ClabOperators.Decrement, out flag, out value))
            return new NumericDeltaInstruction(flag, -int.Parse(value));

        return null;
    }

    private static IInstruction? ParseAssignment(string line)
    {
        if (!TrySplit(line, ClabOperators.Assign, out var flag, out var value)) return null;

        if (bool.TryParse(value, out var boolValue))
            return new FlagAssignmentInstruction(flag, boolValue);

        if (int.TryParse(value, out var intValue))
            return new NumericAssignmentInstruction(flag, intValue);

        return new TextAssignmentInstruction(flag, value);
    }

    private static bool TrySplit(string text, string separator, out string left, out string right)
    {
        if (!text.Contains(separator))
        {
            left = string.Empty;
            right = string.Empty;
            return false;
        }

        var parts = text.Split(separator, 2, StringSplitOptions.None);
        left = parts[0];
        right = parts[1];
        return true;
    }

    private static AskPlayerInputInstruction? ParseAskPlayerInput(string line)
    {
        if (!line.StartsWith(ClabKeywords.AskPlayerInput)) return null;
        var variableName = line.Replace(ClabKeywords.AskPlayerInput, string.Empty);
        return new AskPlayerInputInstruction(variableName);
    }
}