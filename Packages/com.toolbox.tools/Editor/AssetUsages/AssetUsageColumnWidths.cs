#nullable enable

namespace Toolbox.Tools.Editor.AssetUsages
{
    /// <summary>
    /// The width rule for the Asset Usages lists. Plain numbers in, plain numbers out, so tests cover it without a window.
    /// </summary>
    internal static class AssetUsageColumnWidths
    {
        /// <summary>
        /// Gives each column the width it needs. When the available width cannot hold them all, every column shrinks
        /// by the same fraction, so the shortfall is shared in proportion to need and none collapses to nothing.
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

            float scale = room / total;
            for (int i = 0; i < widths.Length; i++)
            {
                widths[i] *= scale;
            }

            return widths;
        }
    }
}
