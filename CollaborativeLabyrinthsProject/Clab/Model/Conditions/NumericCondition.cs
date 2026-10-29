using CollaborativeLabyrinthsProject.Engine;

namespace CollaborativeLabyrinthsProject.Clab.Model.Conditions;

public sealed class NumericCondition : ICondition
{
    public string FlagName { get; }
    public int Value { get; }

    public NumericCondition(string flagName, int value)
    {
        FlagName = flagName;
        Value = value;
    }

    public bool Evaluate(FlagRegistry registry)
    {
        return registry.GetInt(FlagName) >= Value;
    }
}