using CollaborativeLabyrinthsProject.Clab.Model.Conditions;
using CollaborativeLabyrinthsProject.Clab.Model.Instructions;

namespace CollaborativeLabyrinthsProject.Clab.Compiler;

/// <summary>
/// Transforms high-level control flow instructions
/// into LABEL and GOTO instructions.
/// </summary>
public sealed class ControlFlowCompiler
{
    private readonly string _scope;

    private int _nextLabelId;

    public ControlFlowCompiler(string scope)
    {
        _scope = scope;
    }

    private string Scope(string label)
    {
        return $"{_scope}::{label}";
    }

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
        var startLabel = Scope($"__FOR_START_{_nextLabelId}");
        var endLabel = Scope($"__FOR_END_{_nextLabelId++}");
        output.Add(new NumericAssignmentInstruction(forInstruction.VariableName, forInstruction.StartValue));
        output.Add(new LabelInstruction(startLabel));
        output.Add(new ConditionalGotoInstruction(new NumericCondition(forInstruction.VariableName,
            NumericOperator.GreaterOrEqual, forInstruction.EndValue + 1), endLabel));
        output.AddRange(Compile(forInstruction.Instructions));
        output.Add(new NumericDeltaInstruction(forInstruction.VariableName, 1));
        output.Add(new GotoInstruction(startLabel));
        output.Add(new LabelInstruction(endLabel));
    }

    private void CompileWhile(WhileInstruction whileInstruction, List<IInstruction> output)
    {
        var startLabel = Scope($"__WHILE_START_{_nextLabelId}");
        var endLabel = Scope($"__WHILE_END_{_nextLabelId++}");
        output.Add(new LabelInstruction(startLabel));
        output.Add(new ConditionalGotoInstruction(Negate(whileInstruction.Condition), endLabel));
        output.AddRange(Compile(whileInstruction.Instructions));
        output.Add(new GotoInstruction(startLabel));
        output.Add(new LabelInstruction(endLabel));
    }

    private void CompileIf(IfInstruction ifInstruction, List<IInstruction> output)
    {
        var elseLabel = Scope($"__IF_ELSE_{_nextLabelId}");
        var endLabel = Scope($"__IF_END_{_nextLabelId++}");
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
