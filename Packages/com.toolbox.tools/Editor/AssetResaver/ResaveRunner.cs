#nullable enable
using System;
using System.Collections;
using System.Collections.Generic;
using Toolbox.Core.Editor;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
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
        public int ScenesResaved { get; internal set; }
        public int ScenesSkippedByPrompt { get; internal set; }
        public int ScenesSkippedUnsaved { get; internal set; }

        public override string ToString()
        {
            string state = Cancelled ? "cancelled" : "done";
            return $"Asset Resaver {state}: {Resaved} of {Total} files resaved, {SkippedNotEditable} not editable (skipped), "
                   + $"{SkippedNoAssets} without loadable assets, {Inspected} shown in the Inspector first, "
                   + $"{ScenesResaved} {(ScenesResaved == 1 ? "scene" : "scenes")} resaved"
                   + (ScenesSkippedByPrompt > 0
                       ? $", {ScenesSkippedByPrompt} {(ScenesSkippedByPrompt == 1 ? "scene" : "scenes")} skipped because the save prompt was cancelled."
                       : ScenesSkippedUnsaved > 0
                           ? $", {ScenesSkippedUnsaved} {(ScenesSkippedUnsaved == 1 ? "scene skipped because its changes were" : "scenes skipped because their changes were")} not saved."
                           : ".");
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
        private readonly IScenePrompt _prompt;
        private bool _promptAsked;
        private bool _promptCancelled;

        /// <param name="onProgress">
        /// Called with (index, total, text). It may throw <see cref="ProgressBar.UserCancelledException"/> to cancel, which
        /// is what the Cancel button of the core progress bar does.
        /// </param>
        public ResaveRunner(ResaveOptions options, IResaveFileOps fileOps, Action<int, int, string>? onProgress,
            IScenePrompt? prompt = null)
        {
            _prompt = prompt ?? new UnityScenePrompt();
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

                    if (path.EndsWith(".unity", StringComparison.OrdinalIgnoreCase))
                    {
                        ResaveScene(path);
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

        /// <summary>
        /// Resaves a scene file the way Unity wants: opened, marked dirty, saved, and closed again unless it was open
        /// already. Open scenes and the active scene are left as they were. The save prompt is asked once, before the first
        /// scene; if it is cancelled, scenes are skipped and nothing unsaved is discarded. An open scene that is still
        /// unsaved after the prompt (Don't Save) is skipped and counted, never saved.
        /// </summary>
        private void ResaveScene(string path)
        {
            if (!_promptAsked)
            {
                _promptAsked = true;
                _promptCancelled = !_prompt.SaveModifiedScenes();
            }

            if (_promptCancelled)
            {
                Result.ScenesSkippedByPrompt++;
                return;
            }

            Scene scene = SceneManager.GetSceneByPath(path);
            bool wasOpen = scene.IsValid() && scene.isLoaded;
            if (wasOpen && scene.isDirty)
            {
                // The prompt returns true for Save and for Don't Save. Still dirty here means Don't Save: leave the scene alone.
                Result.ScenesSkippedUnsaved++;
                return;
            }

            if (!wasOpen)
            {
                scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Additive);
            }

            try
            {
                EditorSceneManager.MarkSceneDirty(scene);
                if (EditorSceneManager.SaveScene(scene))
                {
                    Result.Resaved++;
                    Result.ScenesResaved++;
                }
                else
                {
                    Result.SkippedNotEditable++;
                }
            }
            finally
            {
                if (!wasOpen)
                {
                    EditorSceneManager.CloseScene(scene, true);
                }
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
