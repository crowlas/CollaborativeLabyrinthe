using CollaborativeLabyrinthsProject.Engine;

namespace CollaborativeLabyrinthsProject.Tests.Engine;

public sealed class FlagRegistryTests
{
    [Fact]
    public void Should_Return_False_For_Unknown_Flag()
    {
        var registry = new FlagRegistry();
        var result = registry.GetBool("has_key");

        Assert.False(result);
    }

    [Fact]
    public void Should_Return_True_After_Setting_True()
    {
        var registry = new FlagRegistry();
        registry.Set("has_key", true);

        var result = registry.GetBool("has_key");
        Assert.True(result);
    }

    [Fact]
    public void Should_Return_False_After_Setting_False()
    {
        var registry = new FlagRegistry();
        registry.Set("has_key", false);

        var result = registry.GetBool("has_key");
        Assert.False(result);
    }

    [Fact]
    public void Should_Update_Existing_Flag()
    {
        var registry = new FlagRegistry();
        registry.Set("has_key", true);
        registry.Set("has_key", false);

        var result = registry.GetBool("has_key");
        Assert.False(result);
    }

    [Fact]
    public void Should_Store_And_Read_Boolean()
    {
        var registry = new FlagRegistry();
        registry.Set("has_key", true);

        Assert.True(registry.GetBool("has_key"));
    }

    [Fact]
    public void Should_Store_And_Read_Integer()
    {
        var registry = new FlagRegistry();
        registry.Set("coins", 5);

        Assert.Equal(5, registry.GetInt("coins"));
    }

    [Fact]
    public void Should_Return_Zero_For_Missing_Integer()
    {
        var registry = new FlagRegistry();

        Assert.Equal(0, registry.GetInt("unknown"));
    }

}