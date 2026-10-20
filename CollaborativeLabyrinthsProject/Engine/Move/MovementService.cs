namespace CollaborativeLabyrinthsProject.Engine;

public sealed class MovementService
{
    public bool TryMove(
        Player player,
        Floor floor,
        Position target)
    {
        if (!floor.IsWalkable(target))
        {
            return false;
        }

        player.MoveTo(target);

        return true;
    }
}