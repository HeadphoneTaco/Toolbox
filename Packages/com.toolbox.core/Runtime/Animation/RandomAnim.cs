#nullable enable
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;
using UnityEngine.Serialization;

namespace Toolbox.Core
{
    /// <summary>Plays one randomly chosen clip on an Animator, through a PlayableGraph, each time it is enabled.</summary>
    public class RandomAnim : MonoBehaviour
    {
        [FormerlySerializedAs("m_Animator")]
        [SerializeField] private Animator? _animator;

        [FormerlySerializedAs("m_Animations")]
        [SerializeField] private AnimationClip[]? _animations;

        private PlayableGraph _graph;

        /// <summary>True while a graph is alive and playing a clip.</summary>
        internal bool IsPlaying => _graph.IsValid() && _graph.IsPlaying();

        /// <summary>The clip chosen on the last enable, or null.</summary>
        internal AnimationClip? CurrentClip { get; private set; }

        private void OnEnable()
        {
            CurrentClip = null;
            if (_animator == null)
            {
                Debug.LogWarning("RandomAnim has no Animator assigned.", this);
                return;
            }

            AnimationClip? clip = _animations?.GetRandomItem();
            if (clip == null)
            {
                Debug.LogWarning("RandomAnim has no animation clips to play.", this);
                return;
            }

            Play(clip);
        }

        private void OnDisable()
        {
            CurrentClip = null;
            if (_graph.IsValid())
            {
                _graph.Destroy();
            }
        }

        private void Play(AnimationClip animClip)
        {
            CurrentClip = animClip;
            _graph = PlayableGraph.Create(name + " Character Anims");
            _graph.SetTimeUpdateMode(DirectorUpdateMode.GameTime);

            // Create the starting animation clip.
            AnimationClipPlayable animPlayable = AnimationClipPlayable.Create(_graph, animClip);

            // Create the transition mixer for changing animations over time.
            AnimationMixerPlayable transitionMixer = AnimationMixerPlayable.Create(_graph, 2);

            // Connect the base clip to the transition mixer.
            _graph.Connect(animPlayable, 0, transitionMixer, 1);

            transitionMixer.SetInputWeight(0, 0);
            transitionMixer.SetInputWeight(1, 1);

            // Create the layer output to handle 'heels'/'barefoot' options.
            AnimationPlayableOutput playableOutput = AnimationPlayableOutput.Create(_graph, "LayerMixer", _animator);
            AnimationLayerMixerPlayable layerMixer = AnimationLayerMixerPlayable.Create(_graph, 2);

            // Set the 'heels' layer to additive.
            layerMixer.SetLayerAdditive(1, true);
            playableOutput.SetSourcePlayable(layerMixer);

            layerMixer.ConnectInput(0, transitionMixer, 0, 1);

            _graph.Play();
        }
    }
}
