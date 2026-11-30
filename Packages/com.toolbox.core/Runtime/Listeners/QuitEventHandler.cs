#nullable enable
using System;
using UnityEngine;
using UnityEngine.Serialization;

namespace Toolbox.Core
{
    /// <summary>Quits (leaves Play mode in the editor) when a game event is raised. Derived from CoreUtils QuitEventHandler.</summary>
    public class QuitEventHandler : MonoBehaviour
    {
        [FormerlySerializedAs("m_QuitEvent")]
        [SerializeField] private BaseGameEvent? _quitEvent;

        /// <summary>What happens on quit. A seam so tests can observe it without ending the test run.</summary>
        internal static Action QuitAction = UnityUtils.Quit;

        private void OnEnable()
        {
            if (_quitEvent == null)
            {
                Debug.LogWarning("QuitEventHandler has no quit event assigned.", this);
                return;
            }

            _quitEvent.GenericEvent += OnQuit;
        }

        private void OnDisable()
        {
            if (_quitEvent != null)
            {
                _quitEvent.GenericEvent -= OnQuit;
            }
        }

        private void OnQuit()
        {
            QuitAction();
        }
    }
}
