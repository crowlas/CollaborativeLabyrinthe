namespace CollaborativeLabyrinthsProject.Clab.Model.Instructions;

public sealed record ForInstruction(string VariableName,
    int StartValue, int EndValue,
    IReadOnlyList<IInstruction> Instructions) : IInstruction;