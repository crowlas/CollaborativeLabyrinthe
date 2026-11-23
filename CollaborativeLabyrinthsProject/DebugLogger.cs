using System.Diagnostics;

namespace CollaborativeLabyrinthsProject.Debugging;

public static class DebugLogger
{
    public static bool IsEnabled =>
#if DEBUG
        true;
#else
        false;
#endif

    [Conditional("DEBUG")]
    public static void Log(string message)
    {
        Console.WriteLine(message);
    }
}