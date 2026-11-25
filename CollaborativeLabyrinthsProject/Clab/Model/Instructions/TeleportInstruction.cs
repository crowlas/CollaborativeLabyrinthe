namespace CollaborativeLabyrinthsProject.Clab.Model.Instructions;

public sealed class TeleportInstruction : IInstruction
{
    public string Destination { get; }

    public TeleportInstruction(string destination)
    {
        Destination = destination;
    }
}