using CollaborativeLabyrinthsProject.Game;

var contentDirectory = Path.Combine(
    AppContext.BaseDirectory,
    "Content");

var selector = new AdventureSelector(contentDirectory);

var selectedAdventure = selector.Select(args);

if (selectedAdventure is null)
    return;

new ExplorationGame(selectedAdventure).Run();