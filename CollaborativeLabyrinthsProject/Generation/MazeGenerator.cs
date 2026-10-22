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

        var reservedPositions =
            new HashSet<Position>();

        var entryPosition =
            CreatePosition(
                width,
                height,
                reservedPositions);

        floor.EntryPosition = entryPosition;

        var previousPosition = entryPosition;

        for (var eventNumber = 1;
             eventNumber <= eventCount;
             eventNumber++)
        {
            var eventPosition =
                CreatePosition(
                    width,
                    height,
                    reservedPositions);

            var path =
                CarvePath(
                    floor,
                    previousPosition,
                    eventPosition);

            reservedPositions.UnionWith(path);

            floor.Events.Add(
                new EventLocation(
                    eventNumber,
                    eventPosition));

            previousPosition = eventPosition;
        }

        var exitPosition =
            CreatePosition(
                width,
                height,
                reservedPositions);

        var exitPath =
            CarvePath(
                floor,
                previousPosition,
                exitPosition);

        reservedPositions.UnionWith(exitPath);

        floor.ExitPosition = exitPosition;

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

    private Position CreatePosition(
        int width,
        int height,
        HashSet<Position> forbiddenPositions)
    {
        while (true)
        {
            var position =
                new Position(
                    _random.Next(1, width - 1),
                    _random.Next(1, height - 1));

            if (!forbiddenPositions.Contains(position))
            {
                return position;
            }
        }
    }

    private static IReadOnlyCollection<Position> CarvePath(
        Floor floor,
        Position start,
        Position end)
    {
        var carvedPositions =
            new List<Position>();

        var x = start.X;
        var y = start.Y;

        var current =
            new Position(x, y);

        floor.SetTile(
            current,
            TileType.Corridor);

        carvedPositions.Add(current);

        while (x != end.X)
        {
            x += x < end.X ? 1 : -1;

            current =
                new Position(x, y);

            floor.SetTile(
                current,
                TileType.Corridor);

            carvedPositions.Add(current);
        }

        while (y != end.Y)
        {
            y += y < end.Y ? 1 : -1;

            current =
                new Position(x, y);

            floor.SetTile(
                current,
                TileType.Corridor);

            carvedPositions.Add(current);
        }

        return carvedPositions;
    }
}