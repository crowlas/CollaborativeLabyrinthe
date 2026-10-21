using CollaborativeLabyrinthsProject.Clab.Language;
using CollaborativeLabyrinthsProject.Clab.Model.Conditions;

namespace CollaborativeLabyrinthsProject.Clab.Parser;

internal static class ConditionParser
{
    public static ICondition Parse(string text)
    {
        text = text.Trim();

        if (text.StartsWith($"{ClabKeywords.Not} "))
        {
            return new NotCondition(
                new FlagCondition(
                    text.Replace(
                        $"{ClabKeywords.Not} ",
                        "")));
        }

        return new FlagCondition(text);
    }
}