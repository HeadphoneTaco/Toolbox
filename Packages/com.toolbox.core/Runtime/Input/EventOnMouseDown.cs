#nullable enable
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

namespace Toolbox.Core
{
    /// <summary>
    /// Raises <see cref="MouseDown"/> and <see cref="MouseUp"/> for the primary pointer button (left mouse button,
    /// a touch or the pen tip).
    /// Global: fires for a press that does not start over UI, anywhere in the game.
    /// Not global: fires when the press lands on this object's collider, as Unity's OnMouseDown did. The Input System
    /// does not send OnMouseDown, so the press is turned into a ray from the camera under the pointer and compared
    /// with the first collider it hits. MouseUp fires when the button is released after such a press, wherever the
    /// pointer is by then (as OnMouseUp did).
    /// </summary>
    public class EventOnMouseDown : MonoBehaviour
    {
        [SerializeField, FormerlySerializedAs("m_Global")] private bool _global = true;

        public UnityEvent MouseDown = new UnityEvent();
        public UnityEvent MouseUp = new UnityEvent();

        private bool _mouseWasDown;

        private void OnDisable()
        {
            // A press that was in progress when this was switched off does not complete later.
            _mouseWasDown = false;
        }

        private void Update()
        {
            Pointer? pointer = Pointer.current;
            if (pointer == null)
            {
                return;
            }

            bool pressed = pointer.press.wasPressedThisFrame;
            bool released = pointer.press.wasReleasedThisFrame;

            if (pressed && !_mouseWasDown && IsPressOnTarget(pointer.position.ReadValue()))
            {
                _mouseWasDown = true;
                MouseDown.Invoke();
            }

            if ((released || !pointer.press.isPressed) && _mouseWasDown)
            {
                _mouseWasDown = false;
                MouseUp.Invoke();
            }
        }

        private bool IsPressOnTarget(Vector2 screenPosition)
        {
            if (_global)
            {
                EventSystem? eventSystem = EventSystem.current;
                return eventSystem == null || !eventSystem.IsPointerOverGameObject();
            }

            return HitsThisObject(screenPosition);
        }

        private bool HitsThisObject(Vector2 screenPosition)
        {
            Camera? camera = CameraUnder(screenPosition);
            if (camera == null)
            {
                return false;
            }

            Ray ray = camera.ScreenPointToRay(screenPosition);
            int mask = camera.eventMask & Physics.DefaultRaycastLayers;
            if (!Physics.Raycast(ray, out RaycastHit hit, camera.farClipPlane, mask, QueryTriggerInteraction.UseGlobal))
            {
                return false;
            }

            return hit.collider.gameObject == gameObject;
        }

        // The topmost enabled camera drawing to the screen whose viewport contains the point, as Unity's mouse events chose.
        private static Camera? CameraUnder(Vector2 screenPosition)
        {
            Camera? best = null;
            foreach (Camera candidate in Camera.allCameras)
            {
                if (candidate.targetTexture != null || !candidate.pixelRect.Contains(screenPosition))
                {
                    continue;
                }

                if (best == null || candidate.depth > best.depth)
                {
                    best = candidate;
                }
            }

            return best;
        }
    }
}
