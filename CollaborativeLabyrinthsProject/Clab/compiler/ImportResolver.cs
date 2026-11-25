using CollaborativeLabyrinthsProject.Clab.Model.Instructions;
using CollaborativeLabyrinthsProject.Clab.Parser;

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
                result.AddRange(_imports[call.MethodName]);
                continue;
            }
            result.Add(instruction);
        }
        return result;
    }

}