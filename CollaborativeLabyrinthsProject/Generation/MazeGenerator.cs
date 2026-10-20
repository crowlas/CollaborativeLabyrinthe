using CollaborativeLabyrinthsProject.Engine;

namespace CollaborativeLabyrinthsProject.Generation;

public sealed class MazeGenerator
{
    private readonly Random _random = new();

    public Floor Generate(
        int width,
        int height)
    {
        var floor = new Floor(width, height);

        for (var x = 0; x < width; x++)
        {
            for (var y = 0; y < height; y++)
            {
                floor.SetTile(
                    new Position(x, y),
                    TileType.Wall);
            }
        }

        Carve(floor, 1, 1);

        floor.EntryPosition =
            new Position(1, 1);

        floor.ExitPosition =
            FindFurthestCorridor(floor);

        floor.Events.Add(new EventLocation(1, FindFirstCorridor(floor)));

        return floor;
    }

    private Position FindFirstCorridor(Floor floor)
    {
        for (var x = 0; x < floor.Width; x++)
        {
            for (var y = 0; y < floor.Height; y++)
            {
                var position = new Position(x, y);

                if (floor.GetTile(position) == TileType.Corridor &&
                    position != floor.EntryPosition &&
                    position != floor.ExitPosition)
                {
                    return position;
                }
            }
        }

        throw new InvalidOperationException(
            "No corridor found.");
    }

    private void Carve(
        Floor floor,
        int x,
        int y)
    {
        floor.SetTile(
            new Position(x, y),
            TileType.Corridor);

        var directions = new List<(int dx, int dy)>
        {
            ( 0, -2),
            ( 0,  2),
            (-2,  0),
            ( 2,  0)
        };

        directions = directions
            .OrderBy(_ => _random.Next())
            .ToList();

        foreach (var (dx, dy) in directions)
        {
            var nx = x + dx;
            var ny = y + dy;

            var destination =
                new Position(nx, ny);

            if (!floor.IsInside(destination))
            {
                continue;
            }

            if (floor.GetTile(destination)
                == TileType.Corridor)
            {
                continue;
            }

            floor.SetTile(
                new Position(
                    x + dx / 2,
                    y + dy / 2),
                TileType.Corridor);

            Carve(
                floor,
                nx,
                ny);
        }
    }

    private static Position FindFurthestCorridor(
        Floor floor)
    {
        Position result =
            floor.EntryPosition;

        foreach (var x in Enumerable.Range(0, floor.Width))
        {
            foreach (var y in Enumerable.Range(0, floor.Height))
            {
                var position =
                    new Position(x, y);

                if (floor.GetTile(position)
                    != TileType.Corridor)
                {
                    continue;
                }

                var currentDistance =
                    Math.Abs(
                        floor.EntryPosition.X - x)
                    + Math.Abs(
                        floor.EntryPosition.Y - y);

                var bestDistance =
                    Math.Abs(
                        floor.EntryPosition.X - result.X)
                    + Math.Abs(
                        floor.EntryPosition.Y - result.Y);

                if (currentDistance > bestDistance)
                {
                    result = position;
                }
            }
        }

        return result;
    }
}