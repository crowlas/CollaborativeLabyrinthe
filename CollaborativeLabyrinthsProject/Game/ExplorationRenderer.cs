using CollaborativeLabyrinthsProject.Clab.Language;
using CollaborativeLabyrinthsProject.Debugging;
using CollaborativeLabyrinthsProject.Engine;
using CollaborativeLabyrinthsProject.Clab.Model;

namespace CollaborativeLabyrinthsProject.Game;

public sealed class ExplorationRenderer
{
    private TextConfiguration _text = new();

    public void SetTextConfiguration(TextConfiguration text)
    {
        _text = text;
    }

    public void Render(ViewMode viewMode, Floor floor, Position playerPosition,
        FlagRegistry registry, BufferedTextOutput output, string? movementFeedback)
    {
        DebugLogger.Log("##########################");
        if (!DebugLogger.IsEnabled) Console.Clear();
        Console.WriteLine();

        switch (viewMode)
        {
            case ViewMode.Map:
                RenderMap(floor, playerPosition);
                break;

            case ViewMode.Flags:
                RenderFlags(registry);
                break;

            case ViewMode.Teleport:
                RenderTeleport(output);
                break;

            case ViewMode.Input:
                RenderInput(output);
                break;

            default:
                RenderExploration(floor, playerPosition, output, movementFeedback);
                break;
        }
    }

    private void RenderTeleport(BufferedTextOutput output)
    {
        DisplayBufferedMessages(output);
        Console.WriteLine();
        PressToReturn();
    }

    private void RenderInput(BufferedTextOutput output)
    {
        DisplayBufferedMessages(output);
        Console.WriteLine();
        Console.Write("> ");
    }

    private void RenderExploration(Floor floor, Position playerPosition,
        BufferedTextOutput output, string? movementFeedback)
    {
        DisplayBufferedMessages(output);

        if (!string.IsNullOrWhiteSpace(movementFeedback))
        {
            Console.WriteLine(movementFeedback);
            Console.WriteLine();
        }
        RenderPassages(floor, playerPosition);
        Console.WriteLine();
        Console.Write("> ");
    }

    private void RenderPassages(Floor floor, Position playerPosition)
    {
        Console.WriteLine(_text.Get("PASSAGES", ClabDefaultsTexts.Passages));
        foreach (var direction in new DirectionService().GetAvailableDirections(floor, playerPosition))
            Console.WriteLine($"- {_text.GetDirectionLabel(direction)}");
    }

    private void RenderMap(Floor floor, Position playerPosition)
    {
        if (!DebugLogger.IsEnabled) return;
        Console.WriteLine(new DebugMapRenderer().Render(floor, playerPosition));
        PressToReturn();
    }

    private void RenderFlags(FlagRegistry registry)
    {
        foreach (var flag in registry.GetAll())
            Console.WriteLine($"{flag.Key} = {flag.Value}");
        PressToReturn();
    }

    private void PressToReturn()
    {
        Console.WriteLine();
        Console.WriteLine(_text.Get("PRESS_ENTER_TO_RETURN",
            ClabDefaultsTexts.PressEnterToReturn));
        Console.WriteLine();
        Console.Write("> ");
    }

    public static void DisplayBufferedMessages(BufferedTextOutput output)
    {
        var messages = output.Consume();
        foreach (var message in messages) Console.WriteLine(message);
        if (messages.Count > 0) Console.WriteLine();
    }
}