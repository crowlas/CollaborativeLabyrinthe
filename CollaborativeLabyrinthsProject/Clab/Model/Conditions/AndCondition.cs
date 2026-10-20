namespace CollaborativeLabyrinthsProject.Clab.Model.Conditions;

public sealed record AndCondition(
    ICondition Left,
    ICondition Right)
    : ICondition;