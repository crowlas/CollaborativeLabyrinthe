

namespace CollaborativeLabyrinthsProject.Clab.Model;

internal sealed record RawFloorDefinition(
    BlockDefinition Globals,
    IReadOnlyList<EventDefinition> Events,
    TextConfiguration Text);