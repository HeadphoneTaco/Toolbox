#nullable enable
using System;
using UnityEngine;
using UnityEngine.Serialization;

namespace Toolbox.Core
{
    /// <summary>Sets an Animator parameter whenever a game event is raised. Derived from CoreUtils OnGameEventSetAnimator.</summary>
    public class OnGameEventSetAnimator : MonoBehaviour
    {
        public enum ParamType
        {
            Bool,
            Int,
            Float,
            Trigger
        }

        [FormerlySerializedAs("m_GameEvent")]
        [SerializeField] private BaseGameEvent? _gameEvent;

        [FormerlySerializedAs("m_Animator")]
        [SerializeField] private Animator? _animator;

        [FormerlySerializedAs("m_Type")]
        [SerializeField] private ParamType _type;

        [FormerlySerializedAs("m_ParameterName")]
        [SerializeField] private string _parameterName = "";

        [FormerlySerializedAs("m_BoolValue")]
        [SerializeField] private bool _boolValue;

        [FormerlySerializedAs("m_IntValue")]
        [SerializeField] private int _intValue;

        [FormerlySerializedAs("m_FloatValue")]
        [SerializeField] private float _floatValue;

        public ParamType Type => _type;

        private void Awake()
        {
            _animator = _animator != null ? _animator : GetComponentInChildren<Animator>();
            if (_animator == null)
            {
                Debug.LogWarning("No animator found.", this);
            }

            if (_gameEvent != null)
            {
                _gameEvent.GenericEvent += OnEvent;
            }
            else
            {
                Debug.LogWarning("GameEvent not set.", this);
            }
        }

        private void OnDestroy()
        {
            if (_gameEvent != null)
            {
                _gameEvent.GenericEvent -= OnEvent;
            }
        }

        private void OnEvent()
        {
            if (_animator == null)
            {
                Debug.LogWarning("No animator to set a parameter on.", this);
                return;
            }

            switch (_type)
            {
                case ParamType.Bool:
                    _animator.SetBool(_parameterName, _boolValue);
                    break;
                case ParamType.Int:
                    _animator.SetInteger(_parameterName, _intValue);
                    break;
                case ParamType.Float:
                    _animator.SetFloat(_parameterName, _floatValue);
                    break;
                case ParamType.Trigger:
                    _animator.SetTrigger(_parameterName);
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
    }
}
