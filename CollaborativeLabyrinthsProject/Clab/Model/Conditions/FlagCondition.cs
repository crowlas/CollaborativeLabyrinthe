namespace CollaborativeLabyrinthsProject.Clab.Model.Conditions;

public sealed record FlagCondition(
    string FlagName)
    : ICondition;