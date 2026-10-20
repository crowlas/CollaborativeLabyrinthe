using CollaborativeLabyrinthsProject.Generation;
using CollaborativeLabyrinthsProject.Engine;

namespace CollaborativeLabyrinthsProject.Tests.Generation;


public sealed class MazeGeneratorTests
{
    [Fact]
    public void Should_Create_Floor()
    {
        var generator = new MazeGenerator();

        var floor = generator.Generate(21, 21);

        Assert.NotNull(floor);
    }

    [Fact]
    public void Should_Create_Requested_Size()
    {
        var generator = new MazeGenerator();

        var floor = generator.Generate(21, 21);

        Assert.Equal(21, floor.Width);
        Assert.Equal(21, floor.Height);
    }

    [Fact]
    public void Should_Create_At_Least_One_Corridor()
    {
        var generator = new MazeGenerator();

        var floor = generator.Generate(21, 21);

        var corridorCount = 0;

        for (var x = 0; x < floor.Width; x++)
        {
            for (var y = 0; y < floor.Height; y++)
            {
                if (floor.GetTile(
                        new Position(x, y))
                    == TileType.Corridor)
                {
                    corridorCount++;
                }
            }
        }

        Assert.True(corridorCount > 0);
    }
}