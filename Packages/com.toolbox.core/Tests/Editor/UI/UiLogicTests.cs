#nullable enable
using NUnit.Framework;
using UnityEngine;

namespace Toolbox.Core.Tests.Editor
{
    /// <summary>Plain-logic tests for the UI components: aspect-ratio viewport maths and the anti-aliasing amount.</summary>
    public class UiLogicTests
    {
        private const float Wide = 16f / 9f;

        [Test]
        public void ViewportFor_SameAspect_FillsWindow()
        {
            Assert.AreEqual(new Rect(0, 0, 1, 1), LockAspectRatio.ViewportFor(Wide, Wide));
            Assert.AreEqual(new Rect(0, 0, 1, 1), LockAspectRatio.ViewportFor(Wide + 0.005f, Wide), "within tolerance");
        }

        [Test]
        public void ViewportFor_WiderWindow_Pillarboxes()
        {
            // 32:9 window with a 16:9 view: the view takes half the width, centred.
            Rect rect = LockAspectRatio.ViewportFor(32f / 9f, Wide);
            Assert.AreEqual(0.25f, rect.x, 0.0001f);
            Assert.AreEqual(0.5f, rect.width, 0.0001f);
            Assert.AreEqual(0f, rect.y);
            Assert.AreEqual(1f, rect.height);
        }

        [Test]
        public void ViewportFor_TallerWindow_Letterboxes()
        {
            // 16:18 window with a 16:9 view: the view takes half the height, centred.
            Rect rect = LockAspectRatio.ViewportFor(16f / 18f, Wide);
            Assert.AreEqual(0f, rect.x);
            Assert.AreEqual(1f, rect.width);
            Assert.AreEqual(0.25f, rect.y, 0.0001f);
            Assert.AreEqual(0.5f, rect.height, 0.0001f);
        }

        [Test]
        public void ViewportFor_BadAspects_FillWindowInsteadOfDividingByZero()
        {
            Assert.AreEqual(new Rect(0, 0, 1, 1), LockAspectRatio.ViewportFor(Wide, 0f));
            Assert.AreEqual(new Rect(0, 0, 1, 1), LockAspectRatio.ViewportFor(0f, Wide));
        }

        [Test]
        public void Apply_SetsCameraRect_AndSkipsUnchangedAspect()
        {
            GameObject go = new GameObject("aspect", typeof(Camera));
            try
            {
                LockAspectRatio lockAspect = go.AddComponent<LockAspectRatio>();
                Camera cam = go.GetComponent<Camera>();
                lockAspect.Apply(32f / 9f);
                Assert.AreEqual(0.5f, cam.rect.width, 0.0001f);

                cam.rect = new Rect(0, 0, 1, 1);
                lockAspect.Apply(32f / 9f);
                Assert.AreEqual(1f, cam.rect.width, "unchanged aspect leaves the camera alone");

                lockAspect.Apply(16f / 18f);
                Assert.AreEqual(0.5f, cam.rect.height, 0.0001f);
                lockAspect.Apply(Wide);
                Assert.AreEqual(new Rect(0, 0, 1, 1), cam.rect);
            }
            finally
            {
                Object.DestroyImmediate(go);
            }
        }

        private static int CameraCount() => Resources.FindObjectsOfTypeAll<Camera>().Length;

        [Test]
        public void BarCamera_ExistsWhileEnabled_WithRightSettings_AndIsGoneAfterDisable()
        {
            int before = CameraCount();
            GameObject go = new GameObject("aspect", typeof(Camera));
            try
            {
                Camera cam = go.GetComponent<Camera>();
                cam.depth = 5;
                LockAspectRatio lockAspect = go.AddComponent<LockAspectRatio>();
                Camera? bars = lockAspect.BarCamera;

                Assert.NotNull(bars);
                Assert.AreEqual(new Rect(0, 0, 1, 1), bars!.rect);
                Assert.AreEqual(4f, bars.depth, "one below the main camera");
                Assert.AreEqual(CameraClearFlags.SolidColor, bars.clearFlags);
                Assert.AreEqual(Color.black, bars.backgroundColor, "default bar colour");
                Assert.AreEqual(0, bars.cullingMask, "draws nothing, only clears");
                Assert.AreEqual(HideFlags.HideAndDontSave, bars.gameObject.hideFlags);
                Assert.AreEqual(before + 2, CameraCount());

                UnityEditor.SerializedObject so = new UnityEditor.SerializedObject(lockAspect);
                so.FindProperty("_barColour").colorValue = Color.red;
                so.ApplyModifiedPropertiesWithoutUndo();
                lockAspect.enabled = false;
                lockAspect.enabled = true;
                Assert.AreEqual(Color.red, lockAspect.BarCamera!.backgroundColor, "colour setting is used");

                lockAspect.enabled = false;
                Assert.IsNull(lockAspect.BarCamera);
                Assert.AreEqual(before + 1, CameraCount(), "bar camera removed");
            }
            finally
            {
                Object.DestroyImmediate(go);
            }

            Assert.AreEqual(before, CameraCount(), "nothing left behind");
        }

        [Test]
        public void ChangingAspectSetting_AppliesRectAtOnce()
        {
            GameObject go = new GameObject("aspect", typeof(Camera));
            try
            {
                LockAspectRatio lockAspect = go.AddComponent<LockAspectRatio>();
                Camera cam = go.GetComponent<Camera>();
                float screenAspect = (float)Screen.width / Screen.height;
                UnityEditor.SerializedObject so = new UnityEditor.SerializedObject(lockAspect);
                so.FindProperty("_aspectRatio").vector2Value = new Vector2(screenAspect * 2, 1);
                so.ApplyModifiedPropertiesWithoutUndo();
                Assert.AreEqual(0.5f, cam.rect.height, 0.001f, "wider than the window now, so bars above and below");
            }
            finally
            {
                Object.DestroyImmediate(go);
            }
        }

        [TestCase(false, 0, 0)]
        [TestCase(false, 5, 0)]
        [TestCase(true, 0, 2)]
        [TestCase(true, 2, 2)]
        [TestCase(true, 3, 4)]
        [TestCase(true, 5, 4)]
        public void AntialiasingAmount_FollowsSwitchAndQualityLevel(bool on, int level, int expected)
        {
            Assert.AreEqual(expected, AntialiasingOptionBinding.AmountFor(on, level));
        }
    }
}
