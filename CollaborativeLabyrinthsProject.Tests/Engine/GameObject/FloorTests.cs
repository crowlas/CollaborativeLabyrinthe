using CollaborativeLabyrinthsProject.Engine;

namespace CollaborativeLabyrinthsProject.Tests.Engine;

public sealed class FloorTests
{
    [Fact]
    public void Corridor_Should_Be_Walkable()
    {
        var floor = new Floor(3, 3);

        floor.SetTile(
            new Position(1, 1),
            TileType.Corridor);

        Assert.True(
            floor.IsWalkable(
                new Position(1, 1)));
    }

    [Fact]
    public void Wall_Should_Not_Be_Walkable()
    {
        var floor = new Floor(3, 3);

        floor.SetTile(
            new Position(1, 1),
            TileType.Wall);

        Assert.False(
            floor.IsWalkable(
                new Position(1, 1)));
    }

    [Fact]
    public void Outside_Position_Should_Not_Be_Walkable()
    {
        var floor = new Floor(3, 3);

        Assert.False(
            floor.IsWalkable(
                new Position(-1, 0)));
    }

    [Fact]
    public void Should_Detect_Event_At_Position()
    {
        var floor = new Floor(10, 10);

        floor.Events.Add(
            new EventLocation(
                1,
                new Position(3, 3)));

        var eventNumber =
            floor.GetEventNumberAt(
                new Position(3, 3));

        Assert.Equal(1, eventNumber);
    }
}