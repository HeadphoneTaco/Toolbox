#nullable enable
using UnityEngine;
using UnityEngine.Serialization;

namespace Toolbox.Core
{
    /// <summary>
    /// Gives the target renderers the source renderer's material, tinted by the source colour with its alpha scaled by a fade.
    /// Derived from CoreUtils ColorOffset. CoreUtils read <c>source.material</c> and wrote <c>target.material</c>; since it also
    /// reassigned the shared material every frame, that cloned a material for each target on every frame, without end. The
    /// source colour is now read from the shared material and the tint is applied through a property block: nothing is cloned
    /// and no material asset is edited.
    /// </summary>
    public class ColorOffset : MonoBehaviour
    {
        [FormerlySerializedAs("m_Source")]
        [SerializeField] private Renderer? _source;

        [FormerlySerializedAs("m_ColorFade")]
        [SerializeField, Range(0, 1)] private float _colorFade = 0.5f;

        [FormerlySerializedAs("m_Targets")]
        [SerializeField] private Renderer?[]? _targets;

        private MaterialPropertyBlock? _block;

        private void Reset()
        {
            _targets = GetComponentsInChildren<Renderer>();
        }

        private void LateUpdate()
        {
            if (_source == null || _source.sharedMaterial == null || _targets == null || _targets.Length == 0)
            {
                return;
            }

            Material shared = _source.sharedMaterial;
            int property = MaterialColors.Main(shared);
            Color c = shared.GetColor(property);
            Color tint = new Color(c.r, c.g, c.b, c.a * _colorFade);

            foreach (Renderer? target in _targets)
            {
                if (target == null)
                {
                    continue;
                }

                if (target.sharedMaterial != shared)
                {
                    target.sharedMaterial = shared;
                }

                _block ??= new MaterialPropertyBlock();
                target.GetPropertyBlock(_block);
                _block.SetColor(property, tint);
                target.SetPropertyBlock(_block);
            }
        }

        private void OnDisable()
        {
            if (_targets == null)
            {
                return;
            }

            foreach (Renderer? target in _targets)
            {
                if (target != null)
                {
                    target.SetPropertyBlock(null);
                }
            }
        }
    }
}
