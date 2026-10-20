namespace CollaborativeLabyrinthsProject.Clab.Model.Instructions;

public sealed record DisplayTextInstruction(
    string Text)
    : IInstruction;