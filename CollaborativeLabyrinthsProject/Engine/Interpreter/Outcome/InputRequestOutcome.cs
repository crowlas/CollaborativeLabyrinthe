using CollaborativeLabyrinthsProject.Clab.Model.Instructions;

namespace CollaborativeLabyrinthsProject.Engine;

public sealed record InputRequestOutcome(
    string VariableName,
    IReadOnlyList<IInstruction> RemainingInstructions)
    : InterpreterOutcome;