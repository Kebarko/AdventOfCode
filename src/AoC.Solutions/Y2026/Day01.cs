using KE.AoC.Core.Solution;

namespace KE.AoC.Solutions.Y2026;

/// <summary>
/// --- Day 1: Dusty Shed ---
/// </summary>
[Solution(2026, 1)]
public sealed class Day01 : SolutionBase
{
    /// <summary>
    /// Calculates the product for the top three most common IDs.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>The calculated product.</returns>
    public override object PartOne(string input)
    {
        return CalculateProduct(input.AsSpan(), true);
    }

    /// <summary>
    /// Calculates the product for the top three least common IDs.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>The calculated product.</returns>
    public override object PartTwo(string input)
    {
        return CalculateProduct(input.AsSpan(), false);
    }

    /// <summary>
    /// Calculates the product of the three most frequent or least frequent integers.
    /// </summary>
    /// <param name="span">The span containing integers.</param>
    /// <param name="descending">Whether to order frequencies from highest to lowest.</param>
    /// <returns>The product of the three most frequent or least frequent integers.</returns>
    private static long CalculateProduct(ReadOnlySpan<char> span, bool descending)
    {
        IOrderedEnumerable<KeyValuePair<int, int>> orderedCounts = descending
            ? CalculateCounts(span).OrderByDescending(kvp => kvp.Value)
            : CalculateCounts(span).OrderBy(kvp => kvp.Value);

        return orderedCounts
            .Take(3)
            .Select(kvp => kvp.Key)
            .Aggregate(1L, (x, y) => x * y);
    }

    /// <summary>
    /// Counts occurrences of integer identifiers in a span of lines.
    /// </summary>
    /// <param name="span">The span containing one integer identifier per line.</param>
    /// <returns>A dictionary mapping each integer identifier to its occurrence count.</returns>
    private static Dictionary<int, int> CalculateCounts(ReadOnlySpan<char> span)
    {
        var counts = new Dictionary<int, int>();
        foreach (ReadOnlySpan<char> line in span.EnumerateLines())
        {
            int id = int.Parse(line);

            counts.TryAdd(id, 0);
            counts[id]++;
        }

        return counts;
    }
}
