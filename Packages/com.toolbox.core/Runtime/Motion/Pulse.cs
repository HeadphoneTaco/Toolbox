#nullable enable
using System;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace Toolbox.Core
{
    /// <summary>
    /// Pulses the alpha of this object's UI graphics (and its children's) along a looping curve. Derived from CoreUtils Pulse;
    /// graphics destroyed while the pulse runs are skipped instead of throwing when it is disabled.
    /// </summary>
    [RequireComponent(typeof(Graphic))]
    public class Pulse : MonoBehaviour
    {
        [FormerlySerializedAs("m_Curve")]
        [SerializeField] private AnimationCurve _curve = AnimationCurve.EaseInOut(0, 1, 1, 0);

        [FormerlySerializedAs("m_FadedIn")]
        [SerializeField] private float _fadedIn = 1f;

        [FormerlySerializedAs("m_FadeOut")]
        [SerializeField] private float _fadeOut;

        private Graphic[] _graphics = Array.Empty<Graphic>();

        private void OnEnable()
        {
            _graphics = GetComponentsInChildren<Graphic>();
            if (_curve.postWrapMode != WrapMode.Loop && _curve.postWrapMode != WrapMode.PingPong)
            {
                _curve.postWrapMode = WrapMode.PingPong;
            }
        }

        private void OnDisable()
        {
            SetAlpha(_fadedIn);
        }

        private void Update()
        {
            SetAlpha(Mathf.LerpUnclamped(_fadedIn, _fadeOut, _curve.Evaluate(Time.time)));
        }

        private void SetAlpha(float alpha)
        {
            foreach (Graphic graphic in _graphics)
            {
                if (graphic != null)
                {
                    Color c = graphic.color;
                    graphic.color = new Color(c.r, c.g, c.b, alpha);
                }
            }
        }
    }
}
