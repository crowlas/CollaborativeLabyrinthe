using CollaborativeLabyrinthsProject.Engine;

namespace CollaborativeLabyrinthsProject.Tests.Engine;

public sealed class FlagRegistryTests
{
    [Fact]
    public void Should_Return_False_For_Unknown_Flag()
    {
        var registry = new FlagRegistry();

        var result = registry.Get("has_key");

        Assert.False(result);
    }

    [Fact]
    public void Should_Return_True_After_Setting_True()
    {
        var registry = new FlagRegistry();

        registry.Set("has_key", true);

        var result = registry.Get("has_key");

        Assert.True(result);
    }

    [Fact]
    public void Should_Return_False_After_Setting_False()
    {
        var registry = new FlagRegistry();

        registry.Set("has_key", false);

        var result = registry.Get("has_key");

        Assert.False(result);
    }

    [Fact]
    public void Should_Update_Existing_Flag()
    {
        var registry = new FlagRegistry();

        registry.Set("has_key", true);
        registry.Set("has_key", false);

        var result = registry.Get("has_key");

        Assert.False(result);
    }
}
