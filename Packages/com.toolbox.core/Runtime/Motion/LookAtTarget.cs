#nullable enable
using UnityEngine;
using UnityEngine.Serialization;

namespace Toolbox.Core
{
    /// <summary>
    /// Turns this object to face a target every frame. Derived from CoreUtils LookAtTarget. With no target it does nothing,
    /// as in CoreUtils (owner's decision, 2026-12-01). One fix: "Flip" turned the object half a revolution around its
    /// world-space up vector applied as a local axis, which was only right for an unrotated object; it now turns around the
    /// object's own up axis.
    /// </summary>
    public class LookAtTarget : MonoBehaviour
    {
        [FormerlySerializedAs("m_Target")]
        [SerializeField] private Transform? _target;

        [FormerlySerializedAs("m_Flip")]
        [SerializeField] private bool _flip;

        [FormerlySerializedAs("m_Up")]
        [SerializeField] private Vector3 _up = Vector3.up;

        [FormerlySerializedAs("m_RotationOffset")]
        [SerializeField] private Vector3 _rotationOffset;

        private void LateUpdate()
        {
            UpdateLook();
        }

        /// <summary>Turns to face the target once, now. Does nothing when no target is set.</summary>
        public void UpdateLook()
        {
            Transform? target = _target;
            if (target == null)
            {
                return;
            }

            if (_up.magnitude > 0)
            {
                transform.LookAt(target, _up);
            }
            else
            {
                transform.LookAt(target);
            }

            transform.rotation *= Quaternion.Euler(_rotationOffset);

            if (_flip)
            {
                transform.rotation *= Quaternion.AngleAxis(180, Vector3.up);
            }
        }
    }
}
