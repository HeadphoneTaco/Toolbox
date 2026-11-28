#nullable enable
using System;
using System.Collections.Generic;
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

        /// <summary>Raised for each scene file (.unity) that was imported, once per path, at once.</summary>
        public static event Action<string>? SceneSaved;

        /// <summary>Raised for each imported path, once per path, at once.</summary>
        public static event Action<string>? AssetImported;

        /// <summary>Raised with all imported paths of one postprocess call, at once.</summary>
        public static event Action<string[]>? AssetsImported;

        /// <summary>Raised with all deleted paths of one postprocess call, at once.</summary>
        public static event Action<string[]>? AssetsDeleted;

        /// <summary>Raised with the new paths of the moved assets of one postprocess call, at once.</summary>
        public static event Action<string[]>? AssetsMoved;

        /// <summary>Raised for every postprocess call, at once, before batching. Use <see cref="Changed"/> for the batched notice.</summary>
        public static event Action<AssetChanges>? AssetsChanged;

        private static readonly AssetChangeBatcher _batcher = new AssetChangeBatcher(Send, Schedule);

        private static void Schedule()
        {
            EditorApplication.delayCall += OnDelayCall;
        }

        private static void OnDelayCall()
        {
            EditorApplication.delayCall -= OnDelayCall;
            _batcher.Flush();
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
            SendImmediate(importedAssets, deletedAssets, movedAssets, movedFromAssetPaths);
            _batcher.Add(importedAssets, deletedAssets, movedFromAssetPaths, movedAssets);
        }

        private static void SendImmediate(string[] imported, string[] deleted, string[] movedTo, string[] movedFrom)
        {
            if (SceneSaved != null)
            {
                foreach (string path in new HashSet<string>(imported))
                {
                    if (path.EndsWith(".unity", StringComparison.OrdinalIgnoreCase))
                    {
                        SceneSaved.Invoke(path);
                    }
                }
            }

            if (AssetImported != null)
            {
                foreach (string path in new HashSet<string>(imported))
                {
                    AssetImported.Invoke(path);
                }
            }

            if (deleted.Length > 0)
            {
                AssetsDeleted?.Invoke(deleted);
            }

            if (imported.Length > 0)
            {
                AssetsImported?.Invoke(imported);
            }

            if (movedTo.Length > 0)
            {
                AssetsMoved?.Invoke(movedTo);
            }

            AssetsChanged?.Invoke(new AssetChanges(imported, deleted, movedFrom, movedTo));
        }
    }
}
