#nullable enable
using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Serialization;

namespace Toolbox.Core
{
    /// <summary>
    /// Draws this object's UI on top of everything while enabled, by giving each canvas renderer a copy of its material with the
    /// depth test set to Always. Derived from CoreUtils AlwaysOnTop; the Delay system is replaced by awaiting a frame count.
    /// CoreUtils created a new material on every enable and disable and never destroyed any. The copies are now remembered,
    /// the original material is put back (and the copy destroyed) on disable, and any left are destroyed with this component.
    /// </summary>
    public class AlwaysOnTop : MonoBehaviour
    {
        private const int StartDelayFrames = 5;
        private static readonly int s_ZTestMode = Shader.PropertyToID("unity_GUIZTestMode");

        [FormerlySerializedAs("IncludeChildren")]
        [SerializeField] private bool _includeChildren = true;

        private readonly Dictionary<CanvasRenderer, (Material original, Material copy)> _copies = new Dictionary<CanvasRenderer, (Material original, Material copy)>();
        private CancellationTokenSource? _start;

        /// <summary>True when child objects' canvas renderers are included as well as this object's own.</summary>
        public bool IncludeChildren
        {
            get => _includeChildren;
            set => _includeChildren = value;
        }

        /// <summary>How many material copies are currently held (one per canvas renderer that is drawn on top).</summary>
        internal int CopyCount => _copies.Count;

        private void OnEnable()
        {
            _start = CancellationTokenSource.CreateLinkedTokenSource(destroyCancellationToken);
            _ = StartAfterDelay(_start.Token);
        }

        private void OnDisable()
        {
            _start?.Cancel();
            _start?.Dispose();
            _start = null;
            Restore();
        }

        private async Awaitable StartAfterDelay(CancellationToken token)
        {
            try
            {
                await Wait.Frames(StartDelayFrames, token);
            }
            catch (OperationCanceledException)
            {
                return;
            }

            Apply();
        }

        private void Apply()
        {
            if (this == null || AppTracker.IsQuitting || !isActiveAndEnabled)
            {
                return;
            }

            CanvasRenderer[] renderers = _includeChildren ? GetComponentsInChildren<CanvasRenderer>(true) : GetComponents<CanvasRenderer>();
            foreach (CanvasRenderer r in renderers)
            {
                if (r.materialCount == 0)
                {
                    continue;
                }

                Material current = r.GetMaterial(0);
                if (_copies.TryGetValue(r, out (Material original, Material copy) held))
                {
                    if (current == held.copy)
                    {
                        continue;
                    }

                    // Something replaced our copy (the graphic refreshed its material): drop the stale copy and redo it.
                    Destroy(held.copy);
                }

                Material copy = new Material(current);
                copy.SetInt(s_ZTestMode, (int)CompareFunction.Always);
                r.SetMaterial(copy, 0);
                _copies[r] = (current, copy);
            }
        }

        private void Restore()
        {
            foreach (KeyValuePair<CanvasRenderer, (Material original, Material copy)> pair in _copies)
            {
                CanvasRenderer renderer = pair.Key;
                Material copy = pair.Value.copy;
                if (renderer != null && !AppTracker.IsQuitting && renderer.materialCount > 0 && renderer.GetMaterial(0) == copy)
                {
                    renderer.SetMaterial(pair.Value.original, 0);
                }

                if (copy != null)
                {
                    Destroy(copy);
                }
            }

            _copies.Clear();
        }
    }
}
