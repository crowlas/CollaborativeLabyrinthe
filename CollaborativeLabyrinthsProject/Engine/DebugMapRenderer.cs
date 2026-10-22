namespace CollaborativeLabyrinthsProject.Engine;

public sealed class DebugMapRenderer
{
    public string Render(Floor floor, Position playerPosition)
    {
        var lines = new List<string>();

        for (var y = 0; y < floor.Height; y++)
        {
            var line = "";

            for (var x = 0; x < floor.Width; x++)
            {
                var position = new Position(x, y);

                if (position == playerPosition)
                {
                    line += "P";
                }
                else if (position == floor.EntryPosition)
                {
                    line += "S";
                }
                else if (position == floor.ExitPosition)
                {
                    line += "X";
                }
                else
                {
                    var eventLocation =
                        floor.Events
                            .FirstOrDefault(
                                e => e.Position == position);

                    if (eventLocation is not null)
                    {
                        line += eventLocation.EventNumber.ToString();
                    }
                    else
                    {
                        line += floor.GetTile(position) switch
                        {
                            TileType.Corridor => ".",
                            TileType.Wall => "#",
                            _ => "?"
                        };
                    }
                }
            }

            lines.Add(line);
        }

        return string.Join(Environment.NewLine, lines);
    }
}