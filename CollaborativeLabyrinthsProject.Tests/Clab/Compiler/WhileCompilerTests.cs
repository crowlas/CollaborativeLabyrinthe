using CollaborativeLabyrinthsProject.Clab.Compiler;
using CollaborativeLabyrinthsProject.Clab.Model.Conditions;
using CollaborativeLabyrinthsProject.Clab.Model.Instructions;

public sealed class WhileCompilerTests
{
    [Fact]
    public void Should_Create_Loop_Back_Goto()
    {
        var result = new ControlFlowCompiler("test").Compile(
            [new WhileInstruction(new FlagCondition("repeat"), [])]);
        Assert.True(result.Count(i => i is GotoInstruction) >= 1);
    }
}