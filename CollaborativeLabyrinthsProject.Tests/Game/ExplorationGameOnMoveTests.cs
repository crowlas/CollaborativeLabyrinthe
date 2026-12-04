using CollaborativeLabyrinthsProject.Clab.Model.Instructions;
using CollaborativeLabyrinthsProject.Engine;
using CollaborativeLabyrinthsProject.Tests.Fakes;

public sealed class ExplorationGameOnMoveTests
{

    [Fact]
    public void Should_Prevent_Event_After_ForbidMove()
    {
        var registry = new FlagRegistry();
        var interpreter = new ClabInterpreter(registry, new FakeTextOutput());
        var moveOutcome = interpreter.Execute([new ForbidMoveInstruction()]);
        var completed = Assert.IsType<CompletedOutcome>(moveOutcome);
        Assert.True(completed.MovementForbidden);
    }

}