namespace CollaborativeLabyrinthsProject.Engine;

public sealed class TextInterpolator
{
    public string Interpolate(string text, FlagRegistry registry)
    {
        foreach (var flag in registry.GetAll())
        {
            text = text.Replace($"${flag.Key}", flag.Value);
        }
        return text;
    }
}