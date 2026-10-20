using CollaborativeLabyrinthsProject.Clab.Model.Conditions;
using CollaborativeLabyrinthsProject.Clab.Model.Instructions;
using CollaborativeLabyrinthsProject.Engine;

namespace CollaborativeLabyrinthsProject.Tests.Engine;

public sealed class ClabInterpreterTests
{
    [Fact]
    public void Should_Assign_Flag()
    {
        var registry = new FlagRegistry();

        var interpreter =
            new ClabInterpreter(registry);

        interpreter.Execute(
        [
            new FlagAssignmentInstruction(
                "has_key",
                true)
        ]);

        Assert.True(
            registry.Get("has_key"));
    }

    [Fact]
    public void Should_Execute_If_True_Branch()
    {
        var registry = new FlagRegistry();
        registry.Set("has_key", true);

        var interpreter =
            new ClabInterpreter(registry);

        interpreter.Execute(
        [
            new IfInstruction(
                new FlagCondition("has_key"),
                [
                    new FlagAssignmentInstruction(
                        "door_open",
                        true)
                ],
                [])
        ]);

        Assert.True(
            registry.Get("door_open"));
    }

    [Fact]
    public void Should_Execute_Else_Branch()
    {
        var registry = new FlagRegistry();

        var interpreter =
            new ClabInterpreter(registry);

        interpreter.Execute(
        [
            new IfInstruction(
                new FlagCondition("has_key"),
                [],
                [
                    new FlagAssignmentInstruction(
                        "blocked",
                        true)
                ])
        ]);

        Assert.True(
            registry.Get("blocked"));
    }

    [Fact]
    public void Should_Trigger_Forbid_Move()
    {
        var registry = new FlagRegistry();

        var interpreter =
            new ClabInterpreter(registry);

        var result = interpreter.Execute(
        [
            new ForbidMoveInstruction()
        ]);

        Assert.True(result.MovementForbidden);
    }
}