namespace CollaborativeLabyrinthsProject.Engine;

public sealed class ConsoleTextOutput : ITextOutput
{
    public void WriteLine(string text)
    {
        Console.WriteLine(text);
    }
}