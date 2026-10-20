using CollaborativeLabyrinthsProject.Clab.Model.Instructions;

namespace CollaborativeLabyrinthsProject.Engine;

public sealed class ClabInterpreter
{
    private readonly FlagRegistry _registry;
    private readonly ConditionEvaluator _evaluator;

    public ClabInterpreter(
        FlagRegistry registry)
    {
        _registry = registry;
        _evaluator = new ConditionEvaluator(registry);
    }

    public InterpreterResult Execute(
        IReadOnlyList<IInstruction> instructions)
    {
        var movementForbidden = false;

        foreach (var instruction in instructions)
        {
            switch (instruction)
            {
                case DisplayTextInstruction:
                    break;

                case FlagAssignmentInstruction assign:
                    _registry.Set(
                        assign.FlagName,
                        assign.Value);
                    break;

                case ForbidMoveInstruction:
                    movementForbidden = true;
                    break;

                case IfInstruction ifInstruction:

                    var branch =
                        _evaluator.Evaluate(ifInstruction.Condition)
                        ? ifInstruction.TrueInstructions
                        : ifInstruction.FalseInstructions;

                    var result =
                        Execute(branch);

                    movementForbidden |=
                        result.MovementForbidden;

                    break;
            }
        }

        return new InterpreterResult(
            movementForbidden);
    }
}