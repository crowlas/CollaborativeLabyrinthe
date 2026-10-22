using CollaborativeLabyrinthsProject.Generation;
using CollaborativeLabyrinthsProject.Engine;

namespace CollaborativeLabyrinthsProject.Tests.Generation;


public sealed class MazeGeneratorTests
{
    [Fact]
    public void Should_Create_Floor()
    {
        var generator = new MazeGenerator();

        var floor = generator.Generate(11, 5, 1);

        Assert.NotNull(floor);
    }

    [Fact]
    public void Should_Create_Requested_Size()
    {
        var generator = new MazeGenerator();

        var floor = generator.Generate(11, 5, 1);

        Assert.Equal(11, floor.Width);
        Assert.Equal(5, floor.Height);
    }

    [Fact]
    public void Should_Create_At_Least_One_Corridor()
    {
        var generator = new MazeGenerator();

        var floor = generator.Generate(11, 5, 1);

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

    [Fact]
    public void Should_Create_Event_For_Each_Definition()
    {
        var floor =
            new MazeGenerator()
                .Generate(
                    21,
                    21,
                    3);

        Assert.Equal(
            3,
            floor.Events.Count);
    }

    [Fact]
    public void Should_Create_Different_Entry_And_Exit()
    {
        var floor =
            new MazeGenerator()
                .Generate(
                    21,
                    21,
                    3);

        Assert.NotEqual(
            floor.EntryPosition,
            floor.ExitPosition);
    }

    [Fact]
    public void Should_Not_Place_Event_On_Entry_Or_Exit()
    {
        var floor =
            new MazeGenerator()
                .Generate(
                    21,
                    21,
                    3);

        foreach (var @event in floor.Events)
        {
            Assert.NotEqual(
                floor.EntryPosition,
                @event.Position);

            Assert.NotEqual(
                floor.ExitPosition,
                @event.Position);
        }
    }

    [Fact]
    public void Should_Create_Unique_Event_Positions()
    {
        var floor =
            new MazeGenerator()
                .Generate(
                    21,
                    21,
                    5);

        Assert.Equal(
            floor.Events.Count,
            floor.Events
                .Select(e => e.Position)
                .Distinct()
                .Count());
    }
}