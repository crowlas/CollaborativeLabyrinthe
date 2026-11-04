using CollaborativeLabyrinthsProject.Clab.Model.Conditions;

public sealed class EmptyCondition : ICondition
{
    public string VariableName { get; }

    public EmptyCondition(string variableName)
    {
        VariableName = variableName;
    }
}
