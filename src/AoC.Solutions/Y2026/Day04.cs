using KE.AoC.Core.Solution;
using System.Diagnostics;

namespace KE.AoC.Solutions.Y2026;

/// <summary>
/// --- Day 4: Perilous Pier ---
/// </summary>
[Solution(2026, 4)]
public sealed class Day04 : SolutionBase
{
    /// <summary>
    /// Calculates the sum of the minimum pattern lengths for all lines in the input.
    /// </summary>
    /// <param name="input">The input containing the lines to analyze.</param>
    /// <returns>The total minimum pattern length across all lines.</returns>
    public override object PartOne(string input)
    {
        int sum = 0;
        foreach (ReadOnlySpan<char> line in input.EnumerateLines())
            sum += GetMinPatternLength(line);

        return sum;
    }

    /// <summary>
    /// Calculates the minimum pattern length from the joined input lines.
    /// </summary>
    /// <param name="input">The input containing the lines to analyze.</param>
    /// <returns>The minimum pattern length.</returns>
    public override object PartTwo(string input)
    {
        return GetMinPatternLength(JoinLines(input));
    }

    /// <summary>
    /// Gets the shortest pattern length consistent with the span.
    /// </summary>
    /// <remarks>
    /// Question marks are treated as unspecified positions and do not constrain the pattern.
    /// </remarks>
    /// <param name="span">The character span to analyze.</param>
    /// <returns>The shortest valid pattern length.</returns>
    /// <exception cref="UnreachableException">
    /// Thrown when no valid pattern length can be found.
    /// </exception>
    private static int GetMinPatternLength(ReadOnlySpan<char> span)
    {
        for (int len = 1; len <= span.Length; len++)
        {
            bool isValid = true;
            char[] patternChars = new char[len];
            for (int i = 0; i < span.Length; i++)
            {
                char c = span[i];
                if (c != '?')
                {
                    int pos = i % len;
                    if (patternChars[pos] == '\0')
                    {
                        patternChars[pos] = c;
                    }
                    else if (patternChars[pos] != c)
                    {
                        isValid = false;
                        break;
                    }
                }
            }

            if (isValid)
                return len;
        }

        throw new UnreachableException("Cannot find a valid pattern length.");
    }

    /// <summary>
    /// Joins all lines in the specified input without line separators.
    /// </summary>
    /// <param name="input">The input text whose lines are joined.</param>
    /// <returns>A <see cref="ReadOnlySpan{char}"/> containing the joined lines.</returns>
    private static ReadOnlySpan<char> JoinLines(string input)
    {
        char[] buffer = new char[input.Length];
        int length = 0;

        foreach (ReadOnlySpan<char> line in input.EnumerateLines())
        {
            line.CopyTo(buffer.AsSpan(length));
            length += line.Length;
        }

        return buffer.AsSpan(0, length);
    }
}
