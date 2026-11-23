using CollaborativeLabyrinthsProject.Clab.Model.Instructions;
using CollaborativeLabyrinthsProject.Debugging;

namespace CollaborativeLabyrinthsProject.Engine;

public sealed class ClabInterpreter
{
    private readonly FlagRegistry _registry;
    private readonly ConditionEvaluator _evaluator;
    private readonly ITextOutput _output;

    public ClabInterpreter(FlagRegistry registry, ITextOutput output)
    {
        _registry = registry;
        _output = output;
        _evaluator = new ConditionEvaluator(registry);
    }

    public InterpreterOutcome Execute(IReadOnlyList<IInstruction> instructions, int startIndex = 0)
    {
        var movementForbidden = false;
        var explorationEnded = false;

        for (var index = startIndex; index < instructions.Count; index++)
        {
            DebugLogger.Log($"EXECUTE startIndex={startIndex}");
            var instruction = instructions[index];
            switch (instruction)
            {
                //// NEUTRAL INSTRUCTION
                case DisplayTextInstruction display:
                    DebugLogger.Log($"DISPLAY -> {display.Text}");
                    _output.WriteLine(new TextInterpolator().Interpolate(
                        display.Text, _registry));
                    break;

                case LabelInstruction label:
                    DebugLogger.Log($"LABEL {label.Name}");
                    break;

                //// ASSIGNEMENT INSTRUCTION
                case FlagAssignmentInstruction assign:
                    _registry.Set(assign.FlagName, assign.Value);
                    break;

                case NumericAssignmentInstruction numeric:
                    _registry.Set(numeric.FlagName, numeric.Value.ToString());
                    break;

                case NumericDeltaInstruction delta:
                    _registry.Set(delta.FlagName, _registry.GetInt(delta.FlagName) + delta.Delta);
                    break;

                case TextAssignmentInstruction text:
                    _registry.Set(text.FlagName, text.Value);
                    break;

                case AskPlayerInputInstruction ask:
                    DebugLogger.Log($"STORE RESUME INDEX={index + 1}");
                    return new InputRequestOutcome(ask.VariableName, instructions, index + 1);

                //// EXPLORATION INSTRUCTION
                case ForbidMoveInstruction:
                    movementForbidden = true;
                    break;

                case EndExplorationInstruction:
                    explorationEnded = true;
                    break;

                case TeleportInstruction teleport:
                    return new TeleportOutcome(teleport.Destination);

                //// BLOC CONTROL INSTRUCTION
                case GotoInstruction gotoInstruction:
                    var targetIndex = FindLabelIndex(instructions, gotoInstruction.Target);
                    DebugLogger.Log($"GOTO {gotoInstruction.Target} -> {targetIndex}");
                    index = targetIndex;
                    continue;

                case ConditionalGotoInstruction conditionalGoto:
                    if (_evaluator.Evaluate(conditionalGoto.Condition))
                    {
                        index = FindLabelIndex(instructions, conditionalGoto.TargetLabel);
                        continue;
                    }
                    break;
            }
        }
        return new CompletedOutcome(movementForbidden, explorationEnded);
    }

    private static int FindLabelIndex(IReadOnlyList<IInstruction> instructions, string label)
    {
        DebugLogger.Log($"Searching '{label}' in {instructions.Count} instructions");
        for (var i = 0; i < instructions.Count; i++)
            if (instructions[i] is LabelInstruction lbl && lbl.Name == label)
            {

                return i;
            }
        throw new InvalidOperationException($"Label '{label}' was not found.");
    }

}