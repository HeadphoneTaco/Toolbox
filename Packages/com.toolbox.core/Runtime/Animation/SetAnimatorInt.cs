#nullable enable
using UnityEngine;
using UnityEngine.Serialization;

namespace Toolbox.Core
{
    /// <summary>Sets one named integer parameter on an Animator, for UnityEvent hooks.</summary>
    public class SetAnimatorInt : SetAnimatorBase
    {
        [FormerlySerializedAs("m_ParameterName")]
        [SerializeField] private string _parameterName = string.Empty;

        public void SetTo(int value)
        {
            SetInternal(() => GetAnimator()?.SetInteger(_parameterName, value));
        }
    }
}
