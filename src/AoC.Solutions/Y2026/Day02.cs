using KE.AoC.Core.Solution;

namespace KE.AoC.Solutions.Y2026;

/// <summary>
/// --- Day 2: Fulminating Farmland ---
/// </summary>
[Solution(2026, 2)]
public sealed class Day02 : SolutionBase
{
    /// <summary>
    /// The total number of waypoints.
    /// </summary>
    private const int TotalWaypoints = 6;

    /// <summary>
    /// Calculates the total distance traveled through the parsed waypoints.
    /// </summary>
    /// <param name="input">The waypoint data to parse.</param>
    /// <returns>The total distance traveled.</returns>
    public override object PartOne(string input)
    {
        int distance = 0;

        byte current = 0; // Start at red.
        foreach (byte next in ParseWaypoints(input))
        {
            distance += GetDistance(current, next);
            current = next;
        }

        return distance;
    }

    /// <summary>
    /// Calculates the total distance traveled through the parsed waypoints
    /// rearranged to travel the longest distance.
    /// </summary>
    /// <param name="input">The waypoint data to parse.</param>
    /// <returns>The total distance traveled.</returns>
    public override object PartTwo(string input)
    {
        // Count the number of each waypoint in the input.
        var waypoints = new Dictionary<byte, int>();
        foreach (byte waypoint in ParseWaypoints(input))
        {
            waypoints.TryAdd(waypoint, 0);
            waypoints[waypoint]++;
        }

        int distance = 0;

        byte current = 0; // Start at red.
        while (waypoints.Count > 0)
        {
            // Find the next waypoint that is furthest away from the current waypoint.
            byte next = current;
            while (!waypoints.ContainsKey(next))
            {
                if (next == 0)
                    next = TotalWaypoints - 1;
                else
                    next--;
            }

            distance += GetDistance(current, next);
            current = next;

            waypoints[current]--;
            if (waypoints[current] == 0)
                waypoints.Remove(current);
        }

        return distance;
    }

    /// <summary>
    /// Calculates the distance from one waypoint to another.
    /// </summary>
    /// <param name="from">The starting waypoint.</param>
    /// <param name="to">The destination waypoint.</param>
    /// <returns>The number of waypoints from <paramref name="from"/> to <paramref name="to"/>.</returns>
    private static int GetDistance(byte from, byte to)
    {
        if (from == to)
            return TotalWaypoints;
        if (from < to)
            return to - from;
        return TotalWaypoints - from + to;
    }

    /// <summary>
    /// Converts waypoint color characters into their numeric byte values.
    /// </summary>
    /// <param name="input">A string containing waypoint color characters.</param>
    /// <returns>An enumerable containing the numeric value for each waypoint color.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when input contains a character other than r, o, y, g, b, or v.
    /// </exception>
    private static IEnumerable<byte> ParseWaypoints(string input)
    {
        foreach (char c in input)
        {
            yield return c switch
            {
                'r' => 0,
                'o' => 1,
                'y' => 2,
                'g' => 3,
                'b' => 4,
                'v' => 5,
                _ => throw new ArgumentOutOfRangeException(nameof(input), $"Invalid waypoint color: {c}")
            };
        }
    }
}
