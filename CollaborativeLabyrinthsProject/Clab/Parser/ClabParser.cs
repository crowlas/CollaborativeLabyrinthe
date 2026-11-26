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
        var globals = CompileBlock(raw.Globals, imports);
        var events = raw.Events.Select(e => (EventDefinition)
            CompileBlock(e, imports)).ToList();
        return new FloorConfiguration(globals, events);
    }

    private static RawFloorDefinition ParseRaw(string source)
    {
        var globals = new List<IInstruction>();
        var context = new ParserContext(source.Split(
            Environment.NewLine, StringSplitOptions.None));
        var events = new List<EventDefinition>();

        while (!context.EndOfFile)
        {
            var line = context.CurrentLine;

            if (string.IsNullOrWhiteSpace(line))
            {
                context.Next();
                continue;
            }

            if (EventParser.IsEventBlock(line))
            {
                var eventNumber = EventParser.ParseEventNumber(line);
                context.Next();
                events.Add(new EventDefinition(eventNumber, InstructionBlockParser.Parse(context)));
                continue;
            }

            globals.Add(InstructionParser.Parse(line));
            context.Next();
        }
        EventParser.AddMissingDefaults(events);
        return new RawFloorDefinition(new BlockDefinition(globals), events);
    }

    private static Dictionary<string, IReadOnlyList<IInstruction>> BuildImports(BlockDefinition globals)
    {
        return globals.Instructions.OfType<ImportInstruction>()
            .ToDictionary(import => Path.GetFileNameWithoutExtension(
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