namespace CollaborativeLabyrinthsProject.Clab.Parser;

internal sealed class ParserContext
{
    public string[] Lines { get; }

    public int Index { get; private set; }

    public bool EndOfFile => Index >= Lines.Length;

    public string CurrentLine
    {
        get
        {
            if (EndOfFile)
            {
                throw new InvalidOperationException(
                    "Cannot access CurrentLine after reaching end of file.");
            }

            return Lines[Index].Trim();
        }
    }

    public ParserContext(string[] lines) { Lines = lines; }

    public void Next() { Index++; }

    public bool IsCurrentLineEmpty()
    {
        return string.IsNullOrWhiteSpace(CurrentLine);
    }
}