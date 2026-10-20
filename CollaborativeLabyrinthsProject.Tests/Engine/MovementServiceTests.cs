using CollaborativeLabyrinthsProject.Engine;

namespace CollaborativeLabyrinthsProject.Tests.Engine;

public sealed class MovementServiceTests
{
    [Fact]
    public void Should_Move_Player()
    {
        var floor = new Floor(3, 3);

        floor.SetTile(
            new Position(1, 1),
            TileType.Corridor);

        var player =
            new Player(new Position(0, 1));

        var service =
            new MovementService();

        var result =
            service.TryMove(
                player,
                floor,
                new Position(1, 1));

        Assert.True(result);
    }

    [Fact]
    public void Should_Not_Move_Into_Wall()
    {
        var floor = new Floor(3, 3);

        floor.SetTile(
            new Position(1, 1),
            TileType.Wall);

        var player =
            new Player(new Position(0, 1));

        var service =
            new MovementService();

        var result =
            service.TryMove(
                player,
                floor,
                new Position(1, 1));

        Assert.False(result);
    }
}