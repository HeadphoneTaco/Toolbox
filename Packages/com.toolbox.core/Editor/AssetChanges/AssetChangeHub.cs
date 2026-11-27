#nullable enable
using System;
using UnityEditor;

namespace Toolbox.Core.Editor
{
    /// <summary>
    /// The single place to hear about asset changes. All postprocess calls in one editor frame arrive as one
    /// <see cref="Changed"/> notice, sent on the next editor update, or at once when a script changed.
    /// Derived from CoreUtils (MIT, see Third Party Notices.md).
    /// </summary>
    public class AssetChangeHub : AssetPostprocessor
    {
        /// <summary>Raised once per batch of asset changes.</summary>
        public static event Action<AssetChanges>? Changed;

        private static readonly AssetChangeBatcher s_Batcher = new AssetChangeBatcher(Send, Schedule);

        private static void Schedule()
        {
            EditorApplication.delayCall += OnDelayCall;
        }

        private static void OnDelayCall()
        {
            EditorApplication.delayCall -= OnDelayCall;
            s_Batcher.Flush();
        }

        private static void Send(AssetChanges changes)
        {
            EditorApplication.delayCall -= OnDelayCall;
            if (ToolboxSettings.LogAssetImports)
            {
                AssetChangeLogger.Log(changes);
            }

            Changed?.Invoke(changes);
        }

        private static void OnPostprocessAllAssets(string[] importedAssets, string[] deletedAssets, string[] movedAssets, string[] movedFromAssetPaths)
        {
            s_Batcher.Add(importedAssets, deletedAssets, movedFromAssetPaths, movedAssets);
        }
    }
}
