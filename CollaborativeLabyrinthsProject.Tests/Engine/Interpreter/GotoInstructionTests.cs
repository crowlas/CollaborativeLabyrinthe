using CollaborativeLabyrinthsProject.Clab.Model.Instructions;
using CollaborativeLabyrinthsProject.Engine;
using CollaborativeLabyrinthsProject.Tests.Fakes;

namespace CollaborativeLabyrinthsProject.Tests.Engine.Interpreter;

public sealed class GotoInstructionTests
{
    [Fact]
    public void Should_Jump_To_Label()
    {
        var registry = new FlagRegistry();
        var output = new FakeTextOutput();

        var interpreter = new ClabInterpreter(registry, output);
        interpreter.Execute(
        [
            new GotoInstruction("END"),
            new FlagAssignmentInstruction("executed", true),
            new LabelInstruction("END")
        ]);

        Assert.False(registry.GetBool("executed"));
    }

    [Fact]
    public void Should_Execute_Instructions_After_Target_Label()
    {
        var registry = new FlagRegistry();
        var output = new FakeTextOutput();

        var interpreter = new ClabInterpreter(registry, output);
        interpreter.Execute(
        [
            new GotoInstruction("END"),
            new FlagAssignmentInstruction("skipped", true),
            new LabelInstruction("END"),
            new FlagAssignmentInstruction("executed", true)
        ]);

        Assert.False(registry.GetBool("skipped"));
        Assert.True(registry.GetBool("executed"));
    }

    [Fact]
    public void Should_Jump_Forward_To_Display_Text()
    {
        var registry = new FlagRegistry();
        var output = new FakeTextOutput();

        var interpreter = new ClabInterpreter(registry, output);
        interpreter.Execute(
        [
            new GotoInstruction("END"),
            new DisplayTextInstruction("This should not be displayed"),
            new LabelInstruction("END"),
            new DisplayTextInstruction("Success")
        ]);

        Assert.Single(output.Messages);
        Assert.Equal("Success", output.Messages[0]);
    }
}