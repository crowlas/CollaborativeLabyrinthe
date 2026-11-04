using CollaborativeLabyrinthsProject.Clab.Model.Conditions;

public sealed class TextCondition : ICondition
{
    public string FlagName { get; }
    public string ExpectedValue { get; }

    public TextCondition(string flagName, string expectedValue)
    {
        FlagName = flagName;
        ExpectedValue = expectedValue;
    }
}