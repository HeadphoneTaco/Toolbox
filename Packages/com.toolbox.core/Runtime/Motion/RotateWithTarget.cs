#nullable enable
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Serialization;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Toolbox.Core
{
    /// <summary>
    /// Turns this object around one axis by as much as a target turns around its own axis (times a scale), like a gear.
    /// Derived from CoreUtils RotateWithTarget, with three fixes: CoreUtils imported UnityEditor outside an editor guard, which
    /// breaks player builds; a missing target or a combined or empty axis threw every physics step; and the accumulated turn
    /// was kept across disable and enable while the rotation was reset, so the object jumped when re-enabled.
    /// </summary>
    public class RotateWithTarget : MonoBehaviour
    {
        [FormerlySerializedAs("m_Target")]
        [SerializeField] private Transform? _target;

        [FormerlySerializedAs("m_TargetAxis")]
        [SerializeField] private Axis _targetAxis = Axis.Y;

        [FormerlySerializedAs("m_Axis")]
        [SerializeField] private Axis _axis = Axis.Y;

        [FormerlySerializedAs("m_Scaler")]
        [SerializeField] private float _scaler = 1;

        private float _rotationOffset;
        private Quaternion _startRotation;
        private Vector3 _lastTangent;
        private float _delta;
        private Vector3 _myAxis;

        private bool IsValid => _target != null && TryGetTangentAxis(_targetAxis, _target, out _) && TryGetVectorAxis(_axis, out _);

        private void OnEnable()
        {
            _rotationOffset = 0;
            _delta = 0;
            _startRotation = transform.localRotation;
            if (IsValid)
            {
                TryGetVectorAxis(_axis, out _myAxis);
                TryGetTangentAxis(_targetAxis, _target!, out _lastTangent);
            }
        }

        private void OnDisable()
        {
            transform.localRotation = _startRotation;
        }

        private void FixedUpdate()
        {
            if (!IsValid)
            {
                return;
            }

            TryGetVectorAxis(_axis, out _myAxis);
            TryGetTangentAxis(_targetAxis, _target!, out Vector3 newTangent);
            _delta = Vector3.SignedAngle(_lastTangent, newTangent, _myAxis);
            _lastTangent = newTangent;
            _rotationOffset += _delta;
            transform.localRotation = _startRotation * Quaternion.AngleAxis(_rotationOffset * _scaler, _myAxis);
        }

#if UNITY_EDITOR
        private void OnDrawGizmosSelected()
        {
            Handles.Label(transform.position, $"Rotation: {_rotationOffset} / Delta: {_delta}");
        }
#endif

        private static bool TryGetTangentAxis(Axis axis, Transform t, out Vector3 tangent)
        {
            switch (axis)
            {
                case Axis.X:
                    tangent = t.up;
                    return true;
                case Axis.Y:
                    tangent = t.forward;
                    return true;
                case Axis.Z:
                    tangent = t.right;
                    return true;
                default:
                    tangent = Vector3.zero;
                    return false;
            }
        }

        private static bool TryGetVectorAxis(Axis axis, out Vector3 vector)
        {
            switch (axis)
            {
                case Axis.X:
                    vector = Vector3.right;
                    return true;
                case Axis.Y:
                    vector = Vector3.up;
                    return true;
                case Axis.Z:
                    vector = Vector3.forward;
                    return true;
                default:
                    vector = Vector3.zero;
                    return false;
            }
        }
    }
}
