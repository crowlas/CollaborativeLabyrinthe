namespace CollaborativeLabyrinthsProject.Clab.Model.Conditions;

public sealed record NotCondition(
    ICondition InnerCondition)
    : ICondition;