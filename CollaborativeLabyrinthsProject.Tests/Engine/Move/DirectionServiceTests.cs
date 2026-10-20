using CollaborativeLabyrinthsProject.Engine;

namespace CollaborativeLabyrinthsProject.Tests.Engine;

public sealed class DirectionServiceTests
{
    [Fact]
    public void Should_Return_Available_Directions()
    {
        var floor = new Floor(3, 3);

        floor.SetTile(
            new Position(1, 0),
            TileType.Corridor);

        floor.SetTile(
            new Position(1, 2),
            TileType.Corridor);

        var service = new DirectionService();

        var directions =
            service.GetAvailableDirections(
                floor,
                new Position(1, 1));

        Assert.Contains("North", directions);
        Assert.Contains("South", directions);
    }
}