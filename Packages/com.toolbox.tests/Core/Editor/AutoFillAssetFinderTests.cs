using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using Toolbox.Core.Editor;

namespace Toolbox.Core.Tests.Editor
{
    public class AutoFillAssetFinderTests
    {
        private const string Folder = "Assets/ToolboxCoreTestTemp";
        private const string AssetPath = Folder + "/ToolboxTestAsset.asset";

        [SetUp]
        public void SetUp()
        {
            if (!AssetDatabase.IsValidFolder(Folder))
            {
                AssetDatabase.CreateFolder("Assets", "ToolboxCoreTestTemp");
            }

            AssetDatabase.CreateAsset(ScriptableObject.CreateInstance<TestAssetData>(), AssetPath);
            AssetDatabase.SaveAssets();
        }

        [TearDown]
        public void TearDown()
        {
            AssetDatabase.DeleteAsset(Folder);
        }

        [Test]
        public void FindsKnownAssetByType()
        {
            string expected = AssetDatabase.AssetPathToGUID(AssetPath);
            List<string> guids = AutoFillAssetFinder.FindGuids(typeof(TestAssetData), null, null);
            CollectionAssert.Contains(guids, expected);
            Assert.IsNotNull(AutoFillAssetFinder.LoadAsset(expected, typeof(TestAssetData)));
        }

        [Test]
        public void SearchFolderRestrictsResults()
        {
            string expected = AssetDatabase.AssetPathToGUID(AssetPath);
            Assert.IsEmpty(AutoFillAssetFinder.FindGuids(typeof(TestAssetData), null, "Assets/DoesNotExist"));
            CollectionAssert.Contains(AutoFillAssetFinder.FindGuids(typeof(TestAssetData), null, Folder), expected);
        }

        [Test]
        public void FilterAddsTypeUnlessCustomHasOne()
        {
            Assert.AreEqual("t:TestAssetData", AutoFillAssetFinder.BuildFilter(typeof(TestAssetData), null));
            Assert.AreEqual("t:TestAssetData foo", AutoFillAssetFinder.BuildFilter(typeof(TestAssetData), "foo"));
            Assert.AreEqual("t:Material", AutoFillAssetFinder.BuildFilter(typeof(TestAssetData), "t:Material"));
            Assert.AreEqual("t:GameObject", AutoFillAssetFinder.BuildFilter(typeof(TestMarkerBehaviour), ""));
        }

        private static List<AssetDropdownItem> Sample()
        {
            return new List<AssetDropdownItem>
            {
                new AssetDropdownItem("g2", "Zebra", "Assets/Zebra.asset"),
                new AssetDropdownItem("g1", "apple", "Assets/apple.asset"),
                new AssetDropdownItem("g3", "Banana", "Assets/Banana.asset")
            };
        }

        [Test]
        public void BuildItemsSortsAndPrependsNone()
        {
            List<AssetDropdownItem> items = AutoFillAssetFinder.BuildItems(Sample(), true);
            Assert.AreEqual(4, items.Count);
            Assert.IsTrue(items[0].IsNone);
            Assert.AreEqual("apple", items[1].Name);
            Assert.AreEqual("Zebra", items[3].Name);
            Assert.AreEqual(3, AutoFillAssetFinder.BuildItems(Sample(), false).Count);
        }

        [Test]
        public void FilterMatchesNameIgnoringCase()
        {
            List<AssetDropdownItem> items = AutoFillAssetFinder.BuildItems(Sample(), false);
            Assert.AreEqual(3, AutoFillAssetFinder.Filter(items, "").Count);
            List<AssetDropdownItem> result = AutoFillAssetFinder.Filter(items, "AN");
            Assert.AreEqual(1, result.Count);
            Assert.AreEqual("Banana", result[0].Name);
            Assert.IsEmpty(AutoFillAssetFinder.Filter(items, "xyz"));
        }

        [Test]
        public void ChooseDefaultHonoursNameAndCanBeNull()
        {
            List<AssetDropdownItem> items = AutoFillAssetFinder.BuildItems(Sample(), false);
            Assert.AreEqual("apple", AutoFillAssetFinder.ChooseDefault(items, false, null).Name);
            Assert.AreEqual("Zebra", AutoFillAssetFinder.ChooseDefault(items, false, "zebra").Name);
            Assert.IsNull(AutoFillAssetFinder.ChooseDefault(items, true, "zebra"));
        }
    }
}
