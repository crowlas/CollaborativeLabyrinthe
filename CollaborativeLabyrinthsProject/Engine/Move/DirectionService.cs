namespace CollaborativeLabyrinthsProject.Engine;

public sealed class DirectionService
{
    public IReadOnlyList<string> GetAvailableDirections(
        Floor floor,
        Position position)
    {
        var result = new List<string>();

        if (floor.IsWalkable(
            new Position(position.X, position.Y - 1)))
        {
            result.Add("North");
        }

        if (floor.IsWalkable(
            new Position(position.X, position.Y + 1)))
        {
            result.Add("South");
        }

        if (floor.IsWalkable(
            new Position(position.X + 1, position.Y)))
        {
            result.Add("East");
        }

        if (floor.IsWalkable(
            new Position(position.X - 1, position.Y)))
        {
            result.Add("West");
        }

        return result;
    }
}