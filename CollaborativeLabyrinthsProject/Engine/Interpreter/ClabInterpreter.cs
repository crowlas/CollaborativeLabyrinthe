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
        string? teleportMessage = null;

        foreach (var instruction in instructions)
        {
            switch (instruction)
            {
                case DisplayTextInstruction display:
                    var text = new TextInterpolator().Interpolate(
                        display.Text, _registry);
                    _output.WriteLine(text);
                    break;

                case FlagAssignmentInstruction assign:
                    _registry.Set(assign.FlagName, assign.Value);
                    break;

                case NumericAssignmentInstruction numeric:
                    _registry.Set(numeric.FlagName, numeric.Value.ToString());
                    break;

                case NumericDeltaInstruction delta:
                    _registry.Set(delta.FlagName,
                        _registry.GetInt(delta.FlagName) + delta.Delta);
                    break;

                case ForbidMoveInstruction:
                    movementForbidden = true;
                    break;

                case TeleportInstruction teleport:

                    teleportDestination = teleport.Destination;
                    teleportMessage = teleport.Message;

                    return new InterpreterResult(
                        movementForbidden, explorationEnded,
                        teleportDestination, teleportMessage);

                case IfInstruction ifInstruction:
                    var branch = _evaluator.Evaluate(ifInstruction.Condition)
                        ? ifInstruction.TrueInstructions
                        : ifInstruction.FalseInstructions;

                    var result = Execute(branch);
                    explorationEnded |= result.ExplorationEnded;

                    teleportDestination ??= result.TeleportDestination;
                    teleportMessage ??= result.TeleportMessage;
                    break;

                case EndExplorationInstruction:
                    explorationEnded = true;
                    break;
            }
        }

        return new InterpreterResult(movementForbidden, explorationEnded,
            teleportDestination, teleportMessage);
    }
}