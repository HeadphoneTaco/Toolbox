#nullable enable
using UnityEngine;
using UnityEngine.Serialization;

namespace Toolbox.Core
{
    /// <summary>
    /// Letterboxes or pillarboxes a camera so its view keeps a fixed aspect ratio. Derived from CoreUtils LockAspectRatio.
    /// While enabled it owns a hidden background camera that clears the whole window to the bar colour every frame,
    /// so nothing old shows in the bars (CoreUtils only set the camera rect and left the bars uncleared).
    /// </summary>
    [ExecuteAlways]
    public class LockAspectRatio : MonoBehaviour
    {
        internal const string BarCameraName = "Aspect Ratio Bars";

        [FormerlySerializedAs("m_AspectRatio")]
        [SerializeField] private Vector2 _aspectRatio = new Vector2(16, 9);

        [Tooltip("Colour of the bars outside the locked view")]
        [SerializeField] private Color _barColour = Color.black;

        private Camera? _cam;
        private Camera? _barCamera;
        private float _lastAspect;

        private float WantedAspectRatio => _aspectRatio.y > 0 ? _aspectRatio.x / _aspectRatio.y : 0;

        /// <summary>The hidden background camera, or null while this component is disabled.</summary>
        internal Camera? BarCamera => _barCamera;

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
            FindCamera();
        }

        private void OnEnable()
        {
            FindCamera();
            CreateBarCamera();
            _lastAspect = 0;
            Refresh();
        }

        private void OnDisable()
        {
            DestroyBarCamera();
        }

        private void OnValidate()
        {
            // Make the change show at once rather than waiting for the window to change.
            _lastAspect = 0;
            if (isActiveAndEnabled)
            {
                Refresh();
            }
        }

        private void Update()
        {
            Refresh();
        }

        private void FindCamera()
        {
            if (_cam != null)
            {
                return;
            }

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

        private void CreateBarCamera()
        {
            if (_barCamera != null)
            {
                return;
            }

            GameObject go = new GameObject(BarCameraName) { hideFlags = HideFlags.HideAndDontSave };
            _barCamera = go.AddComponent<Camera>();
            _barCamera.cullingMask = 0;
            _barCamera.clearFlags = CameraClearFlags.SolidColor;
            _barCamera.rect = new Rect(0, 0, 1, 1);
            _barCamera.useOcclusionCulling = false;
            SyncBarCamera();
        }

        private void DestroyBarCamera()
        {
            if (_barCamera == null)
            {
                return;
            }

            GameObject go = _barCamera.gameObject;
            _barCamera = null;
            if (Application.isPlaying)
            {
                Destroy(go);
            }
            else
            {
                DestroyImmediate(go);
            }
        }

        private void SyncBarCamera()
        {
            if (_barCamera == null)
            {
                return;
            }

            _barCamera.backgroundColor = _barColour;
            _barCamera.depth = _cam != null ? _cam.depth - 1 : -100;
        }

        private void Refresh()
        {
            SyncBarCamera();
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
#if UNITY_EDITOR
            // The Game view only redraws on its own events; ask for it now so the change shows at once.
            UnityEditor.EditorApplication.QueuePlayerLoopUpdate();
            UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
#endif
        }
    }
}
