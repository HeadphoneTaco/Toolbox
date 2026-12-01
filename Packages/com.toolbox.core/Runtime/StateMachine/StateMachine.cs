#nullable enable
using System;
using System.Linq;
using UnityEngine;
using UnityEngine.Serialization;

namespace Toolbox.Core
{
    /// <summary>
    /// Treats its child objects as states, one active at a time. Outside Play mode the current state is whichever child
    /// is active; in Play mode it is tracked and the state events fire. Derived from CoreUtils StateMachine.
    /// </summary>
    public class StateMachine : MonoBehaviour
    {
        [FormerlySerializedAs("m_DefaultState")]
        [SerializeField] private GameObject? _defaultState;

        [FormerlySerializedAs("m_Verbose")]
        [Tooltip("Should log messages be thrown during usage?")]
        [SerializeField] private bool _verbose;

        [FormerlySerializedAs("m_AllowReentry")]
        [Tooltip("Can States within this StateMachine be reentered?")]
        [SerializeField] private bool _allowReentry;

        private GameObject? _currentState;
        private bool _init;

        public GameObject? CurrentState
        {
            get
            {
                if (Application.isPlaying)
                {
                    return _currentState;
                }

                for (int i = 0; i < transform.childCount; i++)
                {
                    GameObject child = transform.GetChild(i).gameObject;
                    if (child.activeSelf)
                    {
                        return child;
                    }
                }

                return null;
            }
        }

        public GameObject? DefaultState => _defaultState;

        public GameObject? FirstState => transform.childCount > 0 ? transform.GetChild(0).gameObject : null;

        public GameObject? LastState => transform.childCount > 0 ? transform.GetChild(transform.childCount - 1).gameObject : null;

        public event Action<GameObject>? OnStateEntered;
        public event Action<GameObject>? OnStateExited;
        public event Action? OnFirstStateEntered;
        public event Action? OnFirstStateExited;
        public event Action? OnLastStateEntered;
        public event Action? OnLastStateExited;

        private void Awake()
        {
            CheckInit();
        }

        private void CheckInit()
        {
            // Initialising switches states on and off, so it only happens in Play mode. Outside it, an inspector button
            // would otherwise reset the states to the default before doing what it was asked.
            if (_init || !Application.isPlaying)
            {
                return;
            }

            _init = true;

            // Initialize state visibility.
            foreach (Transform item in transform)
            {
                item.gameObject.SetActive(_defaultState == item.gameObject);
                State? state = item.GetComponent<State>();

                if (state != null)
                {
                    state.Init();
                }
            }

            // Set first state explicitly.
            ChangeState(_defaultState);
        }

        public void Next()
        {
            CheckInit();

            GameObject? current = CurrentState;
            if (current == null)
            {
                ChangeState(0);
                return;
            }

            int currentIndex = current.transform.GetSiblingIndex();
            if (currentIndex != transform.childCount - 1)
            {
                ChangeState(currentIndex + 1);
            }
        }

        public void Previous()
        {
            CheckInit();

            GameObject? current = CurrentState;
            if (current == null)
            {
                ChangeState(0);
                return;
            }

            int currentIndex = current.transform.GetSiblingIndex();
            if (currentIndex == 0)
            {
                return;
            }

            ChangeState(currentIndex - 1);
        }

        public void Exit()
        {
            CheckInit();

            GameObject? current = CurrentState;
            if (current == null)
            {
                return;
            }

            if (!Application.isPlaying)
            {
                foreach (Transform item in transform)
                {
                    item.gameObject.SetActive(false);
                }

                return;
            }

            Log($"(-) {name} EXITED state: {current.name}");
            int currentIndex = current.transform.GetSiblingIndex();

            // No longer at first.
            if (currentIndex == 0)
            {
                OnFirstStateExited?.Invoke();
            }

            // No longer at last.
            if (currentIndex == transform.childCount - 1)
            {
                OnLastStateExited?.Invoke();
            }

            current.SetActive(false);
            OnStateExited?.Invoke(current);
            _currentState = null;
        }

        public void SetDefaultState(string stateName)
        {
            Transform? found = FindTransform(stateName);
            if (found == null)
            {
                LogWarning($"\"{name}\" does not contain a state by the name of \"{stateName}\"; the default state was not changed.");
                return;
            }

            _defaultState = found.gameObject;
        }

        public void ChangeState(int childIndex)
        {
            CheckInit();

            if (childIndex > transform.childCount - 1)
            {
                LogWarning($"Index is greater than the amount of states in the StateMachine \"{gameObject.name}\" please verify the index you are trying to change to.");
                return;
            }

            if (childIndex < 0)
            {
                Exit();
            }
            else
            {
                ChangeState(transform.GetChild(childIndex).gameObject);
            }
        }

        public void ChangeState(GameObject? state)
        {
            CheckInit();

            if (state == null)
            {
                Exit();
                return;
            }

            // Checked before the Play mode branch so outside Play mode a non-child is refused too.
            if (state.transform.parent != transform)
            {
                LogWarning($"State \"{state.name}\" is not a child of \"{name}\" StateMachine state change canceled.");
                return;
            }

            if (!Application.isPlaying)
            {
                foreach (Transform item in transform)
                {
                    item.gameObject.SetActive(item.gameObject == state);
                }

                return;
            }

            if (CurrentState != null && !_allowReentry && state == CurrentState)
            {
                Log($"State change ignored. State machine \"{name}\" already in \"{state.name}\" state.");
                return;
            }

            Exit();
            Enter(state);
        }

        public void ChangeState(string? state)
        {
            CheckInit();

            if (state.IsNullOrEmpty())
            {
                Exit();
                return;
            }

            Transform? found = FindTransform(state);

            if (found != null)
            {
                ChangeState(found.gameObject);
            }
            else
            {
                LogWarning($"\"{name}\" does not contain a state by the name of \"{state}\" please verify the name of the state you are trying to reach.");
            }
        }

        private Transform? FindTransform(string stateName)
        {
            return transform.Cast<Transform>().FirstOrDefault(t => t.name.Equals(stateName, StringComparison.OrdinalIgnoreCase));
        }

        private void Enter(GameObject state)
        {
            _currentState = state;
            int index = state.transform.GetSiblingIndex();

            if (index == 0)
            {
                OnFirstStateEntered?.Invoke();
            }

            if (index == transform.childCount - 1)
            {
                OnLastStateEntered?.Invoke();
            }

            state.SetActive(true);

            Log($"(+) {name} ENTERED state: {state.name}");
            OnStateEntered?.Invoke(state);
        }

        private void Log(string message)
        {
            if (_verbose)
            {
                Debug.Log(message, this);
            }
        }

        private void LogWarning(string message)
        {
            Debug.LogWarning(message, this);
        }
    }
}
