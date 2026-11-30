#nullable enable
using System;
using System.Text;
using System.Threading;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;
using UnityEngine.UI;
using Random = UnityEngine.Random;

namespace Toolbox.Core
{
    /// <summary>
    /// Fades a legacy Text in letter by letter, with optional typing sounds. Derived from CoreUtils TextFade;
    /// the Delay system and coroutine are replaced by an awaited fade that stops when the object is disabled or destroyed.
    /// Pressing a mouse button, touching the screen or using a pen skips to the full text (the old "tap" button).
    /// </summary>
    [RequireComponent(typeof(Text))]
    public class TextFade : MonoBehaviour
    {
        // Each character is wrapped as "<color=#RRGGBBAA>c</color>"; the alpha digits sit at offset 14 of its 26 characters.
        private const int CharacterMarkupLength = 26;
        private const int AlphaOffset = 14;
        private const float StartDelaySeconds = 0.2f;

        private static readonly char[] s_NibbleToHex = { '0', '1', '2', '3', '4', '5', '6', '7', '8', '9', 'A', 'B', 'C', 'D', 'E', 'F' };

        [FormerlySerializedAs("m_FadeDuration")]
        [Tooltip("Number of seconds each character should take to fade up"), SerializeField]
        private float _fadeDuration = 2f;

        [FormerlySerializedAs("m_TravelSpeed")]
        [Tooltip("Speed the reveal travels along the text, in characters per second"), SerializeField]
        private float _travelSpeed = 8f;

        [FormerlySerializedAs("m_Type")]
        [SerializeField] private AudioClip? _type;

        [FormerlySerializedAs("m_Ding")]
        [SerializeField] private AudioClip? _ding;

        [FormerlySerializedAs("m_MinTypeSoundDelay")]
        [SerializeField] private float _minTypeSoundDelay = 0.05f;

        [FormerlySerializedAs("m_MaxTypeSoundDelay")]
        [SerializeField] private float _maxTypeSoundDelay = 0.1f;

        [FormerlySerializedAs("m_MinPitch")]
        [SerializeField] private float _minPitch = 1f;

        [FormerlySerializedAs("m_MaxPitch")]
        [SerializeField] private float _maxPitch = 1f;

        public UnityEvent OnComplete = new UnityEvent();

        private AudioSource? _audioSource;
        private Text? _text;
        private CancellationTokenSource? _fade;
        private float _lastTypeSound;
        private float _nextTypeDelay;

        /// <summary>Overrides the skip input (used by tests); null uses any pointer press.</summary>
        internal Func<bool>? SkipRequested { get; set; }

        /// <summary>True while a fade is running.</summary>
        public bool IsFading => _fade != null;

        private AudioSource AudioSource => UnityUtils.GetOrSet(ref _audioSource, this.GetOrAddComponent<AudioSource>)!;

        private Text Text => UnityUtils.GetOrSet(ref _text, GetComponent<Text>)!;

        private async void Start()
        {
            string text = Text.text;
            Text.text = "";
            try
            {
                // If you don't want the text to fade right away, skip this wait.
                await Awaitable.WaitForSecondsAsync(StartDelaySeconds, destroyCancellationToken);
                if (isActiveAndEnabled)
                {
                    await FadeTo(text);
                }
                else
                {
                    Text.text = text;
                }
            }
            catch (OperationCanceledException)
            {
                // Destroyed while waiting: nothing to show.
            }
        }

        private void OnDisable()
        {
            Cancel();
        }

        /// <summary>Stops a running fade where it is, leaving the text as it is; its awaiter gets false.</summary>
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

        /// <summary>
        /// Fades <paramref name="text"/> in, replacing a fade in progress. Plain text only: rich text tags are not handled.
        /// </summary>
        /// <returns>True when the whole text was shown (or skipped to); false when stopped early.</returns>
        public async Awaitable<bool> FadeTo(string text)
        {
            Cancel();
            CancellationTokenSource source = CancellationTokenSource.CreateLinkedTokenSource(destroyCancellationToken);
            _fade = source;
            try
            {
                await FadeTextByLetter(text, source.Token);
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

            if (_ding != null)
            {
                AudioSource.PlayOneShot(_ding);
            }

            OnComplete.Invoke();
            return true;
        }

        private async Awaitable FadeTextByLetter(string text, CancellationToken token)
        {
            int length = text.Length;
            StringBuilder builder = new StringBuilder(length * CharacterMarkupLength);
            Color32 color = Text.color;
            for (int i = 0; i < length; i++)
            {
                builder.Append("<color=#");
                builder.Append(s_NibbleToHex[color.r >> 4]);
                builder.Append(s_NibbleToHex[color.r & 0xF]);
                builder.Append(s_NibbleToHex[color.g >> 4]);
                builder.Append(s_NibbleToHex[color.g & 0xF]);
                builder.Append(s_NibbleToHex[color.b >> 4]);
                builder.Append(s_NibbleToHex[color.b & 0xF]);
                builder.Append("00>");
                builder.Append(text[i]);
                builder.Append("</color>");
            }

            // Each frame, update the alpha values along the fading frontier.
            float fadingProgress = 0f;
            int opaqueChars = -1;
            while (opaqueChars < length - 1)
            {
                if (IsSkipPressed())
                {
                    break;
                }

                await Awaitable.NextFrameAsync(token);
                fadingProgress += Time.deltaTime;
                float leadingEdge = fadingProgress * _travelSpeed;
                int lastChar = Mathf.Min(length - 1, Mathf.FloorToInt(leadingEdge));
                int newOpaque = opaqueChars;
                for (int i = lastChar; i > opaqueChars; i--)
                {
                    byte fade = (byte)(255f * Mathf.Clamp01((leadingEdge - i) / (_travelSpeed * _fadeDuration)));
                    builder[i * CharacterMarkupLength + AlphaOffset] = s_NibbleToHex[fade >> 4];
                    builder[i * CharacterMarkupLength + AlphaOffset + 1] = s_NibbleToHex[fade & 0xF];
                    if (fade == 255)
                    {
                        newOpaque = Mathf.Max(newOpaque, i);
                        Type();
                    }
                }

                opaqueChars = newOpaque;
                // This allocates a new string.
                Text.text = builder.ToString();
            }

            // Once all the characters are opaque, ditch the unnecessary markup.
            Text.text = text;
        }

        private bool IsSkipPressed()
        {
            if (SkipRequested != null)
            {
                return SkipRequested();
            }

            Pointer? pointer = Pointer.current;
            return pointer != null && pointer.press.isPressed;
        }

        private void Type()
        {
            if (_type != null && Time.time > _lastTypeSound + _nextTypeDelay)
            {
                _lastTypeSound = Time.time;
                _nextTypeDelay = Random.Range(_minTypeSoundDelay, _maxTypeSoundDelay);
                AudioSource.pitch = Random.Range(_minPitch, _maxPitch);
                AudioSource.PlayOneShot(_type);
            }
        }
    }
}
