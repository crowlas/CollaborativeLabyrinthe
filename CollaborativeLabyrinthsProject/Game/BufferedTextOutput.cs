namespace CollaborativeLabyrinthsProject.Engine;

public sealed class BufferedTextOutput : ITextOutput
{
    private readonly List<string> _messages = [];

    public void WriteLine(string text)
    {
        _messages.Add(text);
    }

    public IReadOnlyList<string> Consume()
    {
        var messages = _messages.ToList();

        _messages.Clear();

        return messages;
    }
}