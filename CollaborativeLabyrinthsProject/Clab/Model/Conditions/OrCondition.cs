namespace CollaborativeLabyrinthsProject.Clab.Model.Conditions;

public sealed record OrCondition(
    ICondition Left,
    ICondition Right)
    : ICondition;