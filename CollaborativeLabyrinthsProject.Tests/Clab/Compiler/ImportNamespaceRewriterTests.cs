using CollaborativeLabyrinthsProject.Clab.Compiler;
using CollaborativeLabyrinthsProject.Clab.Model.Conditions;
using CollaborativeLabyrinthsProject.Clab.Model.Instructions;

public sealed class ImportNamespaceRewriterTests
{
    [Fact]
    public void Should_Prefix_Label_Name()
    {
        var rewriter = new ImportNamespaceRewriter();
        var result = rewriter.Rewrite([new LabelInstruction("START")], "LIB");
        var label = Assert.IsType<LabelInstruction>(result.Single());

        Assert.Equal("LIB::START", label.Name);
    }

    [Fact]
    public void Should_Prefix_Goto_Target()
    {
        var rewriter = new ImportNamespaceRewriter();
        var result = rewriter.Rewrite([new GotoInstruction("END")], "LIB");
        var instruction = Assert.IsType<GotoInstruction>(result.Single());

        Assert.Equal("LIB::END", instruction.TargetLabel);
    }

    [Fact]
    public void Should_Prefix_Assigned_Variable()
    {
        var rewriter = new ImportNamespaceRewriter();
        var result = rewriter.Rewrite([new FlagAssignmentInstruction("has_key", true)], "LIB");
        var instruction = Assert.IsType<FlagAssignmentInstruction>(result.Single());

        Assert.Equal("LIB::has_key", instruction.FlagName);
    }

    [Fact]
    public void Should_Prefix_Text_Condition()
    {
        var rewriter = new ImportNamespaceRewriter();
        var result = rewriter.Rewrite(
            [new IfInstruction(new TextCondition("answer", "yes"), [], [])], "LIB");
        var ifInstruction = Assert.IsType<IfInstruction>(result.Single());
        var condition = Assert.IsType<TextCondition>(ifInstruction.Condition);

        Assert.Equal("LIB::answer", condition.FlagName);
    }

    [Fact]
    public void Should_Prefix_Empty_Condition()
    {
        var rewriter = new ImportNamespaceRewriter();
        var result = rewriter.Rewrite(
            [new IfInstruction(new EmptyCondition("answer"), [], [])], "LIB");
        var ifInstruction = Assert.IsType<IfInstruction>(result.Single());
        var condition = Assert.IsType<EmptyCondition>(ifInstruction.Condition);
        Assert.Equal("LIB::answer", condition.VariableName);
    }

    [Fact]
    public void Should_Prefix_Conditions_Inside_Not()
    {
        var rewriter = new ImportNamespaceRewriter();
        var result = rewriter.Rewrite(
            [
                new IfInstruction(
                    new NotCondition(new FlagCondition("has_key")), [], [])
            ],
            "LIB");

        var instruction = Assert.IsType<IfInstruction>(result.Single());
        var notCondition = Assert.IsType<NotCondition>(instruction.Condition);
        var flag = Assert.IsType<FlagCondition>(notCondition.InnerCondition);

        Assert.Equal("LIB::has_key", flag.FlagName);
    }
}