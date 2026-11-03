using CollaborativeLabyrinthsProject.Clab.Language;
using CollaborativeLabyrinthsProject.Clab.Model.Conditions;

namespace CollaborativeLabyrinthsProject.Clab.Parser;

internal static class ConditionParser
{
    public static ICondition Parse(string text)
    {
        text = text.Trim();

        if (TryParseAndCondition(text, out var andCondition)) return andCondition;

        if (TryParseOrCondition(text, out var orCondition)) return orCondition;

        if (TryParseNumericCondition(text, out var numericCondition)) return numericCondition;

        if (text.StartsWith(ClabKeywords.Not))
        {
            return new NotCondition(new FlagCondition(
                text.Replace(ClabKeywords.Not, string.Empty).Trim()));
        }

        return new FlagCondition(text);
    }

    private static bool TryParseAndCondition(string text, out ICondition condition)
    {
        if (!text.Contains(ClabKeywords.And))
        {
            condition = null!;
            return false;
        }

        var parts = text.Split(ClabKeywords.And, 2, StringSplitOptions.None);
        condition = new AndCondition(Parse(parts[0]), Parse(parts[1]));
        return true;
    }

    private static bool TryParseOrCondition(string text, out ICondition condition)
    {
        if (!text.Contains(ClabKeywords.Or))
        {
            condition = null!;
            return false;
        }

        var parts = text.Split(ClabKeywords.Or, 2, StringSplitOptions.None);
        condition = new OrCondition(Parse(parts[0]), Parse(parts[1]));
        return true;
    }

    private static bool TryParseNumericCondition(string text, out ICondition condition)
    {
        if (!text.Contains(ClabKeywords.GreaterOrEqual))
        {
            condition = null!;
            return false;
        }

        var parts = text.Split(ClabKeywords.GreaterOrEqual, 2, StringSplitOptions.None);
        condition = new NumericCondition(parts[0].Trim(), int.Parse(parts[1].Trim()));
        return true;
    }
}