using CollaborativeLabyrinthsProject.Clab.Language;
using CollaborativeLabyrinthsProject.Clab.Model.Conditions;

namespace CollaborativeLabyrinthsProject.Clab.Parser;

internal static class ConditionParser
{
    public static ICondition Parse(string text)
    {
        text = text.Trim();

        if (text.Contains(" AND "))
        {
            var parts = text.Split(" AND ", StringSplitOptions.None);
            return new AndCondition(Parse(parts[0]), Parse(parts[1]));
        }

        if (text.Contains(" OR "))
        {
            var parts = text.Split(" OR ", StringSplitOptions.None);
            return new OrCondition(Parse(parts[0]), Parse(parts[1]));
        }

        if (text.Contains(">="))
        {
            var parts = text.Split(">=");
            return new NumericCondition(parts[0].Trim(), int.Parse(parts[1].Trim()));
        }

        if (text.StartsWith($"{ClabKeywords.Not} "))
        {
            return new NotCondition(new FlagCondition(
                text.Replace($"{ClabKeywords.Not} ", "")));
        }

        return new FlagCondition(text);
    }
}