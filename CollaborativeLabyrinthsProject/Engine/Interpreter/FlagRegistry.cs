namespace CollaborativeLabyrinthsProject.Engine;

public sealed class FlagRegistry
{
    private readonly Dictionary<string, string> _flags = [];

    public bool GetBool(string flagName)
    {
        return bool.TryParse(
            _flags.GetValueOrDefault(flagName), out var value) && value;
    }

    public int GetInt(string flagName)
    {
        return int.TryParse(
            _flags.GetValueOrDefault(flagName), out var value) ? value : 0;
    }

    public void Set(string flagName, bool value)
    {
        Set(flagName, value.ToString());
    }

    public void Set(string flagName, int value)
    {
        Set(flagName, value.ToString());
    }

    public void Set(string flagName, string value)
    {
        _flags[flagName] = value;
    }

    public IReadOnlyDictionary<string, string> GetAll()
    {
        return _flags;
    }

    public string GetText(string flagName)
    {
        return _flags.GetValueOrDefault(flagName, string.Empty);
    }

    public bool Contains(string flagName)
    {
        return _flags.ContainsKey(flagName);
    }

}