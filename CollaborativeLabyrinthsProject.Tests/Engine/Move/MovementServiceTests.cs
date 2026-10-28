using CollaborativeLabyrinthsProject.Engine;

namespace CollaborativeLabyrinthsProject.Tests.Engine;

public sealed class MovementServiceTests
{

    [Fact]
    public void Move_Should_Move_One_Tile_When_Command_Is_Lowercase()
    {
        var floor = new Floor(5, 1);

        for (var x = 0; x < 5; x++)
        {
            floor.SetTile(new Position(x, 0), TileType.Corridor);
        }

        var player = new Player(new Position(0, 0));
        var service = new MovementService();

        var travelledTiles = service.Move(player, floor, "e");

        Assert.Equal(1, travelledTiles);
        Assert.Equal(new Position(1, 0), player.Position);
    }

    [Fact]
    public void Move_Should_Travel_When_Command_Is_Uppercase()
    {
        var floor = new Floor(5, 1);

        for (var x = 0; x < 5; x++)
        {
            floor.SetTile(new Position(x, 0), TileType.Corridor);
        }

        var player = new Player(new Position(0, 0));
        var service = new MovementService();

        var travelledTiles = service.Move(player, floor, "E");

        Assert.Equal(4, travelledTiles);
        Assert.Equal(new Position(4, 0), player.Position);
    }

    [Fact]
    public void Move_Should_Return_Zero_For_Unknown_Command()
    {
        var floor = new Floor(5, 1);
        var player = new Player(new Position(0, 0));
        var service = new MovementService();

        var travelledTiles = service.Move(player, floor, "?");

        Assert.Equal(0, travelledTiles);
        Assert.Equal(new Position(0, 0), player.Position);
    }
}