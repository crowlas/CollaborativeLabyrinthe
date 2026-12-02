using CollaborativeLabyrinthsProject.Clab.Compiler;
using CollaborativeLabyrinthsProject.Clab.Model.Instructions;

public sealed class ImportResolverTests
{

    [Fact]
    public void Should_Expand_Call()
    {
        var imports = new Dictionary<string, IReadOnlyList<IInstruction>>
        { ["LIB"] = [new DisplayTextInstruction("Hello")] };
        var resolver = new ImportResolver(imports);
        var result = resolver.Resolve([new CallInstruction("LIB")]);
        Assert.Single(result);
        Assert.IsType<DisplayTextInstruction>(result[0]);
    }

    [Fact]
    public void Should_Keep_Normal_Instructions()
    {
        var resolver = new ImportResolver(new Dictionary<string, IReadOnlyList<IInstruction>>());
        var instruction = new DisplayTextInstruction("Hello");
        var result = resolver.Resolve([instruction]);
        Assert.Single(result);
        Assert.Same(instruction, result[0]);
    }

    [Fact]
    public void Should_Expand_Call_And_Keep_Surrounding_Instructions()
    {
        var imports = new Dictionary<string, IReadOnlyList<IInstruction>>
        { ["LIB"] = [new DisplayTextInstruction("Imported")] };

        var resolver = new ImportResolver(imports);

        var result = resolver.Resolve(
            [
                new DisplayTextInstruction("Before"),
                new CallInstruction("LIB"),
                new DisplayTextInstruction("After")
            ]);

        Assert.Equal(3, result.Count);
        Assert.Equal("Before", ((DisplayTextInstruction)result[0]).Text);
        Assert.Equal("Imported", ((DisplayTextInstruction)result[1]).Text);
        Assert.Equal("After", ((DisplayTextInstruction)result[2]).Text);
    }

    [Fact]
    public void Should_Expand_Nested_Calls()
    {
        var imports = new Dictionary<string, IReadOnlyList<IInstruction>>
        {
            ["A"] = [new CallInstruction("B")],
            ["B"] = [new DisplayTextInstruction("Nested")]
        };

        var resolver = new ImportResolver(imports);
        var result = resolver.Resolve([new CallInstruction("A")]);
        var instruction = Assert.Single(result);

        Assert.Equal("Nested", ((DisplayTextInstruction)instruction).Text);
    }

    [Fact]
    public void Should_Throw_For_Unknown_Call()
    {
        var resolver = new ImportResolver(new Dictionary<string, IReadOnlyList<IInstruction>>());

        Assert.Throws<InvalidOperationException>(() => resolver.Resolve(
            [new CallInstruction("UNKNOWN")]));
    }
}