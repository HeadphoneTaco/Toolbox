#nullable enable
using System.Text;
using UnityEngine;

namespace Toolbox.Core.Editor
{
    /// <summary>Logs a summary of one asset change batch. Derived from CoreUtils (MIT, see Third Party Notices.md).</summary>
    internal static class AssetChangeLogger
    {
        internal const int ListLimit = 5000;

        internal static void Log(AssetChanges changes)
        {
            Debug.Log(BuildSummary(changes));
        }

        internal static string BuildSummary(AssetChanges changes)
        {
            StringBuilder summary = new StringBuilder();
            summary.Append($"Asset changes: {changes.Imported.Length:N0} imported, {changes.Deleted.Length:N0} deleted, {changes.MovedTo.Length:N0} moved");
            AppendList(summary, "Imported", changes.Imported);
            AppendList(summary, "Deleted", changes.Deleted);
            AppendList(summary, "Moved", changes.MovedTo);
            summary.Append('\n');
            return summary.ToString();
        }

        private static void AppendList(StringBuilder summary, string name, string[] files)
        {
            if (files.Length == 0)
            {
                return;
            }

            if (files.Length > ListLimit)
            {
                summary.Append($"\n\n{name}: Too many to list! (>{ListLimit})");
            }
            else
            {
                summary.Append($"\n\n{name}:\n{string.Join("\n", files)}");
            }
        }
    }
}
