namespace CollaborativeLabyrinthsProject.Clab.Model.Instructions;

public sealed record FlagAssignmentInstruction(
    string FlagName,
    bool Value)
    : IInstruction;
