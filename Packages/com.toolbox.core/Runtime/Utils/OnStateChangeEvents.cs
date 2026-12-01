#nullable enable
using UnityEngine;
using UnityEngine.Serialization;

namespace Toolbox.Core
{
    /// <summary>
    /// Animator state behaviour that sends a named event to the Animator's object when the state is entered and when it is
    /// left. Derived from CoreUtils OnStateChangeEvents, which sent the exit event on every update instead of on exit.
    /// </summary>
    public class OnStateChangeEvents : StateMachineBehaviour
    {
        [FormerlySerializedAs("m_SendEventOnEnter")]
        [SerializeField] private string? _sendEventOnEnter;

        [FormerlySerializedAs("m_SendEventOnExit")]
        [SerializeField] private string? _sendEventOnExit;

        public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
        {
            if (!_sendEventOnEnter.IsNullOrEmpty())
            {
                animator.SendMessage("SendEvent", _sendEventOnEnter);
            }
        }

        public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
        {
            if (!_sendEventOnExit.IsNullOrEmpty())
            {
                animator.SendMessage("SendEvent", _sendEventOnExit);
            }
        }
    }
}
