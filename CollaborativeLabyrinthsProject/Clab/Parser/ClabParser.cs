using CollaborativeLabyrinthsProject.Clab.Model;
using CollaborativeLabyrinthsProject.Clab.Model.Instructions;
using CollaborativeLabyrinthsProject.Clab.Compiler;
using CollaborativeLabyrinthsProject.Clab.Language;


namespace CollaborativeLabyrinthsProject.Clab.Parser;

/// <summary>
/// Parses a CLAB floor definition.
///
/// The parser is responsible for transforming the source text into a
/// <see cref="FloorConfiguration"/> ready for execution.
///
/// Parsing is performed in several stages:
///
/// 1. Parse the raw file structure:
///    - global instructions
///    - events
///
/// 2. Load imported instruction libraries referenced by IMPORT
///    directives.
///
/// 3. Expand CALL instructions using the imported content.
///
/// 4. Compile high-level control flow instructions such as IF into
///    executable instructions (LABEL, GOTO, ConditionalGoto, ...).
///
/// The resulting floor configuration only contains executable
/// instructions and event definitions understood by the runtime.
/// </summary>
public sealed class ClabParser
{

    /// <summary>
    /// Parses and compiles a CLAB file.
    ///
    /// The returned configuration is fully processed:
    /// imports have been resolved and high-level control flow has been
    /// compiled into executable instructions.
    /// </summary>
    public static FloorConfiguration Parse(string source)
    {
        var raw = ParseRaw(source);
        var imports = BuildImports(raw.Globals);
        var globals = CompileBlock(raw.Globals, imports);
        var events = raw.Events.Select(e => (EventDefinition)
            CompileBlock(e, imports)).ToList();
        return new FloorConfiguration(globals, events, raw.Text);
    }

    /// <summary>
    /// Parses the source file without applying any compilation step.
    ///
    /// This phase only extracts:
    /// - global instructions
    /// - event definitions
    ///
    /// The returned model may still contain IMPORT, CALL and IF
    /// instructions which will be processed later by dedicated
    /// compilation stages.
    /// </summary>
    private static RawFloorDefinition ParseRaw(string source)
    {
        var globals = new List<IInstruction>();
        var context = new ParserContext(source.Split(
            Environment.NewLine, StringSplitOptions.None));
        var events = new List<EventDefinition>();
        var textValues = new Dictionary<string, string>();

        while (!context.EndOfFile)
        {
            var line = context.CurrentLine;

            if (string.IsNullOrWhiteSpace(line))
            {
                context.Next();
                continue;
            }

            if (ClabSyntax.IsText(line))
            {
                context.Next();
                while (!context.EndOfFile)
                {
                    var textLine = context.CurrentLine;
                    if (string.IsNullOrWhiteSpace(textLine))
                    {
                        context.Next();
                        continue;
                    }
                    if (ClabSyntax.IsEntry(textLine) || ClabSyntax.IsExit(textLine)
                        || ClabSyntax.IsEvent(textLine) || ClabSyntax.IsOnMove(textLine)
                        || ClabSyntax.IsOnTurnStart(textLine))
                        break;
                    ParseTextValue(textLine, textValues);
                    context.Next();
                }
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
        EventParser.AddMissingDefaults(events,
            new TextConfiguration(textValues));
        return new RawFloorDefinition(new BlockDefinition(globals),
            events, new TextConfiguration(textValues));
    }

    private static void ParseTextValue(
        string line, IDictionary<string, string> textValues)
    {
        var parts = line.Split('=', 2, StringSplitOptions.None);
        if (parts.Length != 2) return;

        var key = parts[0].Trim();
        var value = parts[1].Trim();
        if (key.Length == 0) return;

        if (value.Length >= 2
            && ((value.StartsWith('"') && value.EndsWith('"'))
                || (value.StartsWith('\'') && value.EndsWith('\''))))
            value = value[1..^1];

        textValues[key.ToUpperInvariant()] = value;
    }

    /// <summary>
    /// Loads all imported instruction libraries declared in the global
    /// section of the CLAB file.
    ///
    /// Libraries are indexed by their file name without extension so
    /// that:
    ///
    /// IMPORT MY_LIBRARY.clab
    ///
    /// can later be referenced through:
    ///
    /// CALL MY_LIBRARY
    /// </summary>
    private static Dictionary<string, IReadOnlyList<IInstruction>> BuildImports(BlockDefinition globals)
    {
        var imports = new Dictionary<string, IReadOnlyList<IInstruction>>();

        foreach (var import in globals.Instructions.OfType<ImportInstruction>())
        { LoadImportRecursive(import, imports, []); }
        return imports;
    }

    private static void LoadImportRecursive(ImportInstruction import,
        IDictionary<string, IReadOnlyList<IInstruction>> imports, List<string> importStack)
    {
        var name = Path.GetFileNameWithoutExtension(import.FileName);
        if (imports.ContainsKey(name)) return;

        DetectCircularDependency(name, importStack);
        importStack.Add(name);
        var instructions = LoadImportedInstructions(import);
        imports.Add(name, instructions);

        foreach (var nestedImport in instructions.OfType<ImportInstruction>())
        { LoadImportRecursive(nestedImport, imports, importStack); }

        importStack.RemoveAt(importStack.Count - 1);
    }

    private static void DetectCircularDependency(string importName, List<string> importStack)
    {
        if (!importStack.Contains(importName)) return;
        var chain = string.Join(" -> ", importStack.Append(importName));
        throw new InvalidOperationException($"Circular import detected: {chain}");
    }

    /// <summary>
    /// Parses an imported CLAB instruction library.
    ///
    /// Imported files are interpreted as flat instruction lists and do
    /// not support floor-level concepts such as ENTRY, EVENT or EXIT.
    /// </summary>
    private static IReadOnlyList<IInstruction> LoadImportedInstructions(ImportInstruction import)
    {
        var source = File.ReadAllText(Path.Combine("Content", import.FileName));
        var instructions = new ClabInstructionFileParser().Parse(source);
        var nameSpace = Path.GetFileNameWithoutExtension(import.FileName);
        return new ImportNamespaceRewriter().Rewrite(instructions, nameSpace);
    }

    /// <summary>
    /// Applies all compilation stages required to execute a block.
    ///
    /// Current compilation stages:
    /// - import resolution (CALL expansion)
    /// - control flow compilation (IF transformation)
    ///
    /// The method preserves the original block type. Event definitions
    /// remain event definitions after compilation.
    /// </summary>
    private static BlockDefinition CompileBlock(BlockDefinition block,
        IReadOnlyDictionary<string, IReadOnlyList<IInstruction>> imports)
    {
        var instructions = new ControlFlowCompiler(GetScope(block)).Compile(
            new ImportResolver(imports).Resolve(block.Instructions)).ToList();

        return block switch
        {
            EventDefinition e => new EventDefinition(e.Number, instructions),
            _ => new BlockDefinition(instructions)
        };
    }

    private static string GetScope(BlockDefinition block)
    {
        if (block is EventDefinition e)
        {
            return e.Number switch
            {
                EventNumbers.OnTurnStart => "ON_TURN_START",
                EventNumbers.OnMove => "ON_MOVE",
                EventNumbers.Entry => "ENTRY",
                EventNumbers.Exit => "EXIT",
                _ => $"EVENT_{e.Number}"
            };
        }
        return "GLOBALS";
    }
}