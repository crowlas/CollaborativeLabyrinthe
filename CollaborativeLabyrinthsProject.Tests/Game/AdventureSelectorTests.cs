using CollaborativeLabyrinthsProject.Game;

namespace CollaborativeLabyrinthsProject.Tests.Game;

public sealed class AdventureSelectorTests : IDisposable
{
    private readonly string _contentDirectory;

    public AdventureSelectorTests()
    {
        _contentDirectory = Path.Combine(
            Path.GetTempPath(),
            $"CollaborativeLabyrinthsTests_{Guid.NewGuid()}");

        Directory.CreateDirectory(_contentDirectory);
    }

    public void Dispose()
    {
        if (Directory.Exists(_contentDirectory))
            Directory.Delete(_contentDirectory, recursive: true);
    }

    private void CreateAdventure(string filename)
    {
        File.WriteAllText(Path.Combine(_contentDirectory, filename), string.Empty);
    }

    private AdventureSelector CreateSelector(string input = "", TextWriter? output = null)
    {
        return new AdventureSelector(_contentDirectory, new StringReader(input), output ?? new StringWriter());
    }

    [Fact]
    public void Should_Select_Adventure_From_Argument()
    {
        CreateAdventure("test.clab");
        var selector = CreateSelector();
        var result = selector.Select(["test.clab"]);
        Assert.Equal("test.clab", result);
    }

    [Fact]
    public void Should_Add_Extension_When_Missing()
    {
        CreateAdventure("test.clab");
        var selector = CreateSelector();
        var result = selector.Select(["test"]);
        Assert.Equal("test.clab", result);
    }

    [Fact]
    public void Should_Reject_Unknown_Adventure()
    {
        CreateAdventure("test.clab");
        var selector = CreateSelector();
        var result = selector.Select(["missing.clab"]);
        Assert.Null(result);
    }

    [Fact]
    public void Should_Select_Adventure_From_Menu()
    {
        CreateAdventure("first.clab");
        CreateAdventure("second.clab");
        var selector = CreateSelector("2");
        var result = selector.Select([]);
        Assert.Equal("second.clab", result);
    }

    [Fact]
    public void Should_Retry_After_Invalid_Selection()
    {
        CreateAdventure("first.clab");
        CreateAdventure("second.clab");
        using var output = new StringWriter();
        var selector = CreateSelector("99\n2", output);
        var result = selector.Select([]);
        Assert.Equal("second.clab", result);
        Assert.Contains("Invalid selection", output.ToString());
    }

    [Fact]
    public void Should_Return_Null_When_No_Adventures_Exist()
    {
        var selector = CreateSelector();
        var result = selector.Select([]);
        Assert.Null(result);
    }

    [Fact]
    public void Should_Return_Null_When_Content_Directory_Is_Missing()
    {
        Directory.Delete(_contentDirectory);
        var selector = CreateSelector();
        var result = selector.Select([]);
        Assert.Null(result);
    }

    [Fact]
    public void Should_Return_Null_When_Input_Is_Closed()
    {
        CreateAdventure("test.clab");
        var selector = CreateSelector();
        var result = selector.Select([]);
        Assert.Null(result);
    }

    [Fact]
    public void Should_Sort_Adventures_Alphabetically()
    {
        CreateAdventure("zebra.clab");
        CreateAdventure("alpha.clab");
        CreateAdventure("middle.clab");
        var selector = CreateSelector("1");
        var result = selector.Select([]);
        Assert.Equal("alpha.clab", result);
    }

    [Fact]
    public void Should_Ignore_Non_Clab_Files()
    {
        CreateAdventure("test.clab");
        CreateAdventure("notes.txt");
        var selector = CreateSelector("1");
        var result = selector.Select([]);
        Assert.Equal("test.clab", result);
    }
}