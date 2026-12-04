using KE.AoC.Core.Solution;
using KE.AoC.Solutions.Common;

namespace KE.AoC.Solutions.Y2026;

/// <summary>
/// --- Day 3: Foggy Forest ---
/// </summary>
[Solution(2026, 3)]
public sealed class Day03 : SolutionBase
{
    /// <summary>
    /// Counts the grid-aligned squares formed by trees.
    /// </summary>
    /// <param name="input">The grid input, with <c>#</c> characters representing trees.</param>
    /// <returns>The number of aligned squares.</returns>
    public override object PartOne(string input)
    {
        return CountSquares(input, false);
    }

    /// <summary>
    /// Counts the squares formed by trees at any rotation.
    /// </summary>
    /// <param name="input">The grid input, with <c>#</c> characters representing trees.</param>
    /// <returns>The number of squares.</returns>
    public override object PartTwo(string input)
    {
        return CountSquares(input, true);
    }

    /// <summary>
    /// Counts squares by treating every tree as a corner and walking the side vector (i, j)
    /// with i >= 1 and j >= 0. Exactly one of a square's four side vectors lies in that
    /// quadrant, so each square is counted once. Aligned squares are the j = 0 case.
    /// </summary>
    /// <param name="input">The grid input, with <c>#</c> characters representing trees.</param>
    /// <param name="rotated">Whether to count rotated square orientations.</param>
    /// <returns>The number of squares formed by trees.</returns>
    private static int CountSquares(string input, bool rotated)
    {
        Grid<bool> grid = Grid.OfBools(input, '#');
        int squares = 0;

        foreach ((int X, int Y, bool IsTree) in grid.Cells())
        {
            if (IsTree)
            {
                int maxI = Math.Min(grid.Width - X, grid.Height - Y) - 1;

                for (int i = 1; i <= maxI; i++)
                {
                    int maxJ = rotated ? Math.Min(X, grid.Height - 1 - Y - i) : 0;

                    for (int j = 0; j <= maxJ; j++)
                    {
                        if (grid[X + i, Y + j] && grid[X + i - j, Y + i + j] && grid[X - j, Y + i])
                        {
                            squares++;
                        }
                    }
                }
            }
        }

        return squares;
    }
}
