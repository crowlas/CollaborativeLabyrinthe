using CollaborativeLabyrinthsProject.Clab.Model.Instructions;

namespace CollaborativeLabyrinthsProject.Clab.Parser;

/// <summary>
/// Parses a CLAB instruction library.
///
/// Unlike <see cref="ClabParser"/>, this parser does not expect
/// ENTRY, EVENT or EXIT sections. The file is interpreted as a
/// flat list of reusable instructions intended to be imported
/// through the IMPORT/CALL mechanism.
///
/// The current implementation delegates instruction parsing to
/// <see cref="InstructionBlockParser"/>, but the class is kept
/// separate because imported files may later require additional
/// processing such as:
///
/// - variable namespacing
/// - label namespacing
/// - import-specific validation
/// - library metadata
///
/// Keeping a dedicated parser makes these future extensions
/// explicit without impacting the parsing of regular CLAB files.
/// </summary>
public sealed class ClabInstructionFileParser
{
    public IReadOnlyList<IInstruction> Parse(string source)
    {
        var context = new ParserContext(source.Split(Environment.NewLine, StringSplitOptions.None));
        return InstructionBlockParser.Parse(context);
    }
}