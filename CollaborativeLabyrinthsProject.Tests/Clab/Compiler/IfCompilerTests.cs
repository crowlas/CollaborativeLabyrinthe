using CollaborativeLabyrinthsProject.Clab.Compiler;
using CollaborativeLabyrinthsProject.Clab.Model.Conditions;
using CollaborativeLabyrinthsProject.Clab.Model.Instructions;

public sealed class IfCompilerTests
{
    [Fact]
    public void Should_Create_Conditional_Goto()
    {
        var result = new ControlFlowCompiler("test").Compile(
            [new IfInstruction(new FlagCondition("has_key"), [], [])]);
        Assert.Contains(result, i => i is ConditionalGotoInstruction);
    }

    [Fact]
    public void Should_Create_End_Label()
    {
        var result = new ControlFlowCompiler("test").Compile(
            [new IfInstruction(new FlagCondition("has_key"), [], [])]);
        Assert.Contains(result, i => i is LabelInstruction);
    }
}