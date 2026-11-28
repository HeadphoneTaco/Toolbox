#nullable enable
using System;
using System.Threading;
using UnityEngine;
using UnityEngine.Serialization;

namespace Toolbox.Core
{
    /// <summary>
    /// Base for components that set an Animator parameter, optionally after a delay.
    /// A newer call cancels a delayed call that has not fired yet.
    /// </summary>
    public abstract class SetAnimatorBase : MonoBehaviour
    {
        [FormerlySerializedAs("m_Animator")]
        [SerializeField] protected Animator? _animator;

        [FormerlySerializedAs("m_Delay")]
        [SerializeField] private float _delay;

        private CancellationTokenSource? _pending;

        private void Awake()
        {
            _animator = _animator != null ? _animator : GetComponentInChildren<Animator>();
            if (_animator == null)
            {
                Debug.LogWarning("No animator found.", this);
            }
        }

        private void OnDisable()
        {
            CancelPending();
        }

        private void OnDestroy()
        {
            CancelPending();
        }

        /// <summary>Runs <paramref name="action"/> now, or after the delay in scaled seconds when one is set.</summary>
        protected void SetInternal(Action action)
        {
            CancelPending();

            if (_delay > 0f)
            {
                _pending = new CancellationTokenSource();
                _ = RunAfterDelay(action, _pending.Token);
            }
            else
            {
                action();
            }
        }

        /// <summary>The animator to set on, or null (after a warning) when none exists or it was destroyed.</summary>
        protected Animator? GetAnimator()
        {
            if (_animator == null)
            {
                Debug.LogWarning("No animator to set a parameter on.", this);
                return null;
            }

            return _animator;
        }

        private async Awaitable RunAfterDelay(Action action, CancellationToken token)
        {
            try
            {
                await Awaitable.WaitForSecondsAsync(_delay, token);
            }
            catch (OperationCanceledException)
            {
                return;
            }

            action();
        }

        private void CancelPending()
        {
            if (_pending == null)
            {
                return;
            }

            _pending.Cancel();
            _pending.Dispose();
            _pending = null;
        }
    }
}
