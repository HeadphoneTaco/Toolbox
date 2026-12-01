#nullable enable
using UnityEngine;
using UnityEngine.Serialization;

namespace Toolbox.Core
{
    /// <summary>
    /// Moves this object up and down along its local up axis by a curve of time. Derived from CoreUtils Bounce;
    /// a missing curve (a component added from code never gets Reset) now falls back to the default instead of throwing every frame.
    /// </summary>
    public class Bounce : MonoBehaviour
    {
        [FormerlySerializedAs("m_Height")]
        [SerializeField] private float _height = 0.25f;

        [FormerlySerializedAs("m_Animation")]
        [SerializeField] private AnimationCurve? _animation;

        private Vector3 _startPosition;

        private static AnimationCurve DefaultCurve()
        {
            AnimationCurve curve = AnimationCurve.EaseInOut(0, 0, 1, 1);
            curve.postWrapMode = WrapMode.PingPong;
            return curve;
        }

        private void Reset()
        {
            _animation = DefaultCurve();
        }

        private void Start()
        {
            _startPosition = transform.localPosition;
            if (_animation == null || _animation.length == 0)
            {
                _animation = DefaultCurve();
            }
        }

        private void LateUpdate()
        {
            transform.localPosition = _startPosition + _animation!.Evaluate(Time.time) * _height * Vector3.up;
        }
    }
}
