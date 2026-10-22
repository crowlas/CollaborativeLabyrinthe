namespace CollaborativeLabyrinthsProject.Engine;

public sealed class Player
{
    public Position Position { get; private set; }

    public Player(Position position)
    {
        Position = position;
    }

    public void MoveTo(Position position)
    {
        Position = position;
    }

}