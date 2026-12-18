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

    [Fact]
    public void Should_Use_Custom_Default_Text()
    {
        var source =
"""
TEXT
ENTRY = Welcome to the crypt
EXIT = The crypt is behind you
PASSAGES = Tunnels
NORTH_LABEL = Nord
FIRST_VISIT = You discover room {eventNumber}
REVISIT = Room {eventNumber} is familiar
""";

        var configuration = ClabParser.Parse(source);

        Assert.Equal("Welcome to the crypt",
            Assert.IsType<DisplayTextInstruction>(
                configuration.Entry.Instructions.Single()).Text);
        Assert.Equal("The crypt is behind you",
            Assert.IsType<DisplayTextInstruction>(
                configuration.Exit.Instructions.Single()).Text);
        Assert.Equal("Tunnels", configuration.Text.Get("PASSAGES", ""));
        Assert.Equal("Nord", configuration.Text.GetDirectionLabel("North"));
        Assert.Equal("South", configuration.Text.GetDirectionLabel("South"));
        Assert.Equal("You discover room 3",
            configuration.Text.Format("FIRST_VISIT", "",
                new Dictionary<string, string> { ["eventNumber"] = "3" }));
    }
}