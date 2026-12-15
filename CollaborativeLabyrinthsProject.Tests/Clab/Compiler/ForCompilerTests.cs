using CollaborativeLabyrinthsProject.Clab.Compiler;
using CollaborativeLabyrinthsProject.Clab.Model.Instructions;

public sealed class ForCompilerTests
{
    [Fact]
    public void Should_Initialize_Counter()
    {
        var result = new ControlFlowCompiler("test").Compile(
            [new ForInstruction("i", 1, 3, [])]);
        var assignment = Assert.IsType<NumericAssignmentInstruction>(result.First());
        Assert.Equal("i", assignment.FlagName);
        Assert.Equal(1, assignment.Value);
    }

    [Fact]
    public void Should_Increment_Counter()
    {
        var result = new ControlFlowCompiler("test").Compile(
            [new ForInstruction("i", 1, 3, [])]);
        Assert.Contains(result, i => i is NumericDeltaInstruction delta
            && delta.FlagName == "i" && delta.Delta == 1);
    }
}