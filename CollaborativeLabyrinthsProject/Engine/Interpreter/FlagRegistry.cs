namespace CollaborativeLabyrinthsProject.Engine;

public sealed class FlagRegistry
{
    private readonly Dictionary<string, bool> _flags = [];

    public bool Get(string flagName)
    {
        return _flags.GetValueOrDefault(flagName, false);
    }

    public void Set(string flagName, bool value)
    {
        _flags[flagName] = value;
    }

    public IReadOnlyDictionary<string, bool> GetAll()
    {
        return _flags;
    }
}
