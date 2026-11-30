#nullable enable
using UnityEngine;
using UnityEngine.Serialization;

namespace Toolbox.Core
{
    /// <summary>
    /// Shows this object on one game event and hides it on another. Listens from Awake to OnDestroy, because a hidden
    /// object must still hear the show event. Derived from CoreUtils OnGameEventSetActive.
    /// </summary>
    public class OnGameEventSetActive : MonoBehaviour
    {
        [FormerlySerializedAs("m_ShowCommand")]
        [SerializeField] private BaseGameEvent? _showCommand;

        [FormerlySerializedAs("m_HideCommand")]
        [SerializeField] private BaseGameEvent? _hideCommand;

        private void Awake()
        {
            if (_showCommand != null)
            {
                _showCommand.GenericEvent += OnShow;
            }
            else
            {
                Debug.LogWarning("Show event not set.", this);
            }

            if (_hideCommand != null)
            {
                _hideCommand.GenericEvent += OnHide;
            }
            else
            {
                Debug.LogWarning("Hide event not set.", this);
            }
        }

        private void OnDestroy()
        {
            if (_showCommand != null)
            {
                _showCommand.GenericEvent -= OnShow;
            }

            if (_hideCommand != null)
            {
                _hideCommand.GenericEvent -= OnHide;
            }
        }

        private void OnShow()
        {
            gameObject.SetActive(true);
        }

        private void OnHide()
        {
            gameObject.SetActive(false);
        }
    }
}
