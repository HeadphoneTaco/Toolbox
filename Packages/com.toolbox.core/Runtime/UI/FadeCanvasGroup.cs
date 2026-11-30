#nullable enable
using System;
using System.Threading;
using UnityEngine;
using UnityEngine.Serialization;

namespace Toolbox.Core
{
    /// <summary>
    /// Fades a canvas group in or out over time. Derived from CoreUtils FadeCanvasGroup; the Delay system is
    /// replaced by awaiting the returned <see cref="Awaitable{T}"/>, which gives true when the fade finished and
    /// false when it was replaced by a newer fade, cancelled, or the object was disabled or destroyed.
    /// </summary>
    public class FadeCanvasGroup : MonoBehaviour
    {
        private enum FadeDirection
        {
            In,
            Out
        }

        [FormerlySerializedAs("m_CanvasGroup")]
        [SerializeField] private CanvasGroup? _canvasGroup;

        [FormerlySerializedAs("m_FadeOnEnable")]
        [SerializeField] private bool _fadeOnEnable;

        [FormerlySerializedAs("m_FadeDuration")]
        [SerializeField] private float _fadeDuration = 1;

        [FormerlySerializedAs("m_FadeCurve")]
        [SerializeField] private AnimationCurve _fadeCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

        [FormerlySerializedAs("m_Direction")]
        [SerializeField] private FadeDirection _direction;

        private CancellationTokenSource? _fade;

        /// <summary>True while a fade is running.</summary>
        public bool IsFading => _fade != null;

        private CanvasGroup CanvasGroup => UnityUtils.GetOrSet(ref _canvasGroup, GetComponentInChildren<CanvasGroup>)!;

        private float Alpha
        {
            get => CanvasGroup.alpha;
            set => CanvasGroup.alpha = value;
        }

        private void Awake()
        {
            Alpha = 0;
        }

        private void OnEnable()
        {
            if (!_fadeOnEnable)
            {
                return;
            }

            switch (_direction)
            {
                case FadeDirection.In:
                    Alpha = 0;
                    _ = In(_fadeDuration, _fadeCurve);
                    break;
                case FadeDirection.Out:
                    Alpha = 1;
                    _ = Out(_fadeDuration, _fadeCurve);
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        private void OnDisable()
        {
            Cancel();
        }

        private void Reset()
        {
            _canvasGroup = GetComponent<CanvasGroup>();
        }

        /// <summary>Stops a running fade where it is; its awaiter gets false.</summary>
        public void Cancel()
        {
            if (_fade == null)
            {
                return;
            }

            CancellationTokenSource running = _fade;
            _fade = null;
            running.Cancel();
        }

        public Awaitable<bool> In(float duration, AnimationCurve curve)
        {
            return To(1, duration, curve);
        }

        public Awaitable<bool> Out(float duration, AnimationCurve curve)
        {
            return duration.Approximately(0) ? Hide() : To(0, duration, curve);
        }

        /// <summary>Cancels any fade and sets the alpha to 0 at once.</summary>
        public Awaitable<bool> Hide()
        {
            Cancel();
            Alpha = 0;
            AwaitableCompletionSource<bool> done = new AwaitableCompletionSource<bool>();
            done.SetResult(true);
            return done.Awaitable;
        }

        private async Awaitable<bool> To(float target, float duration, AnimationCurve curve)
        {
            Cancel();
            CancellationTokenSource source = CancellationTokenSource.CreateLinkedTokenSource(destroyCancellationToken);
            _fade = source;
            try
            {
                float start = Alpha;
                float startTime = Time.time;
                while (true)
                {
                    float progress = duration > 0 ? (Time.time - startTime) / duration : 1;
                    if (progress >= 1)
                    {
                        break;
                    }

                    Alpha = Mathf.Lerp(start, target, curve.Evaluate(target.Approximately(0) ? 1 - progress : progress));
                    await Awaitable.NextFrameAsync(source.Token);
                }

                Alpha = target;
                return true;
            }
            catch (OperationCanceledException)
            {
                return false;
            }
            finally
            {
                if (_fade == source)
                {
                    _fade = null;
                }

                source.Dispose();
            }
        }
    }
}
