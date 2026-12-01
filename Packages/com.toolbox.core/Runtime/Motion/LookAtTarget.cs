#nullable enable
using UnityEngine;
using UnityEngine.Serialization;

namespace Toolbox.Core
{
    /// <summary>
    /// Turns this object to face a target every frame. Derived from CoreUtils LookAtTarget, with two fixes. CoreUtils declared
    /// a fallback to the camera but never used it, so an empty target did nothing; it now faces the util camera. And "Flip"
    /// turned the object half a revolution around its world-space up vector applied as a local axis, which was only right
    /// for an unrotated object; it now turns around the object's own up axis.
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

        private Transform? Target => _target != null ? _target : UnityUtils.CameraTransform;

        private void LateUpdate()
        {
            UpdateLook();
        }

        /// <summary>Turns to face the target (or the camera when there is none) once, now.</summary>
        public void UpdateLook()
        {
            Transform? target = Target;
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
