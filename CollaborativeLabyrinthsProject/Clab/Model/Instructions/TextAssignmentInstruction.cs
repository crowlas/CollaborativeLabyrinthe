namespace CollaborativeLabyrinthsProject.Clab.Model.Instructions;

public sealed class TextAssignmentInstruction : IInstruction
{
    public string FlagName { get; }
    public string Value { get; }

    public TextAssignmentInstruction(string flagName, string value)
    {
        FlagName = flagName;
        Value = value;
    }
}