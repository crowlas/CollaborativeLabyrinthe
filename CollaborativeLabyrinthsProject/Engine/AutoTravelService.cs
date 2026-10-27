namespace CollaborativeLabyrinthsProject.Engine;

public sealed class AutoTravelService
{
    public int Travel(Player player, Floor floor, int deltaX, int deltaY)
    {
        var travelledTiles = 0;

        while (true)
        {
            var nextPosition = new Position(
                player.Position.X + deltaX,
                player.Position.Y + deltaY);

            if (!floor.IsWalkable(nextPosition)) { break; }

            player.MoveTo(nextPosition);
            travelledTiles++;

            if (floor.GetEventAt(player.Position) is not null) { break; }

            if (player.Position == floor.EntryPosition) { break; }

            if (player.Position == floor.ExitPosition) { break; }

            var availableDirections = new DirectionService()
                    .GetAvailableDirections(floor, player.Position);

            if (availableDirections.Count > 2) { break; }
        }
        return travelledTiles;
    }
}