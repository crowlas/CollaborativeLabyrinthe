using CollaborativeLabyrinthsProject.Clab.Model.Instructions;

namespace CollaborativeLabyrinthsProject.Clab.Model;

public record BlockDefinition(IReadOnlyList<IInstruction> Instructions);