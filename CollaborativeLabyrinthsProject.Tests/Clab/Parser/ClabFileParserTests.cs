using CollaborativeLabyrinthsProject.Clab.Language;
using CollaborativeLabyrinthsProject.Clab.Model.Instructions;
using CollaborativeLabyrinthsProject.Clab.Parser;

namespace CollaborativeLabyrinthsProject.Tests.Clab.Parser;

public sealed class ClabFileParserTests
{
    [Fact]
    public void Should_Parse_File()
    {
        var source =
"""
ENTRY

Hello

EVENT 1

Event text

EXIT

Goodbye
""";

        var configuration = ClabParser.Parse(source);
        Assert.Equal(3, configuration.Events.Count);
    }

    [Fact]
    public void Should_Create_Default_Entry_When_Missing()
    {
        var configuration = ClabParser.Parse(string.Empty);
        var instruction = Assert.IsType<DisplayTextInstruction>(
            configuration.Entry.Instructions.Single());

        Assert.Equal(ClabDefaultsTexts.EntryText, instruction.Text);
    }

    [Fact]
    public void Should_Create_Default_Exit_When_Missing()
    {
        var configuration = ClabParser.Parse(string.Empty);
        var instruction = Assert.IsType<DisplayTextInstruction>(
            configuration.Exit.Instructions.Single());

        Assert.Equal(ClabDefaultsTexts.ExitText, instruction.Text);
    }
}