#nullable enable
using System;
using System.Collections;
using System.Collections.Generic;
using Toolbox.Core.Editor;
using UnityEditor;
using Object = UnityEngine.Object;

namespace Toolbox.Tools.Editor.AssetResaver
{
    /// <summary>What a resave run did.</summary>
    public sealed class ResaveResult
    {
        public int Total { get; internal set; }
        public int Resaved { get; internal set; }
        public int SkippedNotEditable { get; internal set; }
        public int SkippedNoAssets { get; internal set; }
        public int Inspected { get; internal set; }
        public bool Cancelled { get; internal set; }

        public override string ToString()
        {
            string state = Cancelled ? "cancelled" : "done";
            return $"Asset Resaver {state}: {Resaved} of {Total} files resaved, {SkippedNotEditable} not editable (skipped), "
                   + $"{SkippedNoAssets} without loadable assets, {Inspected} shown in the Inspector first.";
        }
    }

    /// <summary>
    /// Resaves asset files so they are written in the current serialization. Run is stepped by the caller: it pauses for
    /// one editor frame after selecting an asset that needs the Inspector, then carries on.
    /// </summary>
    public sealed class ResaveRunner
    {
        private readonly ResaveOptions _options;
        private readonly IResaveFileOps _fileOps;
        private readonly Action<int, int, string>? _onProgress;
        private readonly InspectorNeeds _inspectorNeeds;

        /// <param name="onProgress">
        /// Called with (index, total, text). It may throw <see cref="ProgressBar.UserCancelledException"/> to cancel, which
        /// is what the Cancel button of the core progress bar does.
        /// </param>
        public ResaveRunner(ResaveOptions options, IResaveFileOps fileOps, Action<int, int, string>? onProgress)
        {
            _options = options;
            _fileOps = fileOps;
            _onProgress = onProgress;
            _inspectorNeeds = new InspectorNeeds(options);
        }

        public ResaveResult Result { get; } = new ResaveResult();

        public IEnumerator Run(IReadOnlyList<string> paths)
        {
            Object[] originalSelection = Selection.objects;
            Result.Total = paths.Count;
            EditorApplication.LockReloadAssemblies();
            try
            {
                int sinceSave = 0;
                for (int i = 0; i < paths.Count; i++)
                {
                    string path = paths[i];
                    if (!Report(i, path))
                    {
                        yield break;
                    }

                    if (!_fileOps.MakeEditable(path))
                    {
                        Result.SkippedNotEditable++;
                        continue;
                    }

                    Object[] assets = AssetDatabase.LoadAllAssetsAtPath(path);
                    if (assets == null || assets.Length == 0)
                    {
                        Result.SkippedNoAssets++;
                        continue;
                    }

                    foreach (Object asset in assets)
                    {
                        if (asset == null)
                        {
                            continue;
                        }

                        if (_inspectorNeeds.NeedsInspector(asset))
                        {
                            Selection.activeObject = asset;
                            Result.Inspected++;
                            bool carryOn = Report(i, path + " / " + asset.name);
                            yield return null;
                            Selection.activeObject = null;
                            if (!carryOn)
                            {
                                yield break;
                            }
                        }

                        EditorUtility.SetDirty(asset);
                    }

                    Result.Resaved++;
                    if (++sinceSave >= _options.GroupSize)
                    {
                        AssetDatabase.SaveAssets();
                        // The original unloaded unused assets here to keep memory flat on a whole-project run.
                        EditorUtility.UnloadUnusedAssetsImmediate();
                        sinceSave = 0;
                    }
                }
            }
            finally
            {
                // Runs on completion, on cancel and on an exception: save what was done and put the selection back.
                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh(ImportAssetOptions.Default);
                Selection.objects = originalSelection;
                EditorApplication.UnlockReloadAssemblies();
            }
        }

        /// <summary>Reports progress. Returns false (and marks the result cancelled) when the user cancelled.</summary>
        private bool Report(int index, string text)
        {
            try
            {
                _onProgress?.Invoke(index, Result.Total, text);
                return true;
            }
            catch (ProgressBar.UserCancelledException)
            {
                Result.Cancelled = true;
                return false;
            }
        }
    }
}
