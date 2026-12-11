#nullable enable
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Toolbox.Core.Editor;
using Toolbox.Tools.Editor.AssetUsages;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace Toolbox.Tools.Tests.Editor
{
    public class AssetUsageWindowTests : AssetUsagesTestBase
    {
        private AssetUsageWindow? _usageWindow;
        private AssetUsageAnalysisWindow? _analysisWindow;

        [TearDown]
        public void CloseWindows()
        {
            if (_usageWindow != null)
            {
                _usageWindow.Close();
            }

            if (_analysisWindow != null)
            {
                _analysisWindow.Close();
            }
        }

        [UnityTest]
        public IEnumerator SelectingAnAssetListsWhoUsesItAndWhatItUses()
        {
            ImportedChange(TexturePath, QuotedMaterialPath);
            _usageWindow = EditorWindow.CreateWindow<AssetUsageWindow>();
            yield return null;
            Object texture = AssetDatabase.LoadAssetAtPath<Object>(TexturePath);

            _usageWindow.SelectionChanged(new[] { texture }, false);
            yield return null;

            VisualElement root = _usageWindow.rootVisualElement;
            Assert.AreEqual("Referenced by 1 asset:", root.Q<Label>("used-by-header").text);
            Assert.AreEqual("Referencing 0 assets:", root.Q<Label>("using-header").text);
            List<FileEntry> usedBy = (List<FileEntry>)root.Q<ListView>("used-by-list").itemsSource;
            Assert.AreEqual(QuotedMaterialPath, usedBy.Single().Path);

            Object material = AssetDatabase.LoadAssetAtPath<Object>(QuotedMaterialPath);
            _usageWindow.SelectionChanged(new[] { material }, false);
            yield return null;

            Assert.AreEqual("Referencing 1 asset:", root.Q<Label>("using-header").text);
            Assert.IsTrue(((List<FileEntry>)root.Q<ListView>("using-list").itemsSource).Any(f => f.Path == TexturePath));
        }

        [UnityTest]
        public IEnumerator BackAndForwardReturnToEarlierSelections()
        {
            ImportedChange(TexturePath, QuotedMaterialPath);
            _usageWindow = EditorWindow.CreateWindow<AssetUsageWindow>();
            yield return null;
            Object texture = AssetDatabase.LoadAssetAtPath<Object>(TexturePath);
            Object material = AssetDatabase.LoadAssetAtPath<Object>(QuotedMaterialPath);
            VisualElement root = _usageWindow.rootVisualElement;

            _usageWindow.SelectionChanged(new[] { texture }, false);
            _usageWindow.SelectionChanged(new[] { material }, false);
            yield return null;

            Assert.IsTrue(root.Q<Button>("back").enabledSelf);
            Assert.IsFalse(root.Q<Button>("forward").enabledSelf);

            Selection.objects = new[] { texture };
            _usageWindow.SelectionChanged(Selection.objects, false);
            yield return null;

            Assert.IsTrue(root.Q<Button>("forward").enabledSelf, "going back to the earlier selection makes the later one available as forward");
        }

        [UnityTest]
        public IEnumerator ALockedSelectionKeepsShowingTheSameAsset()
        {
            ImportedChange(TexturePath, QuotedMaterialPath);
            _usageWindow = EditorWindow.CreateWindow<AssetUsageWindow>();
            yield return null;
            Object texture = AssetDatabase.LoadAssetAtPath<Object>(TexturePath);
            Object material = AssetDatabase.LoadAssetAtPath<Object>(QuotedMaterialPath);
            _usageWindow.SelectionChanged(new[] { texture }, false);
            _usageWindow.rootVisualElement.Q<Toggle>("lock").value = true;

            _usageWindow.SelectionChanged(new[] { material }, false);
            yield return null;

            CollectionAssert.AreEqual(new[] { texture }, _usageWindow.Info!.Targets);
        }

        [UnityTest]
        public IEnumerator TheListRefreshesWhenTheDatabaseChanges()
        {
            _usageWindow = EditorWindow.CreateWindow<AssetUsageWindow>();
            yield return null;
            Object texture = AssetDatabase.LoadAssetAtPath<Object>(TexturePath);
            _usageWindow.SelectionChanged(new[] { texture }, false);
            Assert.AreEqual("Referenced by 0 assets:", _usageWindow.rootVisualElement.Q<Label>("used-by-header").text);

            ImportedChange(TexturePath, QuotedMaterialPath);
            yield return null;

            Assert.AreEqual("Referenced by 1 asset:", _usageWindow.rootVisualElement.Q<Label>("used-by-header").text);
        }

        [UnityTest]
        public IEnumerator TheAnalysisWindowListsUsedAssetsAndFiltersByFileType()
        {
            ImportedChange(TexturePath, QuotedMaterialPath);
            _analysisWindow = EditorWindow.CreateWindow<AssetUsageAnalysisWindow>();
            yield return null;
            _analysisWindow.Reload();

            Assert.IsTrue(_analysisWindow.ShownFiles.Any(f => f.Path == TexturePath && f.ReferenceCount == 1));

            _analysisWindow.SetFilter(".png");
            Assert.IsTrue(_analysisWindow.ShownFiles.All(f => f.Path.EndsWith(".png", StringComparison.Ordinal)));
            Assert.IsTrue(_analysisWindow.ShownFiles.Any(f => f.Path == TexturePath));

            _analysisWindow.SetFilter(".mat");
            Assert.IsFalse(_analysisWindow.ShownFiles.Any(f => f.Path == TexturePath));

            _analysisWindow.SetFilter(AssetUsageAnalysisWindow.AllTypes);
            Assert.IsTrue(_analysisWindow.ShownFiles.Any(f => f.Path == TexturePath));
        }

        [Test]
        public void ASelectedFolderStandsForTheAssetsInsideIt()
        {
            Object folder = AssetDatabase.LoadAssetAtPath<Object>(Folder);

            Guid[] guids = new UsageInfo(new[] { folder }).Guids;

            CollectionAssert.IsSupersetOf(guids, new[] { Guid.Parse(TextureGuid), Guid.Parse(AssetDatabase.AssetPathToGUID(QuotedMaterialPath)) });
        }

        [Test]
        public void FindInHierarchyHasAUnityMethodToCall()
        {
            System.Reflection.MethodInfo? method = typeof(SearchableEditorWindow).GetMethod(
                "SearchForReferencesToInstanceID",
                System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);

            Assert.IsNotNull(method, "this Unity version has no SearchForReferencesToInstanceID; Find in Hierarchy would do nothing");
            Assert.AreEqual(typeof(EntityId), method!.GetParameters().Single().ParameterType);
        }
    }
}
