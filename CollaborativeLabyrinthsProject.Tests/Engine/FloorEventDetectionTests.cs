using CollaborativeLabyrinthsProject.Engine;

namespace CollaborativeLabyrinthsProject.Tests.Engine;

public sealed class FloorEventDetectionTests
{
    [Fact]
    public void Should_Find_Event_At_Position()
    {
        var floor = new Floor(10, 10);

        floor.Events.Add(
            new EventLocation(
                1,
                new Position(3, 3)));

        var result =
            floor.GetEventAt(
                new Position(3, 3));

        Assert.NotNull(result);

        Assert.Equal(
            1,
            result!.EventNumber);
    }

    [Fact]
    public void Should_Return_Null_When_No_Event_Exists()
    {
        var floor = new Floor(10, 10);

        var result =
            floor.GetEventAt(
                new Position(3, 3));

        Assert.Null(result);
    }
}