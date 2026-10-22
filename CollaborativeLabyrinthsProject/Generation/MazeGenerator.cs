using CollaborativeLabyrinthsProject.Engine;

namespace CollaborativeLabyrinthsProject.Generation;


public sealed class MazeGenerator
{
    private readonly Random _random = new();

    public Floor Generate(
        int width,
        int height,
        int eventCount)
    {
        var floor = new Floor(width, height);

        FillWithWalls(floor);

        var positions =
            CreateScenarioPositions(
                width,
                height,
                eventCount);

        floor.EntryPosition = positions[0];
        floor.ExitPosition = positions[^1];

        for (var i = 0; i < positions.Count - 1; i++)
        {
            CarvePath(
                floor,
                positions[i],
                positions[i + 1]);
        }

        for (var i = 1; i < positions.Count - 1; i++)
        {
            floor.Events.Add(
                new EventLocation(
                    i,
                    positions[i]));
        }

        return floor;
    }

    private static void FillWithWalls(
        Floor floor)
    {
        for (var x = 0; x < floor.Width; x++)
        {
            for (var y = 0; y < floor.Height; y++)
            {
                floor.SetTile(
                    new Position(x, y),
                    TileType.Wall);
            }
        }
    }

    private List<Position> CreateScenarioPositions(
        int width,
        int height,
        int eventCount)
    {
        var positions = new HashSet<Position>();

        while (positions.Count < eventCount + 2)
        {
            positions.Add(
                new Position(
                    _random.Next(1, width - 1),
                    _random.Next(1, height - 1)));
        }

        return positions.ToList();
    }

    private static void CarvePath(
        Floor floor,
        Position start,
        Position end)
    {
        var x = start.X;
        var y = start.Y;

        floor.SetTile(
            new Position(x, y),
            TileType.Corridor);

        while (x != end.X)
        {
            x += x < end.X ? 1 : -1;

            floor.SetTile(
                new Position(x, y),
                TileType.Corridor);
        }

        while (y != end.Y)
        {
            y += y < end.Y ? 1 : -1;

            floor.SetTile(
                new Position(x, y),
                TileType.Corridor);
        }
    }
}