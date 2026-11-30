using CollaborativeLabyrinthsProject.Clab.Model.Conditions;
using CollaborativeLabyrinthsProject.Clab.Model.Instructions;

namespace CollaborativeLabyrinthsProject.Clab.Compiler;

/// <summary>
/// Transforms high-level control flow instructions
/// into LABEL and GOTO instructions.
/// </summary>
public sealed class ControlFlowCompiler
{
    private int _nextLabelId;

    public IReadOnlyList<IInstruction> Compile(IReadOnlyList<IInstruction> instructions)
    {
        var result = new List<IInstruction>();
        foreach (var instruction in instructions)
        {
            if (instruction is IfInstruction ifInstruction)
            {
                CompileIf(ifInstruction, result);
                continue;
            }

            if (instruction is WhileInstruction whileInstruction)
            {
                CompileWhile(whileInstruction, result);
                continue;
            }

            if (instruction is ForInstruction forInstruction)
            {
                CompileFor(forInstruction, result);
                continue;
            }

            result.Add(instruction);
        }
        return result;
    }

    private void CompileFor(ForInstruction forInstruction, List<IInstruction> output)
    {
        var startLabel = $"__FOR_START_{_nextLabelId}";
        var endLabel = $"__FOR_END_{_nextLabelId++}";
        output.Add(new NumericAssignmentInstruction(forInstruction.VariableName, forInstruction.StartValue));
        output.Add(new LabelInstruction(startLabel));
        output.Add(new ConditionalGotoInstruction(new NumericCondition(
            forInstruction.VariableName, forInstruction.EndValue + 1), endLabel));
        output.AddRange(Compile(forInstruction.Instructions));
        output.Add(new NumericDeltaInstruction(forInstruction.VariableName, 1));
        output.Add(new GotoInstruction(startLabel));
        output.Add(new LabelInstruction(endLabel));
    }

    private void CompileWhile(WhileInstruction whileInstruction, List<IInstruction> output)
    {
        var startLabel = $"__WHILE_START_{_nextLabelId}";
        var endLabel = $"__WHILE_END_{_nextLabelId++}";
        output.Add(new LabelInstruction(startLabel));
        output.Add(new ConditionalGotoInstruction(Negate(whileInstruction.Condition), endLabel));
        output.AddRange(Compile(whileInstruction.Instructions));
        output.Add(new GotoInstruction(startLabel));
        output.Add(new LabelInstruction(endLabel));
    }

    private void CompileIf(IfInstruction ifInstruction, List<IInstruction> output)
    {
        var elseLabel = $"__IF_ELSE_{_nextLabelId}";
        var endLabel = $"__IF_END_{_nextLabelId++}";
        output.Add(new ConditionalGotoInstruction(
            Negate(ifInstruction.Condition), elseLabel));
        output.AddRange(Compile(ifInstruction.TrueInstructions));
        output.Add(new GotoInstruction(endLabel));
        output.Add(new LabelInstruction(elseLabel));
        output.AddRange(Compile(ifInstruction.FalseInstructions));
        output.Add(new LabelInstruction(endLabel));
    }

    private static ICondition Negate(ICondition condition)
    {
        return new NotCondition(condition);
    }
}
