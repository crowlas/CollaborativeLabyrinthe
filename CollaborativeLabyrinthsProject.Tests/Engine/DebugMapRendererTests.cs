using CollaborativeLabyrinthsProject.Engine;

namespace CollaborativeLabyrinthsProject.Tests.Engine;

public class DebugMapRendererTests
{
    [Fact]
    public void Should_Render_Player()
    {
        var floor = new Floor(3, 3);

        for (var x = 0; x < 3; x++)
        {
            for (var y = 0; y < 3; y++)
            {
                floor.SetTile(
                    new Position(x, y),
                    TileType.Corridor);
            }
        }

        var renderer = new DebugMapRenderer();

        var map = renderer.Render(
            floor,
            new Position(1, 1));

        Assert.Contains('P', map);
    }
}