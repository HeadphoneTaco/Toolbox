#nullable enable
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Toolbox.Core.Editor;
using Toolbox.Tools.Editor.AssetUsages;
using Toolbox.Tools.Tests.PlayMode;
using UnityEditor;
using UnityEngine;

namespace Toolbox.Tools.Tests.Editor
{
    /// <summary>Auto Fill's fast prefab search, answered from a temporary reference database.</summary>
    public class AutoFillPrefabSearchTests : AssetUsagesTestBase
    {
        private const string WithPath = Folder + "/With.prefab";
        private const string VariantPath = Folder + "/Variant.prefab";
        private const string WithoutPath = Folder + "/Without.prefab";
        private const string NestedPath = Folder + "/Nested.prefab";

        [SetUp]
        public void CreatePrefabs()
        {
            GameObject with = new GameObject("With");
            with.AddComponent<AssetUsagesTestComponent>();
            GameObject withAsset = PrefabUtility.SaveAsPrefabAsset(with, WithPath);
            Object.DestroyImmediate(with);

            GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(withAsset);
            PrefabUtility.SaveAsPrefabAsset(instance, VariantPath);
            Object.DestroyImmediate(instance);

            GameObject without = new GameObject("Without");
            PrefabUtility.SaveAsPrefabAsset(without, WithoutPath);
            Object.DestroyImmediate(without);

            // A prefab that only holds an instance of With as a child has no component of its own on the root.
            GameObject holder = new GameObject("Nested");
            GameObject child = (GameObject)PrefabUtility.InstantiatePrefab(withAsset);
            child.transform.SetParent(holder.transform);
            PrefabUtility.SaveAsPrefabAsset(holder, NestedPath);
            Object.DestroyImmediate(holder);

            AssetDatabase.SaveAssets();
            ImportedChange(WithPath, VariantPath, WithoutPath, NestedPath);
        }

        private static string Guid(string path)
        {
            return AssetDatabase.AssetPathToGUID(path);
        }

        [Test]
        public void TheFastSearchFindsPrefabsThatHoldTheComponentIncludingVariants()
        {
            IReadOnlyList<string>? answer = AutoFillPrefabSearch.Find(typeof(AssetUsagesTestComponent));

            Assert.IsNotNull(answer);
            CollectionAssert.Contains(answer, Guid(WithPath));
            CollectionAssert.Contains(answer, Guid(VariantPath), "a variant only names its base prefab, the base holds the script");
            CollectionAssert.DoesNotContain(answer, Guid(WithoutPath));
        }

        [Test]
        public void AutoFillListsTheSamePrefabsAsTheNormalSearch()
        {
            AutoFillAssetFinder.ComponentPrefabSearch = AutoFillPrefabSearch.Find;
            List<string> fast = AutoFillAssetFinder.FindGuids(typeof(AssetUsagesTestComponent), null, null);

            AutoFillAssetFinder.ComponentPrefabSearch = null;
            List<string> normal = AutoFillAssetFinder.FindGuids(typeof(AssetUsagesTestComponent), null, null);
            AutoFillAssetFinder.ComponentPrefabSearch = AutoFillPrefabSearch.Find;

            CollectionAssert.AreEquivalent(normal, fast);
            CollectionAssert.Contains(fast, Guid(WithPath));
            CollectionAssert.Contains(fast, Guid(VariantPath));
            CollectionAssert.DoesNotContain(fast, Guid(NestedPath), "the component is not on the nested prefab's root");
            CollectionAssert.DoesNotContain(fast, Guid(WithoutPath));
        }

        [Test]
        public void ABuiltInComponentGetsNoFastAnswerSoAutoFillSearchesNormally()
        {
            Assert.IsNull(AutoFillPrefabSearch.Find(typeof(Transform)));
            Assert.IsNull(AutoFillPrefabSearch.Find(typeof(Component)));
        }

        [Test]
        public void TheToolsPackageRegistersItsSearchWithAutoFill()
        {
            Assert.IsNotNull(AutoFillAssetFinder.ComponentPrefabSearch);
            Assert.AreEqual(1, AutoFillAssetFinder.ComponentPrefabSearch!.GetInvocationList().Length);
            Assert.AreEqual(nameof(AutoFillPrefabSearch.Find), AutoFillAssetFinder.ComponentPrefabSearch.Method.Name);
        }
    }
}
