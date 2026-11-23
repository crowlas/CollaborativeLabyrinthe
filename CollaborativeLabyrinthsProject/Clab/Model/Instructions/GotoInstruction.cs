namespace CollaborativeLabyrinthsProject.Clab.Model.Instructions;

public sealed record GotoInstruction(string Target) : IInstruction;