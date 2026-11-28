#nullable enable
using System;

namespace Toolbox.Core.Editor
{
    /// <summary>Column width maths for <see cref="ReorderableListGUI{T}"/>, kept free of GUI calls so it can be tested.</summary>
    internal static class ReorderableListLayout
    {
        public const int MoveTabWidth = 15;
        public const int Spacing = 5;

        /// <summary>Result of laying out the columns of one row.</summary>
        internal readonly struct Result
        {
            public Result(int[] widths, int[] offsets, int leftover)
            {
                Widths = widths;
                Offsets = offsets;
                Leftover = leftover;
            }

            public int[] Widths { get; }

            public int[] Offsets { get; }

            /// <summary>Space left after the fixed-width columns. Negative means the fixed columns do not fit.</summary>
            public int Leftover { get; }

            public bool Overflowing => Leftover < 0;
        }

        /// <summary>
        /// Splits <paramref name="controlWidth"/> between the columns. A width of 0 or less means the column is
        /// flexible and shares what the fixed columns leave. Returns null when there is no room at all.
        /// </summary>
        public static Result? Calculate(int controlWidth, int[] assignedWidths)
        {
            int flexSpace = controlWidth - MoveTabWidth - 10;
            if (flexSpace < 0)
            {
                return null;
            }

            int flexCount = assignedWidths.Length;
            foreach (int width in assignedWidths)
            {
                if (width > 0)
                {
                    flexSpace -= width;
                    flexCount--;
                }
            }

            int flexWidth = flexCount == 0 ? 0 : Math.Max(0, (flexSpace - Spacing * (assignedWidths.Length - 1)) / flexCount);
            int[] widths = new int[assignedWidths.Length];
            int[] offsets = new int[assignedWidths.Length];
            int offset = 0;
            for (int i = 0; i < assignedWidths.Length; i++)
            {
                offsets[i] = offset;
                widths[i] = assignedWidths[i] > 0 ? assignedWidths[i] : flexWidth;
                offset += widths[i] + Spacing;
            }

            return new Result(widths, offsets, flexSpace);
        }
    }
}
