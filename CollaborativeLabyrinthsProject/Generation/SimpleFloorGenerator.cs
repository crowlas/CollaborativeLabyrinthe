using CollaborativeLabyrinthsProject.Engine;

namespace CollaborativeLabyrinthsProject.Generation;

public sealed class SimpleFloorGenerator
{
    public Floor Generate()
    {
        var floor = new Floor(10, 10);

        for (var x = 0; x < floor.Width; x++)
        {
            for (var y = 0; y < floor.Height; y++)
            {
                floor.SetTile(
                    new Position(x, y),
                    TileType.Corridor);
            }
        }

        floor.EntryPosition = new Position(1, 1);
        floor.ExitPosition = new Position(8, 8);

        floor.Events.Add(
    new EventLocation(
        1,
        new Position(3, 3)));


        return floor;
    }

}