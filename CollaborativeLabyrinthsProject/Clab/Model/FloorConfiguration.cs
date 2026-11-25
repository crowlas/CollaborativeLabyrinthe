using CollaborativeLabyrinthsProject.Clab.Model.Instructions;

namespace CollaborativeLabyrinthsProject.Clab.Model;

public sealed record FloorConfiguration(
    BlockDefinition Globals,
    BlockDefinition Entry,
    IReadOnlyList<EventDefinition> Events,
    BlockDefinition Exit)
{
    public int EventCount => Events.Count == 0 ?
        0 : Events.Max(e => e.Number);
}