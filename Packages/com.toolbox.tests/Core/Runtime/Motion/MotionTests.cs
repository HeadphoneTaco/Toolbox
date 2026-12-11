#nullable enable
using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.TestTools;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace Toolbox.Core.Tests.PlayMode
{
    /// <summary>Play-mode tests for the motion components that need a running frame loop.</summary>
    public class MotionTests
    {
        private readonly List<Object> _made = new List<Object>();

        [SetUp]
        public void SetUp()
        {
            AppTracker.ResetState();
        }

        [TearDown]
        public void TearDown()
        {
            foreach (Object o in _made)
            {
                if (o != null)
                {
                    Object.Destroy(o);
                }
            }

            _made.Clear();
        }

        private T Track<T>(T o) where T : Object
        {
            _made.Add(o);
            return o;
        }

        private static Shader TintShader => Shader.Find("Sprites/Default");

        // Counts only materials a test could have made: Resources.FindObjectsOfTypeAll also returns material files and
        // Unity's hidden render and editor materials, which appear by themselves (#121).
        private static int MaterialCount
        {
            get
            {
                int count = 0;
                foreach (Material m in Resources.FindObjectsOfTypeAll<Material>())
                {
#if UNITY_EDITOR
                    if (UnityEditor.EditorUtility.IsPersistent(m))
                    {
                        continue;
                    }
#endif
                    if ((m.hideFlags & HideFlags.DontSave) != 0 || m.name.StartsWith("Hidden/"))
                    {
                        continue;
                    }

                    count++;
                }

                return count;
            }
        }

        private static IEnumerator Frames(int count)
        {
            for (int i = 0; i < count; i++)
            {
                yield return null;
            }
        }

        private GameObject MakeQuad(string name, Material material)
        {
            GameObject go = Track(GameObject.CreatePrimitive(PrimitiveType.Quad));
            go.name = name;
            go.GetComponent<MeshRenderer>().sharedMaterial = material;
            return go;
        }

        [UnityTest]
        public IEnumerator Bounce_AddedFromCode_HasNoCurveYetStillMoves()
        {
            GameObject go = Track(new GameObject("bounce"));
            go.AddComponent<Bounce>();
            yield return Frames(3);
            LogAssert.NoUnexpectedReceived();
            Assert.GreaterOrEqual(go.transform.localPosition.y, 0f);
        }

        [UnityTest]
        public IEnumerator Pulse_DisabledAfterAGraphicIsDestroyed_DoesNotThrow()
        {
            GameObject go = Track(new GameObject("pulse"));
            go.AddComponent<Image>();
            GameObject child = new GameObject("child");
            child.transform.SetParent(go.transform, false);
            Image childImage = child.AddComponent<Image>();
            Pulse pulse = go.AddComponent<Pulse>();
            yield return Frames(2);

            Object.Destroy(childImage);
            yield return null;
            pulse.enabled = false;
            yield return null;

            LogAssert.NoUnexpectedReceived();
            Assert.AreEqual(1f, go.GetComponent<Image>().color.a, 0.0001f, "disabling puts the faded-in alpha back");
        }

        [UnityTest]
        public IEnumerator PulseMaterial_TintsThroughBlocks_NeverClonesOrEditsTheMaterial()
        {
            Material material = Track(new Material(TintShader) { color = Color.red });
            GameObject go = MakeQuad("pulseQuad", material);
            go.SetActive(false);
            PulseMaterial pulse = go.AddComponent<PulseMaterial>();
            UiTestUtils.Set(pulse, "_curve", AnimationCurve.Constant(0, 1, 0.5f));
            int materialsBefore = MaterialCount;

            go.SetActive(true);
            yield return Frames(5);

            MeshRenderer renderer = go.GetComponent<MeshRenderer>();
            MaterialPropertyBlock block = new MaterialPropertyBlock();
            renderer.GetPropertyBlock(block, 0);
            Assert.AreEqual(0.5f, block.GetColor("_Color").r, 0.001f, "tint is half strength");
            Assert.AreEqual(Color.red, material.color, "the material itself is untouched");
            Assert.AreSame(material, renderer.sharedMaterial);
            Assert.AreEqual(materialsBefore, MaterialCount, "no material was cloned");

            for (int i = 0; i < 4; i++)
            {
                go.SetActive(false);
                go.SetActive(true);
                yield return null;
            }

            Assert.AreEqual(materialsBefore, MaterialCount, "re-enabling does not clone materials either");
            go.SetActive(false);
            renderer.GetPropertyBlock(block, 0);
            Assert.IsTrue(block.isEmpty, "disabling clears the tint");
        }

        [UnityTest]
        public IEnumerator ColorOffset_TintsTargetsThroughBlocks_NeverClonesOrEditsTheMaterial()
        {
            Material sourceMaterial = Track(new Material(TintShader) { color = new Color(1, 0, 0, 1) });
            Material otherMaterial = Track(new Material(TintShader) { color = Color.blue });
            GameObject source = MakeQuad("source", sourceMaterial);
            GameObject target = MakeQuad("target", otherMaterial);
            GameObject holder = Track(new GameObject("offset"));
            holder.SetActive(false);
            ColorOffset offset = holder.AddComponent<ColorOffset>();
            UiTestUtils.Set(offset, "_source", source.GetComponent<MeshRenderer>());
            UiTestUtils.Set(offset, "_targets", new Renderer?[] { target.GetComponent<MeshRenderer>() });
            UiTestUtils.Set(offset, "_colorFade", 0.25f);
            int materialsBefore = MaterialCount;

            holder.SetActive(true);
            yield return Frames(10);

            MeshRenderer targetRenderer = target.GetComponent<MeshRenderer>();
            MaterialPropertyBlock block = new MaterialPropertyBlock();
            targetRenderer.GetPropertyBlock(block);
            Assert.AreSame(sourceMaterial, targetRenderer.sharedMaterial, "target shows the source material");
            Assert.AreEqual(0.25f, block.GetColor("_Color").a, 0.001f);
            Assert.AreEqual(1f, block.GetColor("_Color").r, 0.001f);
            Assert.AreEqual(new Color(1, 0, 0, 1), sourceMaterial.color, "the source asset is untouched");
            Assert.AreEqual(materialsBefore, MaterialCount, "CoreUtils cloned a material per target every frame; none are cloned now");

            holder.SetActive(false);
            targetRenderer.GetPropertyBlock(block);
            Assert.IsTrue(block.isEmpty, "disabling clears the tint");
        }

        [UnityTest]
        public IEnumerator RotateRigidbody_SpinsAtTheGivenSpeed_PastTheDefaultCap()
        {
            GameObject go = Track(new GameObject("spinner"));
            Rigidbody body = go.AddComponent<Rigidbody>();
            body.useGravity = false;
            body.angularDamping = 0;
            go.AddComponent<RotateRigidbody>();

            yield return Frames(2);
            yield return new WaitForFixedUpdate();

            Assert.AreEqual(100f, body.angularVelocity.magnitude, 1f);
        }

        [UnityTest]
        public IEnumerator RandomRotate_WithNoRenderer_SpinsAroundItself()
        {
            GameObject go = Track(new GameObject("rotor"));
            go.transform.position = new Vector3(1, 2, 3);
            go.AddComponent<RandomRotate>();

            yield return Frames(5);

            LogAssert.NoUnexpectedReceived();
            Assert.AreEqual(new Vector3(1, 2, 3), go.transform.position, "pivot is its own position, so it does not move");
            Assert.AreNotEqual(Quaternion.identity, go.transform.rotation);
        }

        [UnityTest]
        public IEnumerator RandomRotate_FindsAChildRenderer()
        {
            Material material = Track(new Material(TintShader));
            GameObject child = MakeQuad("child", material);
            GameObject go = Track(new GameObject("rotor"));
            child.transform.SetParent(go.transform, false);
            child.transform.localPosition = new Vector3(2, 0, 0);
            go.AddComponent<RandomRotate>();

            yield return Frames(5);

            LogAssert.NoUnexpectedReceived();
            Assert.AreNotEqual(Quaternion.identity, go.transform.rotation);
        }

        [UnityTest]
        public IEnumerator RandomInitialRotation_StaysInRangeEveryTimeItIsEnabled()
        {
            GameObject go = Track(new GameObject("random"));
            go.SetActive(false);
            RandomInitialRotation random = go.AddComponent<RandomInitialRotation>();
            UiTestUtils.Set(random, "_min", 40f);
            UiTestUtils.Set(random, "_max", 50f);

            for (int i = 0; i < 20; i++)
            {
                go.SetActive(false);
                go.SetActive(true);
                float angle = Quaternion.Angle(Quaternion.identity, go.transform.localRotation);
                Assert.That(angle, Is.InRange(39.99f, 50.01f));
            }

            yield return null;
        }

        [UnityTest]
        public IEnumerator RotateWithTarget_FollowsTheTarget_AndRestartsCleanOnReEnable()
        {
            GameObject target = Track(new GameObject("target"));
            GameObject go = Track(new GameObject("gear"));
            go.SetActive(false);
            RotateWithTarget gear = go.AddComponent<RotateWithTarget>();
            UiTestUtils.Set(gear, "_target", target.transform);
            go.SetActive(true);

            target.transform.rotation = Quaternion.Euler(0, 30, 0);
            yield return new WaitForFixedUpdate();
            yield return new WaitForFixedUpdate();
            Assert.AreEqual(30f, go.transform.localRotation.eulerAngles.y, 0.5f);

            go.SetActive(false);
            Assert.AreEqual(0f, Quaternion.Angle(Quaternion.identity, go.transform.localRotation), 0.01f, "disabling restores the start rotation");
            go.SetActive(true);
            yield return new WaitForFixedUpdate();
            yield return new WaitForFixedUpdate();

            // CoreUtils kept the old 30 degrees of offset, so the object jumped back to 30 on the first step.
            Assert.AreEqual(0f, Quaternion.Angle(Quaternion.identity, go.transform.localRotation), 0.5f, "target has not moved since it was enabled");
        }

        [UnityTest]
        public IEnumerator RotateWithTarget_WithNoTargetOrACombinedAxis_DoesNotThrow()
        {
            GameObject go = Track(new GameObject("gear"));
            go.SetActive(false);
            RotateWithTarget gear = go.AddComponent<RotateWithTarget>();
            go.SetActive(true);
            yield return new WaitForFixedUpdate();
            yield return new WaitForFixedUpdate();

            UiTestUtils.Set(gear, "_target", go.transform);
            UiTestUtils.Set(gear, "_axis", Axis.X | Axis.Y);
            yield return new WaitForFixedUpdate();
            yield return new WaitForFixedUpdate();

            LogAssert.NoUnexpectedReceived();
        }

        [UnityTest]
        public IEnumerator FollowTargets_EmptyOrNullTargetList_DoesNotThrow()
        {
            GameObject go = Track(new GameObject("follower"));
            go.AddComponent<FollowTargets>();
            yield return Frames(3);
            LogAssert.NoUnexpectedReceived();
        }

        [UnityTest]
        public IEnumerator FollowTargets_PicksTheFirstActiveTarget_AndTurnsToMatchItWithNegativeSwim()
        {
            GameObject inactive = Track(new GameObject("inactive"));
            inactive.SetActive(false);
            GameObject active = Track(new GameObject("active"));
            active.transform.position = new Vector3(4, 0, 0);
            active.transform.rotation = Quaternion.Euler(0, 90, 0);
            GameObject go = Track(new GameObject("follower"));
            go.SetActive(false);
            FollowTargets follow = go.AddComponent<FollowTargets>();
            UiTestUtils.Set(follow, "_targets", new Transform?[] { null, inactive.transform, active.transform });
            UiTestUtils.Set(follow, "_rotationSwim", -5f);
            go.SetActive(true);

            yield return Frames(3);

            LogAssert.NoUnexpectedReceived();
            Assert.AreSame(active.transform, follow.Target);
            Assert.AreEqual(new Vector3(4, 0, 0), go.transform.position);
            Assert.AreEqual(0f, Quaternion.Angle(active.transform.rotation, go.transform.rotation), 0.1f);
        }

        private (GameObject go, CanvasRenderer renderer, Material original) MakeCanvasRenderer()
        {
            GameObject go = Track(new GameObject("onTop", typeof(CanvasRenderer)));
            go.SetActive(false);
            Material original = Track(new Material(Shader.Find("UI/Default")));
            CanvasRenderer renderer = go.GetComponent<CanvasRenderer>();
            renderer.materialCount = 1;
            renderer.SetMaterial(original, 0);
            return (go, renderer, original);
        }

        [UnityTest]
        public IEnumerator AlwaysOnTop_DrawsOnTopAfterFiveFrames_AndPutsTheOriginalBackOnDisable()
        {
            (GameObject go, CanvasRenderer renderer, Material original) = MakeCanvasRenderer();
            AlwaysOnTop top = go.AddComponent<AlwaysOnTop>();
            go.SetActive(true);

            yield return Frames(2);
            Assert.AreSame(original, renderer.GetMaterial(0), "nothing changes before the delay is up");
            yield return Frames(6);

            Assert.AreNotSame(original, renderer.GetMaterial(0));
            Assert.AreEqual((int)UnityEngine.Rendering.CompareFunction.Always, renderer.GetMaterial(0).GetInt("unity_GUIZTestMode"));
            Assert.AreEqual(1, top.CopyCount);

            go.SetActive(false);
            Assert.AreSame(original, renderer.GetMaterial(0), "disabling restores the original material");
            Assert.AreEqual(0, top.CopyCount);
        }

        [UnityTest]
        public IEnumerator AlwaysOnTop_DisabledBeforeTheDelay_ChangesNothing()
        {
            (GameObject go, CanvasRenderer renderer, Material original) = MakeCanvasRenderer();
            AlwaysOnTop top = go.AddComponent<AlwaysOnTop>();
            go.SetActive(true);
            yield return Frames(2);
            go.SetActive(false);
            yield return Frames(8);

            Assert.AreSame(original, renderer.GetMaterial(0));
            Assert.AreEqual(0, top.CopyCount);
        }

        [UnityTest]
        public IEnumerator AlwaysOnTop_RepeatedEnableDisable_LeaksNoMaterialInstances()
        {
            (GameObject go, _, _) = MakeCanvasRenderer();
            go.AddComponent<AlwaysOnTop>();
            int before = MaterialCount;

            for (int i = 0; i < 5; i++)
            {
                go.SetActive(true);
                yield return Frames(8);
                go.SetActive(false);
                yield return Frames(2);
            }

            Assert.AreEqual(before, MaterialCount, "CoreUtils left a new material behind on every enable and every disable");
        }

        [UnityTest]
        public IEnumerator AlwaysOnTop_Destroyed_DestroysItsCopy()
        {
            (GameObject go, _, _) = MakeCanvasRenderer();
            AlwaysOnTop top = go.AddComponent<AlwaysOnTop>();
            go.SetActive(true);
            yield return Frames(8);
            int withCopy = MaterialCount;

            Object.Destroy(top);
            yield return Frames(2);

            Assert.AreEqual(withCopy - 1, MaterialCount);
        }

        [UnityTest]
        public IEnumerator LookAtTarget_InPlayMode_KeepsFacingATargetThatMoves()
        {
            GameObject target = Track(new GameObject("look target"));
            target.transform.position = new Vector3(5, 0, 0);
            GameObject looker = Track(new GameObject("looker"));
            LookAtTarget look = looker.AddComponent<LookAtTarget>();
            UiTestUtils.Set(look, "_target", target.transform);

            yield return Frames(2);
            Assert.Less(Vector3.Angle(looker.transform.forward, Vector3.right), 0.1f, "faces the target on its first frames");

            target.transform.position = new Vector3(0, 3, -5);
            yield return Frames(2);
            Vector3 toTarget = (target.transform.position - looker.transform.position).normalized;
            Assert.Less(Vector3.Angle(looker.transform.forward, toTarget), 0.1f, "turns to follow once the target moves");
        }

        [UnityTest]
        public IEnumerator LookAtTarget_InPlayMode_WithFlip_KeepsItsBackToATargetThatMoves()
        {
            GameObject target = Track(new GameObject("look target"));
            target.transform.position = new Vector3(0, 0, 5);
            GameObject looker = Track(new GameObject("looker"));
            LookAtTarget look = looker.AddComponent<LookAtTarget>();
            UiTestUtils.Set(look, "_target", target.transform);
            UiTestUtils.Set(look, "_flip", true);

            yield return Frames(2);
            Assert.Less(Vector3.Angle(looker.transform.forward, Vector3.back), 0.1f, "faces away on its first frames");

            target.transform.position = new Vector3(-4, 2, 0);
            yield return Frames(2);
            Vector3 away = (looker.transform.position - target.transform.position).normalized;
            Assert.Less(Vector3.Angle(looker.transform.forward, away), 0.1f, "keeps facing away once the target moves");
        }
    }
}
