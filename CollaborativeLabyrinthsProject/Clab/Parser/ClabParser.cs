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
                    new DisplayTextInstruction(line));
            }

            if (inExit)
            {
                exitInstructions.Add(
                    new DisplayTextInstruction(line));
            }
        }

        return new FloorConfiguration(
            new BlockDefinition(entryInstructions),
            [],
            new BlockDefinition(exitInstructions));
    }
}