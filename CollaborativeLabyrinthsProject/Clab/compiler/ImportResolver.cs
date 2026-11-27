using CollaborativeLabyrinthsProject.Clab.Model.Instructions;
using CollaborativeLabyrinthsProject.Clab.Parser;
using CollaborativeLabyrinthsProject.Debugging;

namespace CollaborativeLabyrinthsProject.Clab.Compiler;

public sealed class ImportResolver
{
    private readonly IReadOnlyDictionary<string, IReadOnlyList<IInstruction>> _imports;

    public ImportResolver(IReadOnlyDictionary<string, IReadOnlyList<IInstruction>> imports)
    {
        _imports = imports;
    }

    public IReadOnlyList<IInstruction> Resolve(IReadOnlyList<IInstruction> instructions)
    {
        var result = new List<IInstruction>();
        foreach (var instruction in instructions)
        {
            if (instruction is ImportInstruction) continue;

            if (instruction is CallInstruction call)
            {
                DebugLogger.Log($"EXPANDING {call.MethodName}");
                if (!_imports.TryGetValue(call.MethodName, out var importedInstructions))
                {
                    throw new InvalidOperationException($"Unknown imported method '{call.MethodName}'.");
                }
                result.AddRange(Resolve(importedInstructions));
                continue;
            }
            result.Add(instruction);
        }
        return result;
    }

}