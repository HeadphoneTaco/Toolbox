#nullable enable

namespace Toolbox.Tools.Editor.AssetUsages
{
    /// <summary>
    /// The width rule for the Asset Usages lists. Plain numbers in, plain numbers out, so tests cover it without a window.
    /// </summary>
    internal static class AssetUsageColumnWidths
    {
        /// <summary>
        /// Gives each column the width it needs. When the available width cannot hold them all, the column with the
        /// largest need shrinks first, down to the next largest need, then those shrink together, and so on: each
        /// column gets min(need, cap), where the cap is chosen so the widths add up to the available width. A column
        /// at or below the cap keeps its full need.
        /// A column never gets more than it needs; when every column is satisfied, the leftover width stays unused
        /// (empty space after the last column).
        /// </summary>
        /// <param name="needs">Each column's needed width. Negative and NaN values count as 0.</param>
        /// <param name="available">The width the columns share. Negative and NaN count as 0.</param>
        public static float[] Compute(float[] needs, float available)
        {
            float[] widths = new float[needs.Length];
            float total = 0;
            for (int i = 0; i < needs.Length; i++)
            {
                widths[i] = float.IsNaN(needs[i]) || needs[i] < 0 ? 0 : needs[i];
                total += widths[i];
            }

            float room = float.IsNaN(available) || available < 0 ? 0 : available;
            if (total <= room || total <= 0)
            {
                return widths;
            }

            float[] sorted = (float[])widths.Clone();
            System.Array.Sort(sorted);
            float remaining = room;
            float cap = 0;
            for (int i = 0; i < sorted.Length; i++)
            {
                int left = sorted.Length - i;
                if (sorted[i] * left >= remaining)
                {
                    cap = remaining / left;
                    break;
                }

                remaining -= sorted[i];
            }

            for (int i = 0; i < widths.Length; i++)
            {
                if (widths[i] > cap)
                {
                    widths[i] = cap;
                }
            }

            return widths;
        }
    }
}
