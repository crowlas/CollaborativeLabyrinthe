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

    public InterpreterOutcome Execute(IReadOnlyList<IInstruction> instructions)
    {
        var movementForbidden = false;
        var explorationEnded = false;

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
                    return new InputRequestOutcome(
                        ask.VariableName, instructions.Skip(index + 1).ToList());

                case ForbidMoveInstruction:
                    movementForbidden = true;
                    break;

                case TeleportInstruction teleport:
                    return new TeleportOutcome(teleport.Destination);

                case IfInstruction ifInstruction:
                    var branch = _evaluator.Evaluate(ifInstruction.Condition)
                        ? ifInstruction.TrueInstructions : ifInstruction.FalseInstructions;

                    var outcome = Execute(branch);
                    if (outcome is not CompletedOutcome completed) return outcome;

                    movementForbidden |= completed.MovementForbidden;
                    explorationEnded |= completed.ExplorationEnded;
                    break;

                case EndExplorationInstruction:
                    explorationEnded = true;
                    break;
            }
        }
        return new CompletedOutcome(movementForbidden, explorationEnded);
    }

    private static bool StopsExecution(InterpreterResult result)
    {
        return result.RequestedInputVariable is not null
            || result.TeleportDestination is not null;
    }

}