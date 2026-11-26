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

            NotCondition not =>
                new NotCondition(RewriteCondition(not.InnerCondition, nameSpace)),

            _ => condition
        };
    }

    private static string Prefix(string nameSpace, string name)
    {
        return $"{nameSpace}::{name}";
    }
}