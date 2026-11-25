using CollaborativeLabyrinthsProject.Clab.Language;
using CollaborativeLabyrinthsProject.Clab.Model;
using CollaborativeLabyrinthsProject.Clab.Model.Instructions;
using CollaborativeLabyrinthsProject.Clab.Compiler;


namespace CollaborativeLabyrinthsProject.Clab.Parser;

public sealed class ClabParser
{

    public static FloorConfiguration Parse(string source)
    {
        var raw = ParseRaw(source);
        var imports = BuildImports(raw.Globals);
        return new FloorConfiguration(
            CompileBlock(raw.Globals, imports),
            CompileBlock(raw.Entry, imports),
            raw.Events.Select(e => (EventDefinition)CompileBlock(e, imports)).ToList(),
            CompileBlock(raw.Exit, imports));
    }

    private static RawFloorDefinition ParseRaw(string source)
    {
        var globals = new List<IInstruction>();
        var context = new ParserContext(
            source.Split(Environment.NewLine, StringSplitOptions.None));

        BlockDefinition? entry = null;
        BlockDefinition? exit = null;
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
                entry = new BlockDefinition(InstructionBlockParser.Parse(context));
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
                exit = new BlockDefinition(InstructionBlockParser.Parse(context));
                continue;
            }

            globals.Add(InstructionParser.Parse(line));
            context.Next();
        }

        entry ??= new BlockDefinition(
            [new DisplayTextInstruction(ClabDefaults.EntryText)]);

        exit ??= new BlockDefinition(
            [new DisplayTextInstruction(ClabDefaults.ExitText)]);

        return new RawFloorDefinition(new BlockDefinition(globals), entry, events, exit);
    }

    private static Dictionary<string, IReadOnlyList<IInstruction>> BuildImports(BlockDefinition globals)
    {
        return globals.Instructions.OfType<ImportInstruction>()
            .ToDictionary(import => Path.GetFileNameWithoutExtension(
                import.FileName), LoadImportedInstructions);
    }

    private static EventDefinition ParseEvent(ParserContext context)
    {
        var eventNumber = int.Parse(context.CurrentLine.Replace(ClabKeywords.Event, string.Empty));
        context.Next();
        var instructions = InstructionBlockParser.Parse(context).ToList();
        return new EventDefinition(eventNumber, instructions);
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