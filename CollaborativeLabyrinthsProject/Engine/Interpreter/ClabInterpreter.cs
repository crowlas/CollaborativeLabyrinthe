using CollaborativeLabyrinthsProject.Clab.Model.Instructions;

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

    public InterpreterResult Execute(IReadOnlyList<IInstruction> instructions)
    {
        var movementForbidden = false;
        var explorationEnded = false;
        string? teleportDestination = null;
        string? requestedInputVariable = null;
        IReadOnlyList<IInstruction>? remainingInstructions = null;

        for (var index = 0; index < instructions.Count; index++)
        {
            var instruction = instructions[index];
            switch (instruction)
            {
                case DisplayTextInstruction display:
                    _output.WriteLine(new TextInterpolator().Interpolate(
                        display.Text, _registry));
                    break;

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
                    return new InterpreterResult(movementForbidden, explorationEnded,
                        teleportDestination, ask.VariableName, instructions.Skip(index + 1).ToList());

                case ForbidMoveInstruction:
                    movementForbidden = true;
                    break;

                case TeleportInstruction teleport:
                    return new InterpreterResult(movementForbidden, explorationEnded,
                    teleport.Destination, null, null);

                case IfInstruction ifInstruction:
                    var branch = _evaluator.Evaluate(ifInstruction.Condition)
                        ? ifInstruction.TrueInstructions
                        : ifInstruction.FalseInstructions;

                    var result = Execute(branch);
                    explorationEnded |= result.ExplorationEnded;
                    requestedInputVariable ??= result.RequestedInputVariable;
                    remainingInstructions ??= result.RemainingInstructions;
                    teleportDestination ??= result.TeleportDestination;
                    break;

                case EndExplorationInstruction:
                    explorationEnded = true;
                    break;
            }
        }
        return new InterpreterResult(movementForbidden, explorationEnded,
            teleportDestination, requestedInputVariable, remainingInstructions);
    }
}