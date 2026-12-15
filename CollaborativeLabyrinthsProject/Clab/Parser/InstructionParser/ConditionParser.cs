using CollaborativeLabyrinthsProject.Clab.Language;
using CollaborativeLabyrinthsProject.Clab.Model.Conditions;

namespace CollaborativeLabyrinthsProject.Clab.Parser;

internal static class ConditionParser
{
    private static readonly (string Symbol, NumericOperator Operator)[] NumericOperators =
    [
        (ClabOperators.GreaterOrEqual, NumericOperator.GreaterOrEqual),
        (ClabOperators.LessOrEqual, NumericOperator.LessOrEqual),
        (ClabOperators.Greater, NumericOperator.Greater),
        (ClabOperators.Less, NumericOperator.Less)
    ];

    public static ICondition Parse(string text)
    {
        text = text.Trim();

        if (text.StartsWith(ClabKeywords.Not))
        {
            var innerCondition = text.Replace(ClabKeywords.Not, string.Empty).Trim();
            return new NotCondition(Parse(innerCondition));
        }

        var andCondition = ParseBinaryCondition(text,
            ClabOperators.And, (left, right) => new AndCondition(left, right));

        if (andCondition is not null) return andCondition;

        var orCondition = ParseBinaryCondition(text,
            ClabOperators.Or, (left, right) => new OrCondition(left, right));

        if (orCondition is not null) return orCondition;

        if (TrySplit(text, ClabOperators.Equal, out var left, out var right))
            return new TextCondition(left.Trim(), right.Trim());

        var numericCondition = ParseNumericCondition(text);

        if (numericCondition is not null) return numericCondition;

        if (text.StartsWith(ClabKeywords.Empty))
            return new EmptyCondition(text.Replace(ClabKeywords.Empty, string.Empty));

        return new FlagCondition(text);
    }

    private static ICondition? ParseBinaryCondition(string text, string separator,
        Func<ICondition, ICondition, ICondition> factory)
    {
        if (!TrySplit(text, separator, out var left, out var right)) return null;
        return factory(Parse(left), Parse(right));
    }

    private static ICondition? ParseNumericCondition(string text)
    {
        foreach (var (symbol, numericOperator) in NumericOperators)
        {
            if (!TrySplit(text, symbol, out var left, out var right)) continue;
            return new NumericCondition(left.Trim(), numericOperator, int.Parse(right.Trim()));
        }
        return null;
    }

    private static bool TrySplit(string text, string separator, out string left, out string right)
    {
        if (!text.Contains(separator))
        {
            left = string.Empty;
            right = string.Empty;
            return false;
        }
        var parts = text.Split(separator, 2, StringSplitOptions.None);
        left = parts[0];
        right = parts[1];
        return true;
    }
}