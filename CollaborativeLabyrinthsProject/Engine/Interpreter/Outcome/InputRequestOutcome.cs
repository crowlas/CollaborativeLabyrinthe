using CollaborativeLabyrinthsProject.Clab.Model.Instructions;

namespace CollaborativeLabyrinthsProject.Engine;

/// <summary>
/// Requests a value from the player and stores the
/// execution position so that interpretation can
/// resume later.
///
/// Unlike the previous implementation, the interpreter
/// keeps the original instruction list and remembers
/// only the next instruction index.
///
/// This allows instructions such as GOTO to jump
/// anywhere inside the current block.
/// </summary>
public sealed record InputRequestOutcome(string VariableName,
    IReadOnlyList<IInstruction> Instructions, int NextInstructionIndex)
    : InterpreterOutcome;