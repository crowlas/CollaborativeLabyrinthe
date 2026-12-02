using CollaborativeLabyrinthsProject.Engine;

namespace CollaborativeLabyrinthsProject.Tests.Generation;

internal static class ReachabilityHelper
{
    public static bool CanReach(Floor floor, Position start, Position target)
    {
        var visited = new HashSet<Position>() { start };
        var queue = new Queue<Position>();
        queue.Enqueue(start);

        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            if (current == target) return true;
            foreach (var neighbor in GetNeighbors(current))
            {
                if (neighbor.X < 0 || neighbor.X >= floor.Width
                    || neighbor.Y < 0 || neighbor.Y >= floor.Height) continue;
                if (visited.Contains(neighbor)) continue;
                if (floor.GetTile(neighbor) != TileType.Corridor) continue;

                visited.Add(neighbor);
                queue.Enqueue(neighbor);
            }
        }
        return false;
    }

    private static IEnumerable<Position> GetNeighbors(Position position)
    {
        yield return new Position(position.X + 1, position.Y);
        yield return new Position(position.X - 1, position.Y);
        yield return new Position(position.X, position.Y + 1);
        yield return new Position(position.X, position.Y - 1);
    }
}