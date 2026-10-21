using CollaborativeLabyrinthsProject.Engine;

namespace CollaborativeLabyrinthsProject.Tests.Fakes;

public sealed class FakeTextOutput : ITextOutput
{
    public List<string> Messages { get; } = [];

    public void WriteLine(string text)
    {
        Messages.Add(text);
    }
}