namespace CollaborativeLabyrinthsProject.Clab.Model;

public sealed record FloorConfiguration(
    BlockDefinition Globals,
    IReadOnlyList<EventDefinition> Events,
    TextConfiguration Text)
{
    public FloorConfiguration(
        BlockDefinition globals,
        IReadOnlyList<EventDefinition> events)
        : this(globals, events, new TextConfiguration()) { }

    public int EventCount => Events.Where(e => e.Number > 0)
        .Select(e => e.Number).DefaultIfEmpty(0).Max();

    public EventDefinition Entry =>
        Events.Single(e => e.Number == EventNumbers.Entry);

    public EventDefinition Exit =>
        Events.Single(e => e.Number == EventNumbers.Exit);

    public EventDefinition OnMove =>
        Events.SingleOrDefault(e => e.Number == EventNumbers.OnMove)
            ?? new EventDefinition(EventNumbers.OnMove, []);

    public EventDefinition OnTurnStart =>
        Events.SingleOrDefault(e => e.Number == EventNumbers.OnTurnStart)
            ?? new EventDefinition(EventNumbers.OnTurnStart, []);
}