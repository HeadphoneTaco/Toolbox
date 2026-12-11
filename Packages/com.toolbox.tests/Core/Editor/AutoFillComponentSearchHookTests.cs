using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Toolbox.Core.Editor;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;

namespace Toolbox.Core.Tests.Editor
{
    public class AutoFillComponentSearchHookTests
    {
        private const string Folder = "Assets/ToolboxCoreHookTemp";
        private const string PrefabPath = Folder + "/HookPrefab.prefab";

        private Func<Type, IReadOnlyList<string>> _savedHook;

        [SetUp]
        public void SetUp()
        {
            _savedHook = AutoFillAssetFinder.ComponentPrefabSearch;
            if (!AssetDatabase.IsValidFolder(Folder))
            {
                AssetDatabase.CreateFolder("Assets", "ToolboxCoreHookTemp");
            }

            GameObject go = new GameObject("HookPrefab");
            go.AddComponent<EnableOnBool>();
            PrefabUtility.SaveAsPrefabAsset(go, PrefabPath);
            UnityEngine.Object.DestroyImmediate(go);
        }

        [TearDown]
        public void TearDown()
        {
            AutoFillAssetFinder.ComponentPrefabSearch = _savedHook;
            AssetDatabase.DeleteAsset(Folder);
        }

        [Test]
        public void TheHookAnswerReplacesTheAssetSearchForAComponent()
        {
            string guid = AssetDatabase.AssetPathToGUID(PrefabPath);
            Type asked = null;
            AutoFillAssetFinder.ComponentPrefabSearch = type =>
            {
                asked = type;
                return new[] { guid };
            };

            List<string> found = AutoFillAssetFinder.FindGuids(typeof(EnableOnBool), null, null);

            Assert.AreEqual(typeof(EnableOnBool), asked);
            CollectionAssert.AreEqual(new[] { guid }, found);
        }

        [Test]
        public void NullFromTheHookMeansSearchNormally()
        {
            AutoFillAssetFinder.ComponentPrefabSearch = _ => null;

            List<string> found = AutoFillAssetFinder.FindGuids(typeof(EnableOnBool), null, null);

            CollectionAssert.Contains(found, AssetDatabase.AssetPathToGUID(PrefabPath));
        }

        [Test]
        public void AHookThatThrowsFallsBackToTheNormalSearchWithAWarning()
        {
            AutoFillAssetFinder.ComponentPrefabSearch = _ => throw new InvalidOperationException("boom");
            LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex("Auto Fill: the fast prefab search failed.*boom"));

            List<string> found = AutoFillAssetFinder.FindGuids(typeof(EnableOnBool), null, null);

            CollectionAssert.Contains(found, AssetDatabase.AssetPathToGUID(PrefabPath));
        }

        [Test]
        public void TheHookIsNotAskedWhenTheFieldHasAFilterOrAFolderOrIsNotAComponent()
        {
            int calls = 0;
            AutoFillAssetFinder.ComponentPrefabSearch = _ =>
            {
                calls++;
                return null;
            };

            AutoFillAssetFinder.FindGuids(typeof(EnableOnBool), "HookPrefab", null);
            AutoFillAssetFinder.FindGuids(typeof(EnableOnBool), null, Folder);
            AutoFillAssetFinder.FindGuids(typeof(TestAssetData), null, null);

            Assert.AreEqual(0, calls);
        }
    }
}
