using System;
using System.Collections.Generic;
using UnityEngine;

namespace Toolbox.Core
{
    /// <summary>
    ///     Clears the static state of every singleton when Play starts. With code reloading off on Play,
    ///     static fields survive from the last session, so each generic singleton registers a reset here.
    /// </summary>
    internal static class SingletonRegistry
    {
        private static readonly List<Action> _resets = new List<Action>();

        internal static void Register(Action reset)
        {
            _resets.Add(reset);
        }

        internal static void ResetAll()
        {
            foreach (Action reset in _resets)
            {
                reset();
            }

            AppTracker.ResetState();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void OnSubsystemRegistration()
        {
            ResetAll();
        }
    }
}
