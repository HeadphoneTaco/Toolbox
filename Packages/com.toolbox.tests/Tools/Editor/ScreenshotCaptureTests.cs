#nullable enable
using System;
using System.IO;
using NUnit.Framework;
using Toolbox.Tools.Editor;
using UnityEngine;

namespace Toolbox.Tools.Tests.Editor
{
    public class ScreenshotCaptureTests
    {
        private GameObject? _go;
        private Camera? _camera;
        private string _folder = "";

        [SetUp]
        public void SetUp()
        {
            _go = new GameObject("ShotCam");
            _camera = _go.AddComponent<Camera>();
            _camera.backgroundColor = new Color(1f, 0f, 0f, 1f);
            _camera.clearFlags = CameraClearFlags.SolidColor;
            _folder = Path.Combine(Path.GetTempPath(), "toolbox-shot-" + Guid.NewGuid().ToString("N"));
        }

        [TearDown]
        public void TearDown()
        {
            if (_go != null)
            {
                UnityEngine.Object.DestroyImmediate(_go);
            }

            if (Directory.Exists(_folder))
            {
                Directory.Delete(_folder, true);
            }
        }

        private static ScreenshotOptions Options(int w, int h, int m, bool transparent = false)
        {
            return new ScreenshotOptions { Width = w, Height = h, Multiplier = m, Transparent = transparent };
        }

        [Test]
        public void Render_OutputSizeIsWidthHeightTimesMultiplier()
        {
            Texture2D shot = ScreenshotCapture.Render(_camera!, Options(64, 32, 3));
            Assert.AreEqual(192, shot.width);
            Assert.AreEqual(96, shot.height);
            UnityEngine.Object.DestroyImmediate(shot);
        }

        [Test]
        public void Render_RestoresCameraAndReleasesRenderTexture()
        {
            RenderTexture own = new RenderTexture(8, 8, 0);
            _camera!.targetTexture = own;
                        Texture2D shot = ScreenshotCapture.Render(_camera, Options(37, 23, 1, true));
            UnityEngine.Object.DestroyImmediate(shot);
            Assert.AreSame(own, _camera.targetTexture, "targetTexture must be what it was before");
            Assert.AreEqual(CameraClearFlags.SolidColor, _camera.clearFlags);
            Assert.AreEqual(1f, _camera.backgroundColor.a);
            foreach (RenderTexture rt in Resources.FindObjectsOfTypeAll<RenderTexture>())
            {
                Assert.AreNotEqual(ScreenshotCapture.TempTextureName, rt.name, "the temporary render texture must be destroyed");
            }

            _camera.targetTexture = null;
            own.Release();
            UnityEngine.Object.DestroyImmediate(own);
        }

        [Test]
        public void Render_RestoresNullTargetAndActiveTexture()
        {
            RenderTexture? active = RenderTexture.active;
            Texture2D shot = ScreenshotCapture.Render(_camera!, Options(16, 16, 1));
            UnityEngine.Object.DestroyImmediate(shot);
            Assert.IsNull(_camera!.targetTexture);
            Assert.AreSame(active, RenderTexture.active);
        }

        [Test]
        public void Render_Transparent_BackgroundPixelHasZeroAlpha()
        {
            Texture2D shot = ScreenshotCapture.Render(_camera!, Options(16, 16, 1, true));
            Assert.AreEqual(0f, shot.GetPixel(8, 8).a, 0.01f);
            UnityEngine.Object.DestroyImmediate(shot);
        }

        [Test]
        public void Render_Transparent_WithUrpPostProcessingOn_KeepsAlphaAndRestoresPostProcessing()
        {
            Type? dataType = FindType("UnityEngine.Rendering.Universal.UniversalAdditionalCameraData");
            if (dataType == null)
            {
                Assert.Ignore("URP is not installed in this project, so there is no post-processing to switch.");
            }

            Component data = _go!.GetComponent(dataType!) ?? _go.AddComponent(dataType!);
            System.Reflection.PropertyInfo post = dataType!.GetProperty("renderPostProcessing")!;
            post.SetValue(data, true);

            Texture2D shot = ScreenshotCapture.Render(_camera!, Options(16, 16, 1, true));
            float alpha = shot.GetPixel(8, 8).a;
            UnityEngine.Object.DestroyImmediate(shot);

            Assert.AreEqual(0f, alpha, 0.01f, "post-processing replaced the transparent background");
            Assert.IsTrue((bool)post.GetValue(data), "post-processing must be switched back on after the shot");
        }

        private static Type? FindType(string fullName)
        {
            foreach (System.Reflection.Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                Type? type = assembly.GetType(fullName);
                if (type != null)
                {
                    return type;
                }
            }

            return null;
        }

        [Test]
        public void Render_Opaque_BackgroundPixelIsCameraColour()
        {
            Texture2D shot = ScreenshotCapture.Render(_camera!, Options(16, 16, 1));
            Color c = shot.GetPixel(8, 8);
            Assert.AreEqual(1f, c.r, 0.02f);
            Assert.AreEqual(0f, c.g, 0.02f);
            UnityEngine.Object.DestroyImmediate(shot);
        }

