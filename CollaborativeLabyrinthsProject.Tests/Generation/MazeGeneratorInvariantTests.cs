using CollaborativeLabyrinthsProject.Generation;

namespace CollaborativeLabyrinthsProject.Tests.Generation;

public sealed class MazeGeneratorInvariantTests
{
    [Fact]
    public void Should_Never_Create_Overlapping_Entry_And_Exit()
    {
        var generator = new MazeGenerator();
        for (var i = 0; i < 10_000; i++)
        {
            var floor = generator.Generate(21, 21, 3);
            Assert.NotEqual(floor.EntryPosition, floor.ExitPosition);
        }
    }

    [Fact]
    public void Should_Never_Place_Event_On_Entry_Or_Exit()
    {
        var generator = new MazeGenerator();
        for (var i = 0; i < 10_000; i++)
        {
            var floor = generator.Generate(21, 21, 5);

            foreach (var @event in floor.Events)
            {
                Assert.NotEqual(floor.EntryPosition, @event.Position);
                Assert.NotEqual(floor.ExitPosition, @event.Position);
            }
        }
    }

    [Fact]
    public void Should_Always_Create_Unique_Event_Positions()
    {
        var generator = new MazeGenerator();
        for (var i = 0; i < 10_000; i++)
        {
            var floor = generator.Generate(21, 21, 5);
            Assert.Equal(floor.Events.Count, floor.Events.Select(e => e.Position).Distinct().Count());
        }
    }

    [Fact]
    public void Should_Create_Different_Entry_And_Exit_With_No_Event()
    {
        var generator = new MazeGenerator();
        for (var i = 0; i < 10_000; i++)
        {
            var floor = generator.Generate(21, 21, 0);
            Assert.NotEqual(floor.EntryPosition, floor.ExitPosition);
        }
    }

    [Fact]
    public void Exit_Should_Always_Be_Reachable_From_Entry()
    {
        var generator = new MazeGenerator();
        for (var i = 0; i < 10_000; i++)
        {
            var floor = generator.Generate(21, 21, 5);
            Assert.True(ReachabilityHelper.CanReach(floor, floor.EntryPosition, floor.ExitPosition));
        }
    }

    [Fact]
    public void Every_Event_Should_Be_Reachable_From_Entry()
    {
        var generator = new MazeGenerator();
        for (var i = 0; i < 10_000; i++)
        {
            var floor = generator.Generate(21, 21, 5);
            foreach (var @event in floor.Events)
                Assert.True(ReachabilityHelper.CanReach(floor, floor.EntryPosition, @event.Position));
        }
    }
}