namespace CollaborativeLabyrinthsProject.Clab.Model.Instructions;

public sealed class AskPlayerInputInstruction : IInstruction
{
    public string VariableName { get; }

    public AskPlayerInputInstruction(string variableName)
    {
        VariableName = variableName;
    }
}