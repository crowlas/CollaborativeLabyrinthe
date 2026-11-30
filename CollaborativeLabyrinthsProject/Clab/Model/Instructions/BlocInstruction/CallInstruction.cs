namespace CollaborativeLabyrinthsProject.Clab.Model.Instructions;

/// <remarks>
/// CALL is currently implemented as instruction expansion.
/// Recursive CALL chains are therefore not supported.
/// A future CALL/RETURN implementation may replace this behavior.
/// </remarks>
public sealed record CallInstruction(string MethodName) : IInstruction;