#nullable enable
using System.Collections.Generic;
using UnityEngine;

namespace Toolbox.Core
{
    /// <summary>
    /// Tracks every game event/variable asset so each Play session can start clean even when
    /// Unity does not reload code (Enter Play Mode options with Domain Reload disabled).
    /// </summary>
    public static class GameEventRegistry
    {
        private static readonly List<BaseGameEvent> Registered = new List<BaseGameEvent>();

        /// <summary>Number of assets currently registered.</summary>
        public static int Count => Registered.Count;

        internal static void Register(BaseGameEvent asset)
        {
            if (!Registered.Contains(asset))
            {
                Registered.Add(asset);
            }
        }

        internal static void Unregister(BaseGameEvent asset)
        {
            Registered.Remove(asset);
        }

        /// <summary>
        /// Resets every known asset: variables return to their initial value and all listeners are removed.
        /// Also covers assets that are loaded but have not run OnEnable yet.
        /// </summary>
        public static void ResetAll()
        {
            BaseGameEvent[] loaded = Resources.FindObjectsOfTypeAll<BaseGameEvent>();
            List<BaseGameEvent> all = new List<BaseGameEvent>(Registered);
            all.AddRange(loaded);
            Registered.Clear();
            foreach (BaseGameEvent asset in all)
            {
                if (asset == null)
                {
                    continue;
                }

                asset.ResetState();
                Register(asset);
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void OnSubsystemRegistration()
        {
            ResetAll();
        }
    }
}
