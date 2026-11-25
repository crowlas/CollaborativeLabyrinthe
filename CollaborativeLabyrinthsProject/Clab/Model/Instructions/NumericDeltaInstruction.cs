namespace CollaborativeLabyrinthsProject.Clab.Model.Instructions;

public sealed class NumericDeltaInstruction : IInstruction
{
    public string FlagName { get; }
    public int Delta { get; }

    public NumericDeltaInstruction(string flagName, int delta)
    {
        FlagName = flagName;
        Delta = delta;
    }
}