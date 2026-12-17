using CollaborativeLabyrinthsProject.Clab.Compiler;
using CollaborativeLabyrinthsProject.Clab.Model.Conditions;
using CollaborativeLabyrinthsProject.Clab.Model.Instructions;
using CollaborativeLabyrinthsProject.Engine;
using CollaborativeLabyrinthsProject.Tests.Fakes;

namespace CollaborativeLabyrinthsProject.Tests.Engine;

public sealed class ClabInterpreterTests
{
    private static (FlagRegistry Registry, FakeTextOutput Output, ClabInterpreter Interpreter) CreateInterpreter()
    {
        var registry = new FlagRegistry();
        var output = new FakeTextOutput();
        return (registry, output, new ClabInterpreter(registry, output));
    }

    [Fact]
    public void Should_Assign_Flag()
    {
        var (registry, _, interpreter) = CreateInterpreter();
        interpreter.Execute([new FlagAssignmentInstruction("has_key", true)]);
        Assert.True(registry.GetBool("has_key"));
    }

    [Fact]
    public void Should_Execute_If_True_Branch()
    {
        var (registry, _, interpreter) = CreateInterpreter();
        registry.Set("has_key", true);
        interpreter.Execute(new ControlFlowCompiler("test").Compile(
        [
            new IfInstruction(new FlagCondition("has_key"),
                [new FlagAssignmentInstruction("door_open", true)], [])
        ]));
        Assert.True(registry.GetBool("door_open"));
    }

    [Fact]
    public void Should_Execute_Else_Branch()
    {
        var (registry, _, interpreter) = CreateInterpreter();
        interpreter.Execute(new ControlFlowCompiler("test").Compile(
        [
            new IfInstruction(new FlagCondition("has_key"),
                [], [new FlagAssignmentInstruction("blocked", true)])
        ]));
        Assert.True(registry.GetBool("blocked"));
    }

    [Fact]
    public void Should_Trigger_Forbid_Move()
    {
        var (_, _, interpreter) = CreateInterpreter();
        var result = interpreter.Execute([new ForbidMoveInstruction()]);
        Assert.IsType<ForbidMoveOutcome>(result);
    }

    [Fact]
    public void Should_Display_Text()
    {
        var (_, output, interpreter) = CreateInterpreter();
        interpreter.Execute([new DisplayTextInstruction("Hello")]);
        Assert.Contains("Hello", output.Messages);
    }

    [Fact]
    public void Should_Assign_Numeric_Value()
    {
        var (registry, _, interpreter) = CreateInterpreter();
        interpreter.Execute([new NumericAssignmentInstruction("coins", 5)]);
        Assert.Equal(5, registry.GetInt("coins"));
    }
    [Fact]
    public void Should_Execute_If_When_Numeric_Condition_Is_True()
    {
        var (registry, _, interpreter) = CreateInterpreter();
        registry.Set("coins", 5);
        interpreter.Execute(new ControlFlowCompiler("test").Compile(
        [
            new IfInstruction(new NumericCondition("coins", NumericOperator.GreaterOrEqual, 5),
                [new FlagAssignmentInstruction("can_buy", true)], [])
        ]));
        Assert.True(registry.GetBool("can_buy"));
    }

    [Fact]
    public void Should_Execute_Else_When_Numeric_Condition_Is_False()
    {
        var (registry, _, interpreter) = CreateInterpreter();
        registry.Set("coins", 2);
        interpreter.Execute(new ControlFlowCompiler("test").Compile(
        [
            new IfInstruction(new NumericCondition("coins", NumericOperator.GreaterOrEqual, 5),
            [], [new FlagAssignmentInstruction("too_poor", true)])
        ]));
        Assert.True(registry.GetBool("too_poor"));
    }

    [Fact]
    public void Should_End_Exploration_Immediately()
    {
        var (registry, output, interpreter) = CreateInterpreter();
        var outcome = interpreter.Execute(
        [
        new DisplayTextInstruction("Game Over."),
        new EndExplorationInstruction(),
        new DisplayTextInstruction("Should not appear")
        ]);

        Assert.IsType<EndExplorationOutcome>(outcome);
        Assert.Contains("Game Over.", output.Messages);
        Assert.DoesNotContain("Should not appear", output.Messages);
    }

    [Fact]
    public void Should_Stop_Execution_When_Movement_Is_Forbidden()
    {
        var (registry, output, interpreter) = CreateInterpreter();

        var outcome = interpreter.Execute(
        [
        new DisplayTextInstruction("Movement forbidden"),
        new ForbidMoveInstruction(),
        new DisplayTextInstruction("Should not appear"),
        new EndExplorationInstruction()
        ]);

        Assert.IsType<ForbidMoveOutcome>(outcome);
        Assert.Contains("Movement forbidden", output.Messages);
        Assert.DoesNotContain("Should not appear", output.Messages);
    }
}