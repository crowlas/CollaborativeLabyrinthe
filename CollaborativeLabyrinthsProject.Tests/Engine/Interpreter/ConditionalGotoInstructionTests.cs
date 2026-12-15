using CollaborativeLabyrinthsProject.Clab.Model.Conditions;
using CollaborativeLabyrinthsProject.Clab.Model.Instructions;
using CollaborativeLabyrinthsProject.Engine;
using CollaborativeLabyrinthsProject.Tests.Fakes;

namespace CollaborativeLabyrinthsProject.Tests.Engine.Interpreter;

public sealed class ConditionalGotoInstructionTests
{
    [Fact]
    public void Should_Jump_When_Condition_Is_True()
    {
        var registry = new FlagRegistry();
        registry.Set("has_key", true);
        var output = new FakeTextOutput();

        var interpreter = new ClabInterpreter(registry, output);
        interpreter.Execute(
        [
            new ConditionalGotoInstruction(new FlagCondition("has_key"), "END"),
            new FlagAssignmentInstruction("skipped", true),
            new LabelInstruction("END")
        ]);

        Assert.False(registry.GetBool("skipped"));
    }

    [Fact]
    public void Should_Not_Jump_When_Condition_Is_False()
    {
        var registry = new FlagRegistry();
        var output = new FakeTextOutput();
        var interpreter = new ClabInterpreter(registry, output);
        interpreter.Execute(
        [
            new ConditionalGotoInstruction(new FlagCondition("has_key"), "END"),
            new FlagAssignmentInstruction("executed", true),
            new LabelInstruction("END")
        ]);

        Assert.True(registry.GetBool("executed"));
    }

    [Fact]
    public void Should_Jump_To_Target_Label()
    {
        var registry = new FlagRegistry();
        registry.Set("has_key", true);
        var output = new FakeTextOutput();

        var interpreter = new ClabInterpreter(registry, output);
        interpreter.Execute(
        [
            new ConditionalGotoInstruction(new FlagCondition("has_key"), "SUCCESS"),
            new DisplayTextInstruction("Failure"),
            new LabelInstruction("SUCCESS"),
            new DisplayTextInstruction("Success")
        ]);

        Assert.Single(output.Messages);
        Assert.Equal("Success", output.Messages[0]);
    }

    [Fact]
    public void Should_Work_With_Numeric_Conditions()
    {
        var registry = new FlagRegistry();
        registry.Set("coins", 5);
        var output = new FakeTextOutput();

        var interpreter = new ClabInterpreter(registry, output);
        interpreter.Execute(
        [
            new ConditionalGotoInstruction(new NumericCondition("coins", NumericOperator.GreaterOrEqual, 5), "SUCCESS"),
            new FlagAssignmentInstruction("failed", true),
            new LabelInstruction("SUCCESS")
        ]);

        Assert.False(registry.GetBool("failed"));
    }

    [Fact]
    public void Should_Work_With_Not_Condition()
    {
        var registry = new FlagRegistry();
        var output = new FakeTextOutput();

        var interpreter = new ClabInterpreter(registry, output);
        interpreter.Execute(
        [
            new ConditionalGotoInstruction(new NotCondition(new FlagCondition("has_key")), "SUCCESS"),
            new FlagAssignmentInstruction("failed", true),
            new LabelInstruction("SUCCESS")
        ]);

        Assert.False(registry.GetBool("failed"));
    }
}