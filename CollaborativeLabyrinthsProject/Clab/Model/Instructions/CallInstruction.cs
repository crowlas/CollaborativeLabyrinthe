namespace CollaborativeLabyrinthsProject.Clab.Model.Instructions;

public sealed record CallInstruction(string MethodName) : IInstruction;