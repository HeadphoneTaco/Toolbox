#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace Toolbox.Core.Editor
{
    /// <summary>
    /// Builds the UI Toolkit inspector both asset-bucket editors share: the plain fields, the Manual Update switch
    /// (or a note when scanning is turned off), the source folder list, Force Refresh, name-collision warning and asset list.
    /// </summary>
    internal static class BucketInspectorBuilder
    {
        public const string ScanningOffNote = "Note: The Asset Bucket Watcher is disabled in Edit > Project Settings > Toolbox, so automatic updating is disabled for all asset buckets.";
        public const string CollisionNote = "Asset name collision found. Assets are loaded from buckets by name, so all names should be unique.";

        public const string NoFolderText = "(no folder)";
        public const string NoFolderTooltip = "Drag a folder from the Project window onto this field.";

        public static string FolderOf(string? assetPath)
        {
            if (assetPath == null)
            {
                return "";
            }

            int lastFolderIndex = assetPath.LastIndexOf('/');
            if (lastFolderIndex < 0)
            {
                return assetPath;
            }

            // The Assets root itself is dropped too, so an item directly in Assets shows no location rather than "Assets".
            return assetPath.Substring(0, lastFolderIndex).ReplaceRegex("^Assets(/|$)", "");
        }

        /// <summary>Runs one change as a single undo step with the given name.</summary>
        public static void RunUndoable(Object bucket, string name, Action change)
        {
            int group = Undo.GetCurrentGroup();
            Undo.RecordObject(bucket, name);
            change();
            EditorUtility.SetDirty(bucket);
            Undo.SetCurrentGroupName(name);
            Undo.CollapseUndoOperations(group);
        }

        /// <summary>Marks the names that appear more than once (case-insensitive) among the rows.</summary>
        public static List<BucketRow> FindDuplicates(IEnumerable<BucketRow> rows)
        {
            List<BucketRow> duplicates = new List<BucketRow>();
            BucketRow? last = null;
            foreach (BucketRow row in rows.OrderBy(r => r.Name, StringComparer.OrdinalIgnoreCase))
            {
                if (last != null && row.Name.Equals(last.Name, StringComparison.OrdinalIgnoreCase))
                {
                    if (!duplicates.Contains(last))
                    {
                        duplicates.Add(last);
                    }

                    duplicates.Add(row);
                }

                last = row;
            }

            return duplicates;
        }

        public static VisualElement Build(
            BaseBucket bucket,
            SerializedObject serializedObject,
            string[] hiddenProperties,
            Func<bool> getManualUpdate,
            Action<bool> setManualUpdate,
            Func<List<Object?>> getSources,
            Action sourcesChanged,
            Func<bool> forceRefresh,
            Func<List<BucketRow>> getRows,
            Action<Action> subscribe,
            Action<Action> unsubscribe)
        {
            VisualElement root = new VisualElement();

            SerializedProperty iterator = serializedObject.GetIterator();
            bool enterChildren = true;
            while (iterator.NextVisible(enterChildren))
            {
                enterChildren = false;
                if (iterator.propertyPath == "m_Script" || hiddenProperties.Contains(iterator.propertyPath))
                {
                    continue;
                }

                root.Add(new PropertyField(iterator.Copy()));
            }

            root.Bind(serializedObject);

            if (ToolboxSettings.DisableAssetBucketScanning)
            {
                root.Add(new HelpBox(ScanningOffNote, HelpBoxMessageType.Info));
            }
            else
            {
                Toggle manual = new Toggle("Manual Update") { value = getManualUpdate(), name = "ManualUpdate" };
                manual.RegisterValueChangedCallback(evt => RunUndoable(bucket, "Change Manual Update", () => setManualUpdate(evt.newValue)));
                root.Add(manual);
            }

            VisualElement sourcesBox = new VisualElement { name = "Sources" };
            root.Add(sourcesBox);

            Button add = new Button(() =>
            {
                RunUndoable(bucket, "Change Bucket Source", () => getSources().Add(null));
                sourcesChanged();
                RebuildSources();
            }) { text = "+", name = "AddSource" };
            add.style.alignSelf = Align.FlexEnd;
            root.Add(add);

            Button refresh = new Button(() =>
            {
                if (!forceRefresh())
                {
                    Debug.Log($"<color=#6699cc>AssetBuckets</color>: No updates needed for {bucket.name}", bucket);
                }
            }) { text = "Force Refresh", name = "ForceRefresh" };
            refresh.style.marginTop = 6;
            root.Add(refresh);

            VisualElement listBox = new VisualElement { name = "AssetList" };
            listBox.style.marginTop = 6;
            root.Add(listBox);

            string showKey = bucket.name + "_ShowAssets";

            void RebuildSources()
            {
                sourcesBox.Clear();
                Label header = new Label("Folder") { style = { unityFontStyleAndWeight = FontStyle.Bold } };
                sourcesBox.Add(header);
                List<Object?> sources = getSources();
                for (int i = 0; i < sources.Count; i++)
                {
                    int index = i;
                    VisualElement row = new VisualElement();
                    row.style.flexDirection = FlexDirection.Row;
                    ObjectField field = new ObjectField { objectType = typeof(DefaultAsset), allowSceneObjects = false, value = sources[index] };
                    field.style.minWidth = 160;
                    field.RegisterValueChangedCallback(evt =>
                    {
                        string path = evt.newValue ? AssetDatabase.GetAssetPath(evt.newValue) : "";
                        if (evt.newValue is DefaultAsset && Directory.Exists(path))
                        {
                            RunUndoable(bucket, "Assign bucket source", () => getSources()[index] = evt.newValue);
                            sourcesChanged();
                            RebuildSources();
                        }
                        else
                        {
                            field.SetValueWithoutNotify(sources[index]);
                        }
                    });
                    row.Add(field);
                    Label location = MakeLocationLabel(sources[index]);
                    location.style.flexGrow = 1;
                    row.Add(location);
                    row.Add(new Button(() =>
                    {
                        RunUndoable(bucket, "Remove bucket source", () => getSources().RemoveAt(index));
                        sourcesChanged();
                        RebuildSources();
                    }) { text = "-", name = "RemoveSource" });
                    sourcesBox.Add(row);
                }
            }

            void RebuildList()
            {
                listBox.Clear();
                List<BucketRow> rows = getRows().OrderBy(r => r.Name, StringComparer.OrdinalIgnoreCase).ToList();
                List<BucketRow> duplicates = FindDuplicates(rows);
                if (duplicates.Count > 0)
                {
                    listBox.Add(new HelpBox(CollisionNote, HelpBoxMessageType.Warning));
                    foreach (BucketRow duplicate in duplicates)
                    {
                        listBox.Add(MakeRow(duplicate));
                    }
                }

                Foldout foldout = new Foldout { text = $"Asset List (x{rows.Count})", value = EditorPrefs.GetBool(showKey, true), name = "AssetFoldout" };
                foldout.RegisterValueChangedCallback(evt =>
                {
                    if (evt.target == foldout)
                    {
                        EditorPrefs.SetBool(showKey, evt.newValue);
                    }
                });
                foreach (BucketRow row in rows)
                {
                    foldout.Add(MakeRow(row));
                }

                listBox.Add(foldout);
            }

            void OnBucketUpdated()
            {
                RebuildList();
            }

            void OnUndoRedo()
            {
                sourcesChanged();
                RebuildSources();
                RebuildList();
            }

            RebuildSources();
            RebuildList();

            root.RegisterCallback<AttachToPanelEvent>(_ =>
            {
                subscribe(OnBucketUpdated);
                Undo.undoRedoPerformed += OnUndoRedo;
            });
            root.RegisterCallback<DetachFromPanelEvent>(_ =>
            {
                unsubscribe(OnBucketUpdated);
                Undo.undoRedoPerformed -= OnUndoRedo;
            });

            return root;
        }

        /// <summary>The text beside a Folder row's object field: the folder's location, or a dimmed hint when the row is empty.</summary>
        internal static Label MakeLocationLabel(Object? source)
        {
            if (source)
            {
                return new Label(FolderOf(AssetDatabase.GetAssetPath(source))) { name = "FolderLocation" };
            }

            // A disabled label takes Unity's own greyed-out text colour, so no colour value is hand-picked.
            Label empty = new Label(NoFolderText) { name = "FolderLocation", tooltip = NoFolderTooltip };
            empty.SetEnabled(false);
            return empty;
        }

        private static VisualElement MakeRow(BucketRow row)
        {
            VisualElement line = new VisualElement();
            line.style.flexDirection = FlexDirection.Row;
            Label name = new Label(row.Name) { name = "RowName" };
            name.style.minWidth = 120;
            line.Add(name);
            ObjectField asset = new ObjectField { objectType = typeof(Object), allowSceneObjects = false, value = row.Asset };
            asset.style.minWidth = 160;
            asset.RegisterValueChangedCallback(_ => asset.SetValueWithoutNotify(row.Asset));
            line.Add(asset);
            Label folder = new Label(row.Folder);
            folder.style.flexGrow = 1;
            line.Add(folder);
            return line;
        }
    }
}