        [Test]
        public void Render_BadOptionsThrowAndLeaveCameraAlone()
        {
            Assert.Throws<ArgumentException>(() => ScreenshotCapture.Render(_camera!, Options(0, 10, 1)));
            Assert.IsNull(_camera!.targetTexture);
        }

        [Test]
        public void Validate_RejectsBadSizes()
        {
            Assert.IsNotNull(ScreenshotCapture.Validate(Options(0, 10, 1)));
            Assert.IsNotNull(ScreenshotCapture.Validate(Options(10, -1, 1)));
            Assert.IsNotNull(ScreenshotCapture.Validate(Options(10, 10, 0)));
            Assert.IsNotNull(ScreenshotCapture.Validate(Options(10, 10, 16)));
            Assert.IsNotNull(ScreenshotCapture.Validate(Options(SystemInfo.maxTextureSize, 10, 2)));
            Assert.IsNull(ScreenshotCapture.Validate(Options(10, 10, 2)));
        }

        [Test]
        public void BuildFileName_ReplacesTokensAndAddsExtension()
        {
            ScreenshotOptions o = Options(100, 50, 2);
            string name = ScreenshotCapture.BuildFileName(o, new DateTime(2026, 1, 2, 3, 4, 5));
            Assert.AreEqual("screen_200x100_2026-01-02_03-04-05.png", name);
            o.NamePattern = "my:shot/{width}";
            Assert.AreEqual("my_shot_200.png", ScreenshotCapture.BuildFileName(o, DateTime.Now));
            o.NamePattern = "";
            StringAssert.StartsWith("screen_", ScreenshotCapture.BuildFileName(o, DateTime.Now));
        }

        [Test]
        public void TakeAndSave_WritesValidPngOfTheRightSize()
        {
            ScreenshotOptions o = Options(40, 20, 2);
            o.Folder = _folder;
            string path = ScreenshotCapture.TakeAndSave(_camera!, o, new DateTime(2026, 1, 2, 3, 4, 5));
            Assert.IsTrue(File.Exists(path));
            Assert.AreEqual(_folder, Path.GetDirectoryName(path));
            Texture2D read = new Texture2D(2, 2);
            Assert.IsTrue(read.LoadImage(File.ReadAllBytes(path)));
            Assert.AreEqual(80, read.width);
            Assert.AreEqual(40, read.height);
            UnityEngine.Object.DestroyImmediate(read);
        }

        [Test]
        public void TakeAndSave_SameSecondDoesNotOverwrite()
        {
            ScreenshotOptions o = Options(8, 8, 1);
            o.Folder = _folder;
            DateTime t = new DateTime(2026, 1, 2, 3, 4, 5);
            string a = ScreenshotCapture.TakeAndSave(_camera!, o, t);
            string b = ScreenshotCapture.TakeAndSave(_camera!, o, t);
            Assert.AreNotEqual(a, b);
            Assert.IsTrue(File.Exists(a) && File.Exists(b));
        }

        [Test]
        public void TakeAndSave_FolderInsideProject_ReturnsNoBackslash()
        {
            string folder = "Assets/ShotSlashTest_" + Guid.NewGuid().ToString("N");
            try
            {
                ScreenshotOptions o = Options(8, 8, 1);
                o.Folder = folder;
                DateTime t = new DateTime(2026, 1, 2, 3, 4, 5);
                string first = ScreenshotCapture.TakeAndSave(_camera!, o, t);
                string second = ScreenshotCapture.TakeAndSave(_camera!, o, t);
                StringAssert.StartsWith(folder + "/", first);
                StringAssert.EndsWith("_1.png", second);
                Assert.IsFalse(first.Contains("\\"), first);
                Assert.IsFalse(second.Contains("\\"), second);
            }
            finally
            {
                if (Directory.Exists(folder))
                {
                    Directory.Delete(folder, true);
                }

                if (File.Exists(folder + ".meta"))
                {
                    File.Delete(folder + ".meta");
                }
            }
        }

        [Test]
        public void TakeAndSave_FullPathOutsideProject_ReturnsNoBackslash()
        {
            ScreenshotOptions o = Options(8, 8, 1);
            o.Folder = _folder.Replace('\\', '/');
            DateTime t = new DateTime(2026, 1, 2, 3, 4, 5);
            string first = ScreenshotCapture.TakeAndSave(_camera!, o, t);
            string second = ScreenshotCapture.TakeAndSave(_camera!, o, t);
            Assert.IsFalse(first.Contains("\\"), first);
            Assert.IsFalse(second.Contains("\\"), second);
            StringAssert.EndsWith("_1.png", second);
            Assert.IsTrue(File.Exists(second));
        }

        [Test]
        public void TakeAndSave_EmptyFolderThrowsInsteadOfWritingToRoot()
        {
            Assert.Throws<ArgumentException>(() => ScreenshotCapture.TakeAndSave(_camera!, Options(8, 8, 1), DateTime.Now));
        }
    }
}
