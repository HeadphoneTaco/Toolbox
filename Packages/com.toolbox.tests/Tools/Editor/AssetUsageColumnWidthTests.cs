#nullable enable
using System.Collections;
using NUnit.Framework;
using Toolbox.Tools.Editor.AssetUsages;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace Toolbox.Tools.Tests.Editor
{
    public class AssetUsageColumnWidthTests : AssetUsagesTestBase
    {
        private const string LongFolder = Folder + "/AVeryLongFolderNameForTheWidthCheck/AnotherLongFolderNameForTheWidthCheck";
        private const string LongTexturePath = LongFolder + "/ATextureWhoseFileNameIsDeliberatelyVeryLongToFillTheRightColumn.png";
        private const string MaterialPath = Folder + "/S.mat";
        private const string PrefabPath = Folder + "/P.prefab";

        private AssetUsageWindow? _window;

        [TearDown]
        public void CloseWindow()
        {
            if (_window != null)
            {
                _window.Close();
            }
        }

        [Test]
        public void AShortAndALongListEachGetTheirNeed()
        {
            float[] widths = AssetUsageColumnWidths.Compute(new float[] { 150, 600 }, 1100);

            Assert.AreEqual(150, widths[0], 0.001f);
            Assert.AreEqual(600, widths[1], 0.001f);
        }

        [Test]
        public void AShortLeftAndALongRightInANarrowWidthShrinkOnlyTheRight()
        {
            float[] widths = AssetUsageColumnWidths.Compute(new float[] { 100, 800 }, 500);

            Assert.AreEqual(100, widths[0], 0.001f);
            Assert.AreEqual(400, widths[1], 0.001f);
        }

        [Test]
        public void ALongLeftAndAShortRightInANarrowWidthShrinkOnlyTheLeft()
        {
            float[] widths = AssetUsageColumnWidths.Compute(new float[] { 800, 100 }, 500);

            Assert.AreEqual(400, widths[0], 0.001f);
            Assert.AreEqual(100, widths[1], 0.001f);
        }

        [Test]
        public void TwoListsBothLongerThanHalfTheWidthEachGetExactlyHalf()
        {
            float[] widths = AssetUsageColumnWidths.Compute(new float[] { 600, 900 }, 800);

            Assert.AreEqual(400, widths[0], 0.001f);
            Assert.AreEqual(400, widths[1], 0.001f);
        }

        [Test]
        public void ThreeColumnsShrinkTheLongestFirstAndKeepTheOneUnderTheCap()
        {
            float[] widths = AssetUsageColumnWidths.Compute(new float[] { 100, 500, 700 }, 700);

            Assert.AreEqual(100, widths[0], 0.001f);
            Assert.AreEqual(300, widths[1], 0.001f);
            Assert.AreEqual(300, widths[2], 0.001f);
        }

        [Test]
        public void AnEmptyListNeedsNothingAndTheOtherKeepsItsNeed()
        {
            float[] widths = AssetUsageColumnWidths.Compute(new float[] { 0, 400 }, 1000);

            Assert.AreEqual(0, widths[0], 0.001f);
            Assert.AreEqual(400, widths[1], 0.001f);
            Assert.AreEqual(new float[] { 0, 0 }, AssetUsageColumnWidths.Compute(new float[] { 0, 0 }, 1000));
        }

        [Test]
        public void SpareWidthNeverPushesAColumnPastItsNeed()
        {
            float[] widths = AssetUsageColumnWidths.Compute(new float[] { 100, 200 }, 5000);

            Assert.AreEqual(100, widths[0], 0.001f);
            Assert.AreEqual(200, widths[1], 0.001f);
        }

        [Test]
        public void AWidthOfZeroOrLessGivesZeroWidths()
        {
            float[] widths = AssetUsageColumnWidths.Compute(new float[] { 100, 200 }, -5);

            Assert.AreEqual(0, widths[0], 0.001f);
            Assert.AreEqual(0, widths[1], 0.001f);
        }

        [UnityTest]
        public IEnumerator TheWindowSizesItsColumnsByTheNamesTheyHold()
        {
            // S.mat uses a texture with a long path (long "Referencing" list); P.prefab uses S.mat (short "Referenced by" list).
            System.IO.Directory.CreateDirectory(LongFolder);
            Texture2D texture = new Texture2D(2, 2);
            System.IO.File.WriteAllBytes(LongTexturePath, texture.EncodeToPNG());
            Object.DestroyImmediate(texture);
            AssetDatabase.ImportAsset(LongTexturePath);

            Material material = new Material(Shader.Find("Sprites/Default"));
            AssetDatabase.CreateAsset(material, MaterialPath);
            material.SetTexture("_MainTex", AssetDatabase.LoadAssetAtPath<Texture2D>(LongTexturePath));
            EditorUtility.SetDirty(material);
            AssetDatabase.SaveAssets();

            GameObject holder = new GameObject("Holder");
            holder.AddComponent<MeshRenderer>().sharedMaterial = material;
            PrefabUtility.SaveAsPrefabAsset(holder, PrefabPath);
            Object.DestroyImmediate(holder);
            AssetDatabase.SaveAssets();
            ImportedChange(LongTexturePath, MaterialPath, PrefabPath);

            _window = EditorWindow.CreateWindow<AssetUsageWindow>();
            _window.position = new Rect(100, 100, 1100, 600);
            yield return null;
            _window.SelectionChanged(new[] { AssetDatabase.LoadAssetAtPath<Object>(MaterialPath) }, false);
            for (int i = 0; i < 5; i++)
            {
                yield return null;
            }

            VisualElement root = _window.rootVisualElement;
            VisualElement usedBy = root.Q<VisualElement>("used-by");
            VisualElement usingColumn = root.Q<VisualElement>("using");
            float available = root.Q<VisualElement>("columns").resolvedStyle.width;
            float[] needs = _window.ColumnNeeds;
            float[] expected = AssetUsageColumnWidths.Compute(needs, available);

            Assert.Greater(available, 900, "the window is about 1,100 px wide");
            Assert.Greater(needs[0], 0);
            Assert.Greater(needs[1], needs[0] * 2, "the Referencing list holds much longer names");
            Assert.AreEqual(expected[0], usedBy.resolvedStyle.width, 1f);
            Assert.AreEqual(expected[1], usingColumn.resolvedStyle.width, 1f);
            Assert.Less(usedBy.resolvedStyle.width, available / 2 - 50, "the short list no longer takes half the window");

            // Narrower, but still more than twice the short list's need: the longer list gives way, the short one keeps its need.
            _window.position = new Rect(100, 100, 450, 600);
            for (int i = 0; i < 5; i++)
            {
                yield return null;
            }

            available = root.Q<VisualElement>("columns").resolvedStyle.width;
            needs = _window.ColumnNeeds;
            Assert.Less(available, needs[0] + needs[1], "the window is too narrow for both lists");
            Assert.Greater(available, needs[0] * 2, "the short list still fits under half");
            Assert.AreEqual(needs[0], usedBy.resolvedStyle.width, 1f, "the shorter list keeps its full need");
            Assert.AreEqual(available - needs[0], usingColumn.resolvedStyle.width, 1.5f, "the longer list takes the whole shortfall");

            // Narrower still, both lists need more than half: each gets half, and neither collapses.
            _window.position = new Rect(100, 100, 300, 600);
            for (int i = 0; i < 5; i++)
            {
                yield return null;
            }

            available = root.Q<VisualElement>("columns").resolvedStyle.width;
            needs = _window.ColumnNeeds;
            Assert.Less(available, needs[0] * 2, "both lists need more than half");
            Assert.AreEqual(available / 2, usedBy.resolvedStyle.width, 1f);
            Assert.AreEqual(available / 2, usingColumn.resolvedStyle.width, 1f);
            Assert.Greater(usedBy.resolvedStyle.width, 20);
        }
    }
}
