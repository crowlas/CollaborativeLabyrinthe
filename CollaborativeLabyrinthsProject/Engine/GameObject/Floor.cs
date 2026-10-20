namespace CollaborativeLabyrinthsProject.Engine;

public sealed class Floor
{
    private readonly TileType[,] _tiles;

    public Position EntryPosition { get; set; }

    public Position ExitPosition { get; set; }

    public List<EventLocation> Events { get; } = [];

    public int Width => _tiles.GetLength(0);

    public int Height => _tiles.GetLength(1);

    public Floor(int width, int height)
    {
        _tiles = new TileType[width, height];
    }

    public TileType GetTile(Position position)
    {
        return _tiles[position.X, position.Y];
    }

    public void SetTile(Position position, TileType tileType)
    {
        _tiles[position.X, position.Y] = tileType;
    }

    public bool IsInside(Position position)
    {
        return position.X >= 0
            && position.X < Width
            && position.Y >= 0
            && position.Y < Height;
    }

    public bool IsWalkable(Position position)
    {
        return IsInside(position)
            && GetTile(position) == TileType.Corridor;
    }

    public int? GetEventNumberAt(Position position)
    {
        return GetEventAt(position)?.EventNumber;
    }

    public EventLocation? GetEventAt(Position position)
    {
        return Events.FirstOrDefault(
            e => e.Position == position);
    }
}