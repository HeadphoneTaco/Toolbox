#nullable enable
using UnityEngine;
using UnityEngine.Serialization;

namespace Toolbox.Core
{
    /// <summary>Letterboxes or pillarboxes a camera so its view keeps a fixed aspect ratio. Derived from CoreUtils LockAspectRatio.</summary>
    [ExecuteAlways]
    public class LockAspectRatio : MonoBehaviour
    {
        [FormerlySerializedAs("m_AspectRatio")]
        [SerializeField] private Vector2 _aspectRatio = new Vector2(16, 9);

        private Camera? _cam;
        private float _lastAspect;

        private float WantedAspectRatio => _aspectRatio.y > 0 ? _aspectRatio.x / _aspectRatio.y : 0;

        /// <summary>The camera viewport rect that fits <paramref name="wanted"/> into a window of aspect <paramref name="current"/>.</summary>
        internal static Rect ViewportFor(float current, float wanted)
        {
            if (wanted <= 0 || current <= 0 || current.Approximately(wanted, 0.01f))
            {
                return new Rect(0f, 0f, 1f, 1f);
            }

            if (current > wanted)
            {
                // Pillarbox
                float inset = 1f - wanted / current;
                return new Rect(inset / 2, 0f, 1f - inset, 1f);
            }

            // Letterbox
            float vInset = 1f - current / wanted;
            return new Rect(0f, vInset / 2, 1f, 1f - vInset);
        }

        private void Awake()
        {
            _cam = GetComponent<Camera>();
            if (_cam == null)
            {
                _cam = Camera.main;
            }

            if (_cam == null)
            {
                Debug.LogError("No camera available", this);
            }
        }

        private void OnValidate()
        {
            // Make the next Update reapply even when the window did not change.
            _lastAspect = 0;
        }

        private void Update()
        {
            if (_cam == null || Screen.height <= 0)
            {
                return;
            }

            Apply((float)Screen.width / Screen.height);
        }

        /// <summary>Fits the camera for a window of aspect <paramref name="currentAspect"/>; does nothing when it is unchanged.</summary>
        internal void Apply(float currentAspect)
        {
            if (_cam == null || currentAspect.Approximately(_lastAspect, 0.01f))
            {
                return;
            }

            _lastAspect = currentAspect;
            _cam.rect = ViewportFor(currentAspect, WantedAspectRatio);
        }
    }
}
