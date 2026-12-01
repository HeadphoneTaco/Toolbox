#nullable enable
using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;
using Random = UnityEngine.Random;

namespace Toolbox.Core
{
    /// <summary>
    /// Plays a random clip from a list with random volume and pitch, from a game event, on awake, or by call.
    /// Listens from Awake to OnDestroy, as the original did. Derived from CoreUtils TriggerSound.
    /// </summary>
    public class TriggerSound : MonoBehaviour
    {
        [FormerlySerializedAs("m_SoundName")]
        [SerializeField] private string _soundName = "slap";

        [FormerlySerializedAs("m_OptionalTriggerEvent")]
        [SerializeField, AutoFillAsset(CanBeNull = true)] private GameEvent? _optionalTriggerEvent;

        [FormerlySerializedAs("m_AudioSource")]
        [SerializeField, AutoFillFromChildren] private AudioSource? _audioSource;

        [FormerlySerializedAs("m_MinimumWait")]
        [SerializeField] private float _minimumWait;

        [FormerlySerializedAs("m_AudioClips")]
        [SerializeField, Tooltip("List of audio clips to play.")]
        private AudioClip[] _audioClips = Array.Empty<AudioClip>();

        [FormerlySerializedAs("m_StopOnPlay")]
        [SerializeField, Tooltip("Stops the currently playing clip in the audioSource. Otherwise clips will overlap/mix.")]
        private bool _stopOnPlay;

        [FormerlySerializedAs("m_PlayOnAwake")]
        [SerializeField, Tooltip("Start a wave file playing on awake.")]
        private bool _playOnAwake;

        [FormerlySerializedAs("m_PlayOnAwakeWithDelay")]
        [SerializeField, Tooltip("Start a wave file playing on awake, but after a delay.")]
        private bool _playOnAwakeWithDelay;

        [Header("Random Volume")]
        [FormerlySerializedAs("m_UseRandomVolume")]
        [SerializeField] private bool _useRandomVolume = true;

        [FormerlySerializedAs("m_VolMin")]
        [SerializeField, Tooltip("Minimum volume that will be used when randomly set."), Range(0.0f, 1.0f)]
        private float _volMin = 1.0f;

        [FormerlySerializedAs("m_VolMax")]
        [SerializeField, Tooltip("Maximum volume that will be used when randomly set."), Range(0.0f, 1.0f)]
        private float _volMax = 1.0f;

        [Header("Random Pitch")]
        [FormerlySerializedAs("m_UseRandomPitch")]
        [SerializeField, Tooltip("Use min and max random pitch levels when playing sounds.")]
        private bool _useRandomPitch = true;

        [FormerlySerializedAs("m_PitchMin")]
        [SerializeField, Tooltip("Minimum pitch that will be used when randomly set."), Range(0.01f, 3.0f)]
        private float _pitchMin = 1.0f;

        [FormerlySerializedAs("m_PitchMax")]
        [SerializeField, Tooltip("Maximum pitch that will be used when randomly set."), Range(0.01f, 3.0f)]
        private float _pitchMax = 1.0f;

        [Header("Delay Time")]
        [FormerlySerializedAs("m_DelayOffsetTime")]
        [SerializeField, Tooltip("Time to offset playback of sound")]
        private float _delayOffsetTime;

        private AudioClip? _clip;
        private float _lastSound = float.NegativeInfinity;
        private float _originalVolume = 1f;

        public UnityEvent OnSoundTriggered = new UnityEvent();

        /// <summary>Number of times a sound was actually played (read by tests).</summary>
        internal int PlayCount { get; private set; }

        private void Awake()
        {
            _audioSource = _audioSource != null ? _audioSource : GetComponent<AudioSource>();
            if (_audioSource == null)
            {
                Debug.LogWarning("TriggerSound needs an AudioSource.", this);
                return;
            }

            _originalVolume = _audioSource.volume;
            _clip = _audioSource.clip;

            if (_optionalTriggerEvent != null)
            {
                _optionalTriggerEvent.GenericEvent += PlaySound;
            }

            // With a delay set, play after the delay (whether or not play on awake is also set); otherwise play now.
            if (_playOnAwakeWithDelay)
            {
                PlayWithDelay(_delayOffsetTime);
            }
            else if (_playOnAwake)
            {
                PlaySound();
            }
        }

        private void OnDestroy()
        {
            if (_optionalTriggerEvent != null)
            {
                _optionalTriggerEvent.GenericEvent -= PlaySound;
            }
        }

        public void PlayWithDelay(float delayTime)
        {
            Invoke(nameof(PlaySound), delayTime);
        }

        public void PlaySound()
        {
            PlayInternal();
        }

        /// <summary>Plays when the given name matches this component's sound name (ignoring case).</summary>
        public void PlaySoundType(string soundName)
        {
            if (soundName != null && soundName.Equals(_soundName, StringComparison.OrdinalIgnoreCase))
            {
                PlayInternal();
            }
        }

        private void PlayInternal()
        {
            if (_audioSource == null || !_audioSource.isActiveAndEnabled)
            {
                return;
            }

            if (_minimumWait > 0 && Time.time < _lastSound + _minimumWait)
            {
                return;
            }

            SetAudioSource();
            if (_clip == null)
            {
                Debug.LogWarning("TriggerSound has no clip to play.", this);
                return;
            }

            if (_stopOnPlay)
            {
                _audioSource.Stop();
            }

            _audioSource.PlayOneShot(_clip);
            _lastSound = Time.time;
            PlayCount++;
            OnSoundTriggered.Invoke();
        }

        public void Stop()
        {
            if (_audioSource != null)
            {
                _audioSource.Stop();
            }
        }

        private void SetAudioSource()
        {
            if (_audioSource == null)
            {
                return;
            }

            if (_useRandomVolume)
            {
                _audioSource.volume = _originalVolume * Random.Range(_volMin, _volMax);
            }

            if (_useRandomPitch)
            {
                _audioSource.pitch = Random.Range(_pitchMin, _pitchMax);
            }

            if (_audioClips != null && _audioClips.Length > 0)
            {
                _audioSource.clip = _audioClips[Random.Range(0, _audioClips.Length)];
                _clip = _audioSource.clip;
            }
        }

        private void Reset()
        {
            _audioSource = GetComponentInChildren<AudioSource>();
        }
    }
}
