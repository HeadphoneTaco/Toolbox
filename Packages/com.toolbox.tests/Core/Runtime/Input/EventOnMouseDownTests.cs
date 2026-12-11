#nullable enable
using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.TestTools;

namespace Toolbox.Core.Tests.PlayMode
{
    /// <summary>Play-mode tests for EventOnMouseDown: the global mode and the click-on-collider mode that replaces OnMouseDown.</summary>
    public class EventOnMouseDownTests : InputTestFixture
    {
        private Mouse _mouse = null!;
        private GameObject? _camera;
        private GameObject? _target;
        private GameObject? _blocker;
        private int _downs;
        private int _ups;

        public override void Setup()
        {
            base.Setup();
            _mouse = InputSystem.AddDevice<Mouse>();
            _downs = 0;
            _ups = 0;
        }

        public override void TearDown()
        {
            foreach (GameObject? go in new[] { _camera, _target, _blocker })
            {
                if (go != null)
                {
                    Object.DestroyImmediate(go);
                }
            }

            base.TearDown();
        }

        private EventOnMouseDown MakeComponent(GameObject host, bool global)
        {
            host.SetActive(false);
            EventOnMouseDown component = host.AddComponent<EventOnMouseDown>();
            UiTestUtils.Set(component, "_global", global);
            component.MouseDown.AddListener(() => _downs++);
            component.MouseUp.AddListener(() => _ups++);
            host.SetActive(true);
            return component;
        }

        // A camera looking down +Z at a box at the origin; the screen centre is over the box.
        private Camera MakeScene()
        {
            _camera = new GameObject("camera");
            _camera.transform.position = new Vector3(0, 0, -10);
            Camera camera = _camera.AddComponent<Camera>();
            _target = GameObject.CreatePrimitive(PrimitiveType.Cube);
            _target.transform.position = Vector3.zero;
            Physics.SyncTransforms();
            return camera;
        }

        private Vector2 Centre(Camera camera) => camera.pixelRect.center;

        private Vector2 Corner(Camera camera) => camera.pixelRect.min + new Vector2(2, 2);

        // Global mode

        [UnityTest]
        public IEnumerator Global_ClickFiresDownThenUp_WithNoEventSystem()
        {
            // CoreUtils read EventSystem.current without a null check, so a scene without one threw every frame.
            Assert.IsNull(UnityEngine.EventSystems.EventSystem.current);
            _target = new GameObject("host");
            MakeComponent(_target, true);

            Press(_mouse.leftButton);
            yield return null;
            Assert.AreEqual(1, _downs);
            Assert.AreEqual(0, _ups);

            Release(_mouse.leftButton);
            yield return null;
            Assert.AreEqual(1, _ups);
        }

        [UnityTest]
        public IEnumerator Global_Disabled_WhileHeld_DoesNotFireUpLater()
        {
            // CoreUtils kept "was down" across a disable, so the next enable fired a MouseUp that never had a MouseDown.
            _target = new GameObject("host");
            EventOnMouseDown component = MakeComponent(_target, true);
            Press(_mouse.leftButton);
            yield return null;
            Assert.AreEqual(1, _downs);

            _target.SetActive(false);
            Release(_mouse.leftButton);
            yield return null;
            _target.SetActive(true);
            yield return null;

            Assert.AreEqual(0, _ups);
            Assert.IsNotNull(component);
        }

        [UnityTest]
        public IEnumerator Global_ButtonAlreadyHeldBeforeItStarted_DoesNotFireDown()
        {
            // CoreUtils fired MouseDown for any held button it had not seen go down, such as one dragged off a UI element.
            Press(_mouse.leftButton);
            yield return null;
            yield return null;
            _target = new GameObject("host");
            MakeComponent(_target, true);

            yield return null;
            yield return null;
            Assert.AreEqual(0, _downs);

            Release(_mouse.leftButton);
            yield return null;
            Assert.AreEqual(0, _ups);
        }

        // Click on the collider

        [UnityTest]
        public IEnumerator Collider_ClickOnTheObject_FiresDown_ThenUpOnRelease()
        {
            Camera camera = MakeScene();
            MakeComponent(_target!, false);
            Set(_mouse.position, Centre(camera));
            yield return null;

            Press(_mouse.leftButton);
            yield return null;
            Assert.AreEqual(1, _downs);
            Assert.AreEqual(0, _ups);

            Release(_mouse.leftButton);
            yield return null;
            Assert.AreEqual(1, _ups);
        }

        [UnityTest]
        public IEnumerator Collider_ClickAwayFromTheObject_DoesNothing()
        {
            Camera camera = MakeScene();
            MakeComponent(_target!, false);
            Set(_mouse.position, Corner(camera));
            yield return null;

            Press(_mouse.leftButton);
            yield return null;
            Release(_mouse.leftButton);
            yield return null;

            Assert.AreEqual(0, _downs);
            Assert.AreEqual(0, _ups);
        }

        [UnityTest]
        public IEnumerator Collider_AnotherColliderInFront_BlocksTheClick()
        {
            Camera camera = MakeScene();
            MakeComponent(_target!, false);
            _blocker = GameObject.CreatePrimitive(PrimitiveType.Cube);
            _blocker.transform.position = new Vector3(0, 0, -3);
            Physics.SyncTransforms();
            Set(_mouse.position, Centre(camera));
            yield return null;

            Press(_mouse.leftButton);
            yield return null;

            Assert.AreEqual(0, _downs);
        }

        [UnityTest]
        public IEnumerator Collider_ReleaseElsewhere_StillFiresUp()
        {
            Camera camera = MakeScene();
            MakeComponent(_target!, false);
            Set(_mouse.position, Centre(camera));
            yield return null;
            Press(_mouse.leftButton);
            yield return null;

            Set(_mouse.position, Corner(camera));
            Release(_mouse.leftButton);
            yield return null;

            Assert.AreEqual(1, _ups);
        }

        [UnityTest]
        public IEnumerator Collider_OnlyTheClickedObjectFires()
        {
            Camera camera = MakeScene();
            MakeComponent(_target!, false);
            _blocker = GameObject.CreatePrimitive(PrimitiveType.Cube);
            _blocker.transform.position = new Vector3(6, 0, 0);
            int otherDowns = 0;
            _blocker.SetActive(false);
            EventOnMouseDown other = _blocker.AddComponent<EventOnMouseDown>();
            UiTestUtils.Set(other, "_global", false);
            other.MouseDown.AddListener(() => otherDowns++);
            _blocker.SetActive(true);
            Physics.SyncTransforms();
            Set(_mouse.position, Centre(camera));
            yield return null;

            Press(_mouse.leftButton);
            yield return null;

            Assert.AreEqual(1, _downs, "the object under the pointer fires");
            Assert.AreEqual(0, otherDowns, "the other object did not fire");
        }
    }
}
