namespace CollaborativeLabyrinthsProject.Clab.Model;

public sealed class TextConfiguration
{
    private readonly IReadOnlyDictionary<string, string> _values;

    public TextConfiguration(IReadOnlyDictionary<string, string>? values = null)
    {
        _values = values ?? new Dictionary<string, string>();
    }

    public string Get(string key, string defaultValue)
    {
        return _values.TryGetValue(key, out var value) ? value : defaultValue;
    }

    public string GetDirectionLabel(string direction)
    {
        return direction switch
        {
            "North" => Get("NORTH_LABEL", "North"),
            "South" => Get("SOUTH_LABEL", "South"),
            "East" => Get("EAST_LABEL", "East"),
            "West" => Get("WEST_LABEL", "West"),
            _ => direction
        };
    }

    public string Format(string key, string defaultValue,
        IReadOnlyDictionary<string, string> replacements)
    {
        var value = Get(key, defaultValue);
        foreach (var replacement in replacements)
            value = value.Replace($"{{{replacement.Key}}}", replacement.Value);
        return value;
    }
}
