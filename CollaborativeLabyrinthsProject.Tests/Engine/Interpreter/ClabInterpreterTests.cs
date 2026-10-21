using CollaborativeLabyrinthsProject.Clab.Model.Conditions;
using CollaborativeLabyrinthsProject.Clab.Model.Instructions;
using CollaborativeLabyrinthsProject.Engine;
using CollaborativeLabyrinthsProject.Tests.Fakes;

namespace CollaborativeLabyrinthsProject.Tests.Engine;

public sealed class ClabInterpreterTests
{
    private static (FlagRegistry Registry, FakeTextOutput Output,
    ClabInterpreter Interpreter) CreateInterpreter()
    {
        var registry = new FlagRegistry();
        var output = new FakeTextOutput();
        return (registry, output, new ClabInterpreter(registry, output));
    }


    [Fact]
    public void Should_Assign_Flag()
    {
        var (registry, _, interpreter) = CreateInterpreter();

        interpreter.Execute(
        [
            new FlagAssignmentInstruction("has_key", true)
        ]);

        Assert.True(registry.Get("has_key"));
    }

    [Fact]
    public void Should_Execute_If_True_Branch()
    {
        var (registry, _, interpreter) = CreateInterpreter();
        registry.Set("has_key", true);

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

        Assert.True(registry.Get("door_open"));
    }

    [Fact]
    public void Should_Execute_Else_Branch()
    {
        var (registry, _, interpreter) = CreateInterpreter();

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

        Assert.True(registry.Get("blocked"));
    }

    [Fact]
    public void Should_Trigger_Forbid_Move()
    {
        var (_, _, interpreter) = CreateInterpreter();

        var result = interpreter.Execute(
        [
            new ForbidMoveInstruction()
        ]);

        Assert.True(result.MovementForbidden);
    }

    [Fact]
    public void Should_Display_Text()
    {
        var (_, output, interpreter) = CreateInterpreter();

        interpreter.Execute(
        [
            new DisplayTextInstruction("Hello")
        ]);

        Assert.Contains("Hello", output.Messages);
    }
}