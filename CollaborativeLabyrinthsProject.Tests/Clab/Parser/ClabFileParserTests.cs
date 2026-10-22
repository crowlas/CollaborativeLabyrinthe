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

        var parser = new ClabParser();

        var configuration =
            parser.Parse(source);

        Assert.Single(
            configuration.Events);
    }

    [Fact]
    public void Should_Create_Default_Entry_When_Missing()
    {
        var parser = new ClabParser();

        var configuration =
            parser.Parse(string.Empty);

        var instruction =
            Assert.IsType<DisplayTextInstruction>(
                configuration.Entry.Instructions.Single());

        Assert.Equal(ClabDefaults.EntryText, instruction.Text);
    }

    [Fact]
    public void Should_Create_Default_Exit_When_Missing()
    {
        var parser = new ClabParser();

        var configuration =
            parser.Parse(string.Empty);

        var instruction =
            Assert.IsType<DisplayTextInstruction>(
                configuration.Exit.Instructions.Single());

        Assert.Equal(ClabDefaults.ExitText, instruction.Text);
    }
}