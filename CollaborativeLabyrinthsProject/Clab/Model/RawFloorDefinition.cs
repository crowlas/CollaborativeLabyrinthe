
using CollaborativeLabyrinthsProject.Clab.Model.Instructions;

namespace CollaborativeLabyrinthsProject.Clab.Model;

internal sealed record RawFloorDefinition(
    BlockDefinition Globals,
    BlockDefinition Entry,
    IReadOnlyList<EventDefinition> Events,
    BlockDefinition Exit);