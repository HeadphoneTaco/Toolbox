#nullable enable
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace Toolbox.Core
{
    /// <summary>
    /// While enabled, slows game time to a pause speed. With several active, the most recently enabled wins;
    /// when none are left Time.timeScale returns to 1.
    /// </summary>
    public class PauseOnEnable : MonoBehaviour
    {
        private static readonly List<PauseOnEnable> _activePauses = new List<PauseOnEnable>();

        [SerializeField, FormerlySerializedAs("m_PauseSpeed")] private float _pauseSpeed = 0.0001f;

        /// <summary>Time scale applied while this is the newest active pause.</summary>
        public float PauseSpeed
        {
            get => _pauseSpeed;
            set => _pauseSpeed = value;
        }

        private void OnEnable()
        {
            if (!_activePauses.Contains(this))
            {
                _activePauses.Add(this);
                UpdatePause();
            }
            else
            {
                Debug.LogError("PauseOnEnable tried to add a pause that already exists.", this);
            }
        }

        private void OnDisable()
        {
            if (_activePauses.Remove(this))
            {
                UpdatePause();
            }
            else
            {
                Debug.LogError("PauseOnEnable tried to remove a pause that didn't exist.", this);
            }
        }

        private static void UpdatePause()
        {
            _activePauses.RemoveAll(p => !p);
            PauseOnEnable? last = _activePauses.Count > 0 ? _activePauses[_activePauses.Count - 1] : null;
            Time.timeScale = last ? last!._pauseSpeed : 1;
        }
    }
}
