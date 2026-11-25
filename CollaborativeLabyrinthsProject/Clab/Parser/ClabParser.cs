using CollaborativeLabyrinthsProject.Clab.Language;
using CollaborativeLabyrinthsProject.Clab.Model;
using CollaborativeLabyrinthsProject.Clab.Model.Instructions;
using CollaborativeLabyrinthsProject.Clab.Compiler;


namespace CollaborativeLabyrinthsProject.Clab.Parser;

public sealed class ClabParser
{
    public FloorConfiguration Parse(string source)
    {
        List<IInstruction> globalInstructions = [];

        var context = new ParserContext(source.Split(
            Environment.NewLine, StringSplitOptions.None));

        List<IInstruction>? entryInstructions = null;
        List<IInstruction>? exitInstructions = null;
        var events = new List<EventDefinition>();

        while (!context.EndOfFile)
        {
            var line = context.CurrentLine;

            if (string.IsNullOrWhiteSpace(line))
            {
                context.Next();
                continue;
            }

            if (ClabSyntax.IsEntry(line))
            {
                context.Next();
                entryInstructions = InstructionBlockParser.Parse(context).ToList();
                continue;
            }

            if (ClabSyntax.IsEvent(line))
            {
                events.Add(ParseEvent(context));
                continue;
            }

            if (ClabSyntax.IsExit(line))
            {
                context.Next();
                exitInstructions = InstructionBlockParser.Parse(context).ToList();
                continue;
            }

            globalInstructions.Add(InstructionParser.Parse(line));
            context.Next();
        }

        exitInstructions ??= [new DisplayTextInstruction(ClabDefaults.ExitText)];
        entryInstructions ??= [new DisplayTextInstruction(ClabDefaults.EntryText)];

        var imports = BuildImports(globalInstructions);

        var entry = CompileBlock(new BlockDefinition(entryInstructions), imports);
        var exit = CompileBlock(new BlockDefinition(exitInstructions), imports);
        events = events.Select(e => (EventDefinition)CompileBlock(e, imports)).ToList();

        var globals = CompileBlock(new BlockDefinition(globalInstructions), imports);
        return new FloorConfiguration(globals, entry, events, exit);
    }

    private static EventDefinition ParseEvent(ParserContext context)
    {
        var eventNumber = int.Parse(context.CurrentLine.Replace(ClabKeywords.Event, string.Empty));
        context.Next();
        var instructions = InstructionBlockParser.Parse(context).ToList();
        return new EventDefinition(eventNumber, instructions);
    }

    private static Dictionary<string, IReadOnlyList<IInstruction>> BuildImports(
        IReadOnlyList<IInstruction> globalInstructions)
    {
        return globalInstructions.OfType<ImportInstruction>().ToDictionary(
            import => Path.GetFileNameWithoutExtension(
                import.FileName), LoadImportedInstructions);
    }

    private static IReadOnlyList<IInstruction> LoadImportedInstructions(ImportInstruction import)
    {
        var source = File.ReadAllText(Path.Combine("Content", import.FileName));
        return new ClabInstructionFileParser().Parse(source);
    }

    private static BlockDefinition CompileBlock(BlockDefinition block,
        IReadOnlyDictionary<string, IReadOnlyList<IInstruction>> imports)
    {
        var instructions = new ControlFlowCompiler().Compile(
            new ImportResolver(imports).Resolve(block.Instructions)).ToList();

        return block switch
        {
            EventDefinition e => new EventDefinition(e.Number, instructions),

            _ => new BlockDefinition(instructions)
        };
    }

}