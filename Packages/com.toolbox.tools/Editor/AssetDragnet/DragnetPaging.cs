#nullable enable
using System;
using System.Collections.Generic;

namespace Toolbox.Tools.Editor.AssetDragnet
{
    /// <summary>Page arithmetic for the long lists in the window.</summary>
    public static class DragnetPaging
    {
        public const int ItemsPerPage = 100;

        /// <summary>The number of pages needed for <paramref name="total"/> items. Always at least 1.</summary>
        public static int PageCount(int total, int pageSize = ItemsPerPage)
        {
            return Math.Max(1, (Math.Max(total, 0) + pageSize - 1) / pageSize);
        }

        public static int ClampPage(int page, int total, int pageSize = ItemsPerPage)
        {
            return Math.Max(0, Math.Min(page, PageCount(total, pageSize) - 1));
        }

        /// <summary>The items on a page (the page is clamped into range).</summary>
        public static List<T> GetPage<T>(IReadOnlyList<T> items, int page, int pageSize = ItemsPerPage)
        {
            int start = ClampPage(page, items.Count, pageSize) * pageSize;
            int end = Math.Min(items.Count, start + pageSize);
            List<T> result = new List<T>();
            for (int i = start; i < end; i++)
            {
                result.Add(items[i]);
            }

            return result;
        }
    }
}
