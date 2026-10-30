using CollaborativeLabyrinthsProject.Clab.Model.Instructions;

public sealed class TeleportInstruction : IInstruction
{
    public string Destination { get; }

    public string? Message { get; }

    public TeleportInstruction(string destination, string? message)
    {
        Destination = destination;
        Message = message;
    }
}