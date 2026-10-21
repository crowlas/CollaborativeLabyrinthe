using CollaborativeLabyrinthsProject.Clab.Model;
using CollaborativeLabyrinthsProject.Clab.Model.Instructions;

namespace CollaborativeLabyrinthsProject.Clab.Parser;

public sealed class ClabParser
{
    public FloorConfiguration Parse(string source)
    {
        var lines = source.Split(
            Environment.NewLine,
            StringSplitOptions.None);

        var entryInstructions = new List<IInstruction>();
        var exitInstructions = new List<IInstruction>();

        bool inEntry = false;
        bool inExit = false;

        foreach (var rawLine in lines)
        {
            var line = rawLine.Trim();

            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            if (line == "ENTRY")
            {
                inEntry = true;
                inExit = false;
                continue;
            }

            if (line == "EXIT")
            {
                inEntry = false;
                inExit = true;
                continue;
            }

            if (inEntry)
            {
                entryInstructions.Add(
                    ParseInstruction(line));
            }

            if (inExit)
            {
                exitInstructions.Add(
                    ParseInstruction(line));
            }
        }

        return new FloorConfiguration(
            new BlockDefinition(entryInstructions),
            [],
            new BlockDefinition(exitInstructions));
    }

    private static IInstruction ParseInstruction(
    string line)
    {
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
}