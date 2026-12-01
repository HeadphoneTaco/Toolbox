#nullable enable
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace Toolbox.Core
{
    /// <summary>
    /// Pulses the colour and emission of the materials on this object's renderers (and its children's) along a looping curve.
    /// Derived from CoreUtils PulseMaterial. CoreUtils read <c>Renderer.materials</c>, which clones every material each time the
    /// component was enabled and never destroyed the clones; the tint is now applied through per-slot property blocks, so no
    /// material is cloned and no material asset is touched. Disabling restores the original look by clearing the blocks.
    /// </summary>
    public class PulseMaterial : MonoBehaviour
    {
        [FormerlySerializedAs("m_Curve")]
        [SerializeField] private AnimationCurve _curve = AnimationCurve.EaseInOut(0, 1, 1, 0);

        [FormerlySerializedAs("m_FadedIn")]
        [SerializeField] private float _fadedIn = 1f;

        [FormerlySerializedAs("m_FadeOut")]
        [SerializeField] private float _fadeOut;

        private readonly List<Slot> _slots = new List<Slot>();

        private void OnEnable()
        {
            if (_curve.postWrapMode != WrapMode.Loop && _curve.postWrapMode != WrapMode.PingPong)
            {
                _curve.postWrapMode = WrapMode.PingPong;
            }

            _slots.Clear();
            foreach (Renderer renderer in GetComponentsInChildren<Renderer>())
            {
                Material[] shared = renderer.sharedMaterials;
                for (int i = 0; i < shared.Length; i++)
                {
                    if (shared[i] != null)
                    {
                        _slots.Add(new Slot(renderer, i, shared[i]));
                    }
                }
            }
        }

        private void Update()
        {
            float alpha = Mathf.LerpUnclamped(_fadedIn, _fadeOut, _curve.Evaluate(Time.time));
            foreach (Slot slot in _slots)
            {
                slot.Apply(alpha);
            }
        }

        private void OnDisable()
        {
            foreach (Slot slot in _slots)
            {
                slot.Restore();
            }

            _slots.Clear();
        }

        private sealed class Slot
        {
            private readonly Renderer _renderer;
            private readonly int _index;
            private readonly int _colorProperty;
            private readonly Color _color;
            private readonly bool _hasEmission;
            private readonly Color _emission;
            private readonly MaterialPropertyBlock _block = new MaterialPropertyBlock();

            public Slot(Renderer renderer, int index, Material material)
            {
                _renderer = renderer;
                _index = index;
                _colorProperty = MaterialColors.Main(material);
                _color = material.GetColor(_colorProperty);
                _hasEmission = material.HasProperty(MaterialColors.EmissionColor);
                _emission = _hasEmission ? material.GetColor(MaterialColors.EmissionColor) : Color.black;
            }

            public void Apply(float progress)
            {
                if (_renderer == null)
                {
                    return;
                }

                _renderer.GetPropertyBlock(_block, _index);
                _block.SetColor(_colorProperty, _color * progress);
                if (_hasEmission)
                {
                    _block.SetColor(MaterialColors.EmissionColor, _emission * progress);
                }

                _renderer.SetPropertyBlock(_block, _index);
            }

            public void Restore()
            {
                if (_renderer != null)
                {
                    _renderer.SetPropertyBlock(null, _index);
                }
            }
        }
    }
}
