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
        internal static bool _setupRanInThisDomain;
        internal static int _listenerCalls;

        private static bool DisableReloadRequested => Environment.GetEnvironmentVariable(EnvVar) == "1";

        // Editor only: the setup creates the variable inside the editor just before Play, and a built
        // player has no editor. Resetting on Play only matters in the editor anyway (issue #47).
        [Test, PrebuildSetup(typeof(DirtyBeforePlay)), PostBuildCleanup(typeof(DirtyBeforePlay))]
        [UnityPlatform(RuntimePlatform.WindowsEditor, RuntimePlatform.OSXEditor, RuntimePlatform.LinuxEditor)]
        public void Play_StartsWithInitialValueAndNoOldListeners()
        {
            Assert.AreEqual(DisableReloadRequested, _setupRanInThisDomain,
                "code reloading mode in Play does not match the requested mode (reload requested off=" + DisableReloadRequested + ")");

            GameVariableInt? v = Resources.FindObjectsOfTypeAll<GameVariableInt>().FirstOrDefault(x => x.name == AssetName);
            Assert.IsNotNull(v, "variable dirtied before Play should still exist");
            Assert.AreEqual(4, v!.Value, "value must be back to its initial value at Play start");
            v.Value = 5;
            Assert.AreEqual(0, _listenerCalls, "listener added before Play must be gone");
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

                _setupRanInThisDomain = true;
                _listenerCalls = 0;
                GameVariableInt v = ScriptableObject.CreateInstance<GameVariableInt>();
                JsonUtility.FromJsonOverwrite("{\"_initialValue\":4}", v);
                v.ResetValue();
                v.name = AssetName;
                v.hideFlags = HideFlags.HideAndDontSave;
                v.Changed += _ => _listenerCalls++;
                v.Value = 99;
                _listenerCalls = 0;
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
