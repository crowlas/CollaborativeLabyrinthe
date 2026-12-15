using CollaborativeLabyrinthsProject.Clab.Model.Conditions;
using CollaborativeLabyrinthsProject.Clab.Model.Instructions;

namespace CollaborativeLabyrinthsProject.Clab.Compiler;

public sealed class ImportNamespaceRewriter
{
    public IReadOnlyList<IInstruction> Rewrite(
        IReadOnlyList<IInstruction> instructions, string nameSpace)
    {
        return instructions.Select(i => RewriteInstruction(i, nameSpace)).ToList();
    }

    private IInstruction RewriteInstruction(IInstruction instruction, string nameSpace)
    {
        return instruction switch
        {
            LabelInstruction label =>
                new LabelInstruction(Prefix(nameSpace, label.Name)),

            GotoInstruction jump =>
                new GotoInstruction(Prefix(nameSpace, jump.TargetLabel)),

            AskPlayerInputInstruction ask =>
                new AskPlayerInputInstruction(Prefix(nameSpace, ask.VariableName)),

            FlagAssignmentInstruction assign =>
                new FlagAssignmentInstruction(Prefix(nameSpace, assign.FlagName), assign.Value),

            NumericAssignmentInstruction assign =>
                new NumericAssignmentInstruction(Prefix(nameSpace, assign.FlagName), assign.Value),

            NumericDeltaInstruction delta =>
                new NumericDeltaInstruction(Prefix(nameSpace, delta.FlagName), delta.Delta),

            TextAssignmentInstruction text =>
                new TextAssignmentInstruction(Prefix(nameSpace, text.FlagName), text.Value),

            IfInstruction ifInstruction =>
                new IfInstruction(RewriteCondition(ifInstruction.Condition, nameSpace),
                    Rewrite(ifInstruction.TrueInstructions, nameSpace),
                    Rewrite(ifInstruction.FalseInstructions, nameSpace)),

            _ => instruction
        };
    }

    private ICondition RewriteCondition(ICondition condition, string nameSpace)
    {
        return condition switch
        {
            FlagCondition flag =>
                new FlagCondition(Prefix(nameSpace, flag.FlagName)),

            TextCondition text =>
                new TextCondition(Prefix(nameSpace, text.FlagName), text.ExpectedValue),

            NumericCondition numeric =>
                new NumericCondition(Prefix(nameSpace, numeric.FlagName), numeric.Operator, numeric.Value),

            EmptyCondition empty =>
                new EmptyCondition(Prefix(nameSpace, empty.VariableName)),

            NotCondition not =>
                new NotCondition(RewriteCondition(not.InnerCondition, nameSpace)),

            AndCondition and =>
                new AndCondition(RewriteCondition(and.Left, nameSpace), RewriteCondition(and.Right, nameSpace)),

            OrCondition or =>
                new OrCondition(RewriteCondition(or.Left, nameSpace), RewriteCondition(or.Right, nameSpace)),

            _ => condition
        };
    }

    private static string Prefix(string nameSpace, string name)
    {
        return $"{nameSpace}::{name}";
    }
}