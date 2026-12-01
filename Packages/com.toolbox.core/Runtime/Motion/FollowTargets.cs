#nullable enable
using System;
using UnityEngine;
using UnityEngine.Serialization;

namespace Toolbox.Core
{
    /// <summary>
    /// Follows the first active transform in a list: moves to it plus an offset and turns to match it, with an optional
    /// "swim" angle the rotation may lag behind by. Derived from CoreUtils FollowTargets; an empty list no longer throws,
    /// and a negative swim angle (which divided by zero when already aligned) counts as zero.
    /// </summary>
    public class FollowTargets : MonoBehaviour
    {
        private enum RotationType
        {
            YOnly,
            Full,
            None
        }

        private enum MoveType
        {
            Full,
            StickToFloor,
            None
        }

        [FormerlySerializedAs("m_RotationType")]
        [SerializeField] private RotationType _rotationType;

        [FormerlySerializedAs("m_MoveType")]
        [SerializeField] private MoveType _moveType;

        [FormerlySerializedAs("m_PositionOffset")]
        [SerializeField] private Vector3 _positionOffset = new Vector3(0f, 0f, 0f);

        [FormerlySerializedAs("m_RotationOffset")]
        [SerializeField] private Vector3 _rotationOffset = Vector3.zero;

        [FormerlySerializedAs("m_RotationSwim")]
        [SerializeField] private float _rotationSwim;

        [FormerlySerializedAs("m_Targets")]
        [SerializeField] private Transform?[]? _targets;

        public Transform? Target { get; private set; }

        private void LateUpdate()
        {
            if (Target == null || !Target.gameObject.activeInHierarchy)
            {
                Target = FirstActiveTarget();
            }

            if (Target == null)
            {
                return;
            }

            UpdateRotation();
            UpdatePosition();
        }

        private Transform? FirstActiveTarget()
        {
            if (_targets == null)
            {
                return null;
            }

            foreach (Transform? t in _targets)
            {
                if (t != null && t.gameObject.activeInHierarchy)
                {
                    return t;
                }
            }

            return null;
        }

        private void UpdatePosition()
        {
            if (_moveType == MoveType.None)
            {
                return;
            }

            Transform t = transform;
            Vector3 offset = Quaternion.AngleAxis(t.rotation.eulerAngles.y, Vector3.up) * _positionOffset;

            switch (_moveType)
            {
                case MoveType.Full:
                    t.position = Target!.position + offset;
                    break;
                case MoveType.StickToFloor:
                    t.position = Target!.position.ZeroY() + offset;
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        private void UpdateRotation()
        {
            if (_rotationType == RotationType.None)
            {
                return;
            }

            Transform t = transform;
            Quaternion targetRotation = GetTargetRotation();
            float angle = Quaternion.Angle(t.rotation, targetRotation);
            float swim = Mathf.Max(0, _rotationSwim);

            if (angle <= swim)
            {
                return;
            }

            float progress = (angle - swim) / angle;
            t.rotation = Quaternion.Lerp(t.rotation, targetRotation, progress);
        }

        private Quaternion GetTargetRotation()
        {
            Vector3 targetAngles = Target!.rotation.eulerAngles;

            switch (_rotationType)
            {
                case RotationType.YOnly:
                    return Quaternion.Euler(new Vector3(_rotationOffset.x, _rotationOffset.y + targetAngles.y, _rotationOffset.z));
                case RotationType.Full:
                    return Quaternion.Euler(new Vector3(_rotationOffset.x + targetAngles.x, _rotationOffset.y + targetAngles.y, _rotationOffset.z + targetAngles.z));
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
    }
}
