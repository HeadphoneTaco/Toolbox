#nullable enable
using UnityEngine;
using UnityEngine.Serialization;

namespace Toolbox.Core
{
    /// <summary>
    /// Holds a GameObject (and its children) on one frame of an <see cref="AnimationClip"/>, also in the editor.
    /// The sample is applied every <c>LateUpdate</c>, so it overrides an Animator on the same object.
    /// </summary>
    [ExecuteInEditMode]
    public class ForceAnimState : MonoBehaviour
    {
        [FormerlySerializedAs("m_Animation")]
        [SerializeField] private AnimationClip? _animation;

        [FormerlySerializedAs("m_Time")]
        [SerializeField] private float _time;

        private bool CanForceAnim => _animation != null && enabled;

        private void LateUpdate()
        {
            if (!CanForceAnim)
            {
                return;
            }

            // A clip with one key (or none) has length 0; Mod by 0 is NaN, so sample its only frame instead.
            float length = _animation!.length;
            float time = length > 0f ? MathUtils.Mod(_time, length) : 0f;
            _animation.SampleAnimation(gameObject, time);
        }
    }
}
