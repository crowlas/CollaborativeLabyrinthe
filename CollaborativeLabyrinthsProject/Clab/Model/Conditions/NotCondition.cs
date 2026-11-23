namespace CollaborativeLabyrinthsProject.Clab.Model.Conditions;

/// <summary>
/// Logical negation of another condition.
/// </summary>
public sealed record NotCondition(ICondition InnerCondition) : ICondition;