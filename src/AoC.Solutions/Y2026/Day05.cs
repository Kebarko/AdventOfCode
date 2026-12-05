using KE.AoC.Core.Solution;
using KE.AoC.Solutions.Common;
using System.Globalization;

namespace KE.AoC.Solutions.Y2026;

/// <summary>
/// --- Day 5: Rhythmic Factory ---
/// </summary>
[Solution(2026, 5)]
public sealed class Day05 : SolutionBase
{
    /// <summary>
    /// Calculates the sum of all resulting numbers reachable by pressing up to three buttons in sequence. 
    /// </summary>
    /// <param name="input">The space-separated button definitions.</param>
    /// <returns>
    /// The sum of all resulting numbers reachable by pressing up to three buttons in sequence.
    /// </returns>
    public override object PartOne(string input)
    {
        List<Operator> buttons = ParseButtons(input.AsSpan());
        List<int> indices = Enumerable.Range(0, buttons.Count).ToList();

        HashSet<int> numbers = [0];
        for (int len = 1; len <= 3; len++)
        {
            IEnumerable<int[]> variations = Combinatorics.GetVariationsWithRepetition(indices, len);

            foreach (int[] variation in variations)
            {
                int value = 0;
                foreach (int index in variation)
                {
                    value = buttons[index].Apply(value);
                }

                numbers.Add(value);
            }
        }

        return numbers.Sum();
    }

    /// <summary>
    /// Calculates the sum of all reachable numbers that do not exceed four digits.
    /// </summary>
    /// <param name="input">The space-separated button definitions.</param>
    /// <returns>The sum of all reachable numbers that do not exceed four digits.</returns>
    public override object PartTwo(string input)
    {
        List<Operator> buttons = ParseButtons(input.AsSpan());

        HashSet<int> numbers = [0];
        Queue<int> queue = [];
        queue.Enqueue(0);

        while (queue.Count > 0)
        {
            int value = queue.Dequeue();

            foreach (Operator button in buttons)
            {
                int next = button.Apply(value);

                if (next <= 9999 && numbers.Add(next))
                    queue.Enqueue(next);
            }
        }

        return numbers.Sum();
    }

    /// <summary>
    /// Parses the space-separated button definitions into operator instances.
    /// </summary>
    /// <param name="span">The input containing the button definitions.</param>
    /// <returns>The parsed list of operators.</returns>
    private static List<Operator> ParseButtons(ReadOnlySpan<char> span)
    {
        List<Operator> buttons = [];

        foreach (Range range in span.Split(' '))
        {
            ReadOnlySpan<char> body = span[range][1..^1];

            if (int.TryParse(body, NumberStyles.None, NumberFormatInfo.InvariantInfo, out int val))
            {
                buttons.Add(new Add(val));
            }
            else if (body[0] == '*')
            {
                int value = int.Parse(body[1..], NumberStyles.None, NumberFormatInfo.InvariantInfo);
                buttons.Add(new Mul(value));
            }
            else if (body[0] == '/')
            {
                int value = int.Parse(body[1..], NumberStyles.None, NumberFormatInfo.InvariantInfo);
                buttons.Add(new Div(value));
            }
            else if (body.Contains("->", StringComparison.Ordinal))
            {
                int arrowIdx = body.IndexOf("->", StringComparison.Ordinal);
                int from = int.Parse(body[..arrowIdx], NumberStyles.None, NumberFormatInfo.InvariantInfo);
                int to = int.Parse(body[(arrowIdx + 2)..], NumberStyles.None, NumberFormatInfo.InvariantInfo);
                buttons.Add(new Repl(from, to));
            }
            else if (body.Equals("oct", StringComparison.Ordinal))
            {
                buttons.Add(new Oct());
            }
            else if (body.Equals("bksp", StringComparison.Ordinal))
            {
                buttons.Add(new Bksp());
            }
        }

        return buttons;
    }

    /// <summary>
    /// Represents a button that transforms an integer value.
    /// </summary>
    private abstract record Operator
    {
        /// <summary>
        /// Applies this operator to a value.
        /// </summary>
        /// <param name="value">The value to transform.</param>
        /// <returns>The transformed value.</returns>
        public abstract int Apply(int value);
    }

    /// <summary>
    /// Represents an append operation that adds a digit to the end of a number.
    /// </summary>
    private sealed record Add(int Operand) : Operator
    {
        /// <summary>
        /// Appends the operand to the value as a decimal digit.
        /// </summary>
        /// <param name="value">The value to transform.</param>
        /// <returns>The value with the operand appended.</returns>
        public override int Apply(int value)
        {
            return value * 10 + Operand;
        }
    }

    /// <summary>
    /// Represents multiplication by a fixed operand.
    /// </summary>
    private sealed record Mul(int Operand) : Operator
    {
        /// <summary>
        /// Multiplies the value by the operand.
        /// </summary>
        /// <param name="value">The value to transform.</param>
        /// <returns>The multiplied value.</returns>
        public override int Apply(int value)
        {
            return value * Operand;
        }
    }

    /// <summary>
    /// Represents integer division by a fixed operand.
    /// </summary>
    private sealed record Div(int Operand) : Operator
    {
        /// <summary>
        /// Divides the value by the operand.
        /// </summary>
        /// <param name="value">The value to transform.</param>
        /// <returns>The integer quotient.</returns>
        public override int Apply(int value)
        {
            return value / Operand;
        }
    }

    /// <summary>
    /// Represents replacement of matching decimal digits with another digit.
    /// </summary>
    private sealed record Repl(int Left, int Right) : Operator
    {
        /// <summary>
        /// Replaces each occurrence of the left digit with the right digit.
        /// </summary>
        /// <param name="value">The value whose digits will be replaced.</param>
        /// <returns>The value with matching digits replaced.</returns>
        public override int Apply(int value)
        {
            int result = 0;
            int place = 1;

            // do-while so that a displayed 0 is treated as the single digit '0'.
            do
            {
                int digit = value % 10;

                result += (digit == Left ? Right : digit) * place;

                place *= 10;
                value /= 10;
            }
            while (value != 0);

            return result;
        }
    }

    /// <summary>
    /// Represents conversion of an integer's octal representation to decimal digits.
    /// </summary>
    private sealed record Oct : Operator
    {
        /// <summary>
        /// Converts the value from octal representation to a decimal-digit display.
        /// </summary>
        /// <param name="value">The value to convert.</param>
        /// <returns>The decimal-digit representation of the value in octal.</returns>
        public override int Apply(int value)
        {
            int result = 0;
            int place = 1;

            while (value != 0)
            {
                result += (value & 7) * place; // value % 8
                place *= 10;
                value >>= 3;                   // value / 8
            }

            return result;
        }
    }

    /// <summary>
    /// Represents removal of the final decimal digit.
    /// </summary>
    private sealed record Bksp : Operator
    {
        /// <summary>
        /// Removes the final decimal digit from the value.
        /// </summary>
        /// <param name="value">The value to transform.</param>
        /// <returns>The value after removing its final decimal digit.</returns>
        public override int Apply(int value)
        {
            return value / 10;
        }
    }
}
