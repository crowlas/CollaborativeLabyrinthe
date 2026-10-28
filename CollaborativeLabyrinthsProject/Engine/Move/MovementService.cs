namespace CollaborativeLabyrinthsProject.Engine;

public sealed class MovementService
{
    public int Move(Player player, Floor floor, string? command)
    {
        return command switch
        {
            "N" => Travel(player, floor, 0, -1),
            "S" => Travel(player, floor, 0, 1),
            "E" => Travel(player, floor, 1, 0),
            "W" => Travel(player, floor, -1, 0),

            "n" => Step(player, floor, 0, -1),
            "s" => Step(player, floor, 0, 1),
            "e" => Step(player, floor, 1, 0),
            "w" => Step(player, floor, -1, 0),

            _ => 0
        };
    }

    private int Travel(Player player, Floor floor, int deltaX, int deltaY)
    {
        var travelledTiles = 0;

        while (true)
        {
            var nextPosition = new Position(
                player.Position.X + deltaX,
                player.Position.Y + deltaY);

            if (!TryMove(player, floor, nextPosition)) break;

            travelledTiles++;

            if (floor.GetEventAt(nextPosition) is not null ||
                nextPosition == floor.EntryPosition || nextPosition == floor.ExitPosition)
            {
                break;
            }

            var availableDirections = new DirectionService()
                .GetAvailableDirections(floor, nextPosition);

            if (availableDirections.Count > 2) break;
        }
        return travelledTiles;
    }

    private int Step(Player player, Floor floor, int deltaX, int deltaY)
    {
        var target = new Position(
            player.Position.X + deltaX,
            player.Position.Y + deltaY);

        return TryMove(player, floor, target) ? 1 : 0;
    }

    private bool TryMove(Player player, Floor floor, Position target)
    {
        if (!floor.IsWalkable(target)) return false;

        player.MoveTo(target);
        return true;
    }

}