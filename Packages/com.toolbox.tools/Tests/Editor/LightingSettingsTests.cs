using System;
using NUnit.Framework;
using Toolbox.Tools.Editor;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace Toolbox.Tools.Tests.Editor
{
    public class LightingSettingsTests
    {
        private Material _skyA;

        // Each NewScene replaces the one before, so scene A is gone when scene B is pasted into.
        // That is also the real workflow, and a paste must not depend on the source still existing.
        private static void NewScene()
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        }

        [SetUp]
        public void SetUp()
        {
            // HideAndDontSave keeps the material alive across NewScene, which unloads unused assets.
            _skyA = new Material(Shader.Find("Skybox/Procedural")) { hideFlags = HideFlags.HideAndDontSave };
            LightingClipboard.Clear();
            Undo.ClearAll();
        }

        [TearDown]
        public void TearDown()
        {
            LightingClipboard.Clear();
            Undo.ClearAll();
            NewScene();
            if (_skyA != null)
            {
                Object.DestroyImmediate(_skyA);
            }
        }

        private void ConfigureSceneA()
        {
            NewScene();
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.1f, 0.4f, 0.7f, 1f);
            RenderSettings.ambientIntensity = 1.7f;
            RenderSettings.fog = true;
            RenderSettings.fogColor = new Color(0.8f, 0.2f, 0.1f, 1f);
            RenderSettings.fogMode = FogMode.Exponential;
            RenderSettings.fogDensity = 0.07f;
            RenderSettings.skybox = _skyA;
            RenderSettings.reflectionBounces = 3;
            RenderSettings.reflectionIntensity = 0.4f;
            RenderSettings.haloStrength = 0.9f;
            var lighting = new LightingSettings { albedoBoost = 2.5f, indirectScale = 0.6f, lightmapResolution = 12f };
            Lightmapping.lightingSettings = lighting;
        }

        private static void AssertSceneMatchesA(Material expectedSky)
        {
            Assert.AreEqual(AmbientMode.Flat, RenderSettings.ambientMode);
            Assert.AreEqual(new Color(0.1f, 0.4f, 0.7f, 1f), RenderSettings.ambientLight);
            Assert.AreEqual(1.7f, RenderSettings.ambientIntensity, 0.0001f);
            Assert.IsTrue(RenderSettings.fog);
            Assert.AreEqual(new Color(0.8f, 0.2f, 0.1f, 1f), RenderSettings.fogColor);
            Assert.AreEqual(FogMode.Exponential, RenderSettings.fogMode);
            Assert.AreEqual(0.07f, RenderSettings.fogDensity, 0.0001f);
            Assert.AreSame(expectedSky, RenderSettings.skybox);
            Assert.AreEqual(3, RenderSettings.reflectionBounces);
            Assert.AreEqual(0.4f, RenderSettings.reflectionIntensity, 0.0001f);
            Assert.AreEqual(0.9f, RenderSettings.haloStrength, 0.0001f);
            Assert.IsTrue(Lightmapping.TryGetLightingSettings(out LightingSettings ls));
            Assert.AreEqual(2.5f, ls.albedoBoost, 0.0001f);
            Assert.AreEqual(0.6f, ls.indirectScale, 0.0001f);
            Assert.AreEqual(12f, ls.lightmapResolution, 0.0001f);
        }

        [Test]
        public void CopyThenPaste_DestinationWithoutLightingSettings_MatchesSource()
        {
            ConfigureSceneA();
            LightingClipboard.Copy();

            NewScene();
            Assert.IsTrue(LightingClipboard.Paste());

            AssertSceneMatchesA(_skyA);
        }

        [Test]
        public void CopyThenPaste_DestinationWithOwnLightingSettings_OverwritesValuesButKeepsItsObject()
        {
            ConfigureSceneA();
            LightingClipboard.Copy();

            NewScene();
            var own = new LightingSettings { albedoBoost = 1f, indirectScale = 1f };
            Lightmapping.lightingSettings = own;

            LightingClipboard.Paste();

            AssertSceneMatchesA(_skyA);
            Assert.IsTrue(Lightmapping.TryGetLightingSettings(out LightingSettings after));
            Assert.AreSame(own, after);
        }

        [Test]
        public void Paste_AfterSourceSceneIsClosed_StillWorks()
        {
            // The CoreUtils original kept a live SerializedObject of the source scene, which was
            // gone once that scene closed. The snapshot holds values instead.
            ConfigureSceneA();
            LightingClipboard.Copy();
            NewScene();

            Assert.IsTrue(LightingClipboard.Paste());

            Assert.AreEqual(0.07f, RenderSettings.fogDensity, 0.0001f);
            Assert.AreEqual(new Color(0.1f, 0.4f, 0.7f, 1f), RenderSettings.ambientLight);
        }

        [Test]
        public void Paste_ChangingTheSourceAfterCopy_DoesNotChangeWhatIsPasted()
        {
            ConfigureSceneA();
            LightingClipboard.Copy();
            RenderSettings.fogDensity = 0.5f;

            NewScene();
            LightingClipboard.Paste();

            Assert.AreEqual(0.07f, RenderSettings.fogDensity, 0.0001f);
        }

        [Test]
        public void Paste_WithoutCopy_ChangesNothing()
        {
            NewScene();
            RenderSettings.fogDensity = 0.33f;
            RenderSettings.ambientIntensity = 0.5f;

            Assert.IsFalse(LightingClipboard.HasCopy);
            Assert.IsFalse(LightingClipboard.Paste());

            Assert.AreEqual(0.33f, RenderSettings.fogDensity, 0.0001f);
            Assert.AreEqual(0.5f, RenderSettings.ambientIntensity, 0.0001f);
        }

        [Test]
        public void Paste_IsOneUndoStep()
        {
            ConfigureSceneA();
            LightingClipboard.Copy();

            NewScene();
            RenderSettings.fog = false;
            RenderSettings.fogDensity = 0.01f;
            RenderSettings.ambientIntensity = 1f;
            Undo.ClearAll();

            LightingClipboard.Paste();
            Assert.AreEqual("Paste Lighting Settings", Undo.GetCurrentGroupName());
            Assert.IsTrue(RenderSettings.fog);

            Undo.PerformUndo();

            Assert.IsFalse(RenderSettings.fog);
            Assert.AreEqual(0.01f, RenderSettings.fogDensity, 0.0001f);
            Assert.AreEqual(1f, RenderSettings.ambientIntensity, 0.0001f);
            Assert.AreNotEqual("Paste Lighting Settings", Undo.GetCurrentGroupName());
        }

        [Test]
        public void Paste_MarksTheDestinationSceneDirty()
        {
            ConfigureSceneA();
            LightingClipboard.Copy();

            NewScene();
            // New scenes start dirty; this just confirms paste leaves it dirty.
            LightingClipboard.Paste();

            Assert.IsTrue(SceneManager.GetActiveScene().isDirty);
        }

        [Test]
        public void ReflectedMembers_StillExistInThisUnityVersion()
        {
            Assert.IsTrue(
                LightingInternals.HasMethod(typeof(RenderSettings), LightingInternals.RenderSettingsMethod),
                "RenderSettings.GetRenderSettings is missing");
            Assert.IsTrue(
                LightingInternals.HasMethod(typeof(LightmapEditorSettings), LightingInternals.LightmapSettingsMethod),
                "LightmapEditorSettings.GetLightmapSettings is missing");
            Assert.IsNotNull(LightingInternals.GetRenderSettingsObject());
            Assert.IsNotNull(LightingInternals.GetLightmapSettingsObject());
        }

        [Test]
        public void MissingReflectedMember_FailsLoudlyWithTheMemberName()
        {
            Assert.IsFalse(LightingInternals.HasMethod(typeof(RenderSettings), "NoSuchMethodHere"));
            var e = Assert.Throws<InvalidOperationException>(
                () => LightingInternals.Invoke(typeof(RenderSettings), "NoSuchMethodHere"));
            StringAssert.Contains("RenderSettings.NoSuchMethodHere", e.Message);
        }

        [Test]
        public void SnapshotWithoutSourceLightingSettings_StillPastesRenderSettings()
        {
            NewScene();
            RenderSettings.fogDensity = 0.21f;
            LightingSnapshot snapshot = LightingSnapshot.Capture();
            Assert.IsFalse(snapshot.HasLightingSettings);

            NewScene();
            snapshot.Apply();

            Assert.AreEqual(0.21f, RenderSettings.fogDensity, 0.0001f);
        }
    }
}
