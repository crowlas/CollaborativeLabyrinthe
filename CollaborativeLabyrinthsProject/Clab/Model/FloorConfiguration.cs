namespace CollaborativeLabyrinthsProject.Clab.Model;

public sealed record FloorConfiguration(
    BlockDefinition Entry,
    IReadOnlyList<EventDefinition> Events,
    BlockDefinition Exit);