namespace CollaborativeLabyrinthsProject.Clab.Model.Instructions;

public sealed class NumericAssignmentInstruction : IInstruction
{
    public string FlagName { get; }
    public int Value { get; }

    public NumericAssignmentInstruction(string flagName, int value)
    {
        FlagName = flagName;
        Value = value;
    }
}