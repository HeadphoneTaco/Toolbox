#nullable enable
using System;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Toolbox.Core.Tests.PlayMode
{
    /// <summary>Reset on Play; run the suite with and without TOOLBOX_DISABLE_DOMAIN_RELOAD=1.</summary>
    public class ResetOnPlayTests
    {
        internal const string EnvVar = "TOOLBOX_DISABLE_DOMAIN_RELOAD";
        internal const string AssetName = "ToolboxResetOnPlayVariable";

        // Survives into Play only when code is NOT reloaded.
        internal static bool s_SetupRanInThisDomain;
        internal static int s_ListenerCalls;

        private static bool DisableReloadRequested => Environment.GetEnvironmentVariable(EnvVar) == "1";

        [Test, PrebuildSetup(typeof(DirtyBeforePlay)), PostBuildCleanup(typeof(DirtyBeforePlay))]
        public void Play_StartsWithInitialValueAndNoOldListeners()
        {
            Assert.AreEqual(DisableReloadRequested, s_SetupRanInThisDomain,
                "code reloading mode in Play does not match the requested mode (reload requested off=" + DisableReloadRequested + ")");

            GameVariableInt? v = Resources.FindObjectsOfTypeAll<GameVariableInt>().FirstOrDefault(x => x.name == AssetName);
            Assert.IsNotNull(v, "variable dirtied before Play should still exist");
            Assert.AreEqual(4, v!.Value, "value must be back to its initial value at Play start");
            v.Value = 5;
            Assert.AreEqual(0, s_ListenerCalls, "listener added before Play must be gone");
            UnityEngine.Object.DestroyImmediate(v);
        }

#if UNITY_EDITOR
        private class DirtyBeforePlay : IPrebuildSetup, IPostBuildCleanup
        {
            private const string KeyEnabled = "Toolbox.ResetTest.OptionsEnabled";
            private const string KeyOptions = "Toolbox.ResetTest.Options";

            public void Setup()
            {
                SessionState.SetBool(KeyEnabled, EditorSettings.enterPlayModeOptionsEnabled);
                SessionState.SetInt(KeyOptions, (int)EditorSettings.enterPlayModeOptions);
                EditorSettings.enterPlayModeOptionsEnabled = true;
                EditorSettings.enterPlayModeOptions = DisableReloadRequested
                    ? EnterPlayModeOptions.DisableDomainReload
                    : EnterPlayModeOptions.None;

                s_SetupRanInThisDomain = true;
                s_ListenerCalls = 0;
                GameVariableInt v = ScriptableObject.CreateInstance<GameVariableInt>();
                JsonUtility.FromJsonOverwrite("{\"m_InitialValue\":4}", v);
                v.ResetValue();
                v.name = AssetName;
                v.hideFlags = HideFlags.HideAndDontSave;
                v.Changed += _ => s_ListenerCalls++;
                v.Value = 99;
                s_ListenerCalls = 0;
            }

            public void Cleanup()
            {
                EditorSettings.enterPlayModeOptionsEnabled = SessionState.GetBool(KeyEnabled, false);
                EditorSettings.enterPlayModeOptions = (EnterPlayModeOptions)SessionState.GetInt(KeyOptions, 0);
            }
        }
#else
        private class DirtyBeforePlay : IPrebuildSetup, IPostBuildCleanup
        {
            public void Setup() { }
            public void Cleanup() { }
        }
#endif
    }
}
