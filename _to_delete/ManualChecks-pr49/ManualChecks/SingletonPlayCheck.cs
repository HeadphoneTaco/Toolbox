using Toolbox.Core;
using UnityEngine;

/// <summary>
///     Logs whether AppTracker and a test singleton can be created on Play, and logs the quit event on Stop.
///     Put it on any GameObject in an open scene, then press Play.
/// </summary>
public class SingletonPlayCheck : MonoBehaviour
{
    private void Start()
    {
        AppTracker tracker = AppTracker.Instance;
        ManualCheckSingleton singleton = ManualCheckSingleton.Instance;

        string trackerName = tracker != null ? tracker.name : "null";
        string singletonName = singleton != null ? singleton.name : "null";
        Debug.Log($"[SingletonPlayCheck] AppTracker: {trackerName}, IsQuitting: {AppTracker.IsQuitting}, ManualCheckSingleton: {singletonName}");

        AppTracker.OnQuit += LogQuit;
    }

    private static void LogQuit()
    {
        Debug.Log("[SingletonPlayCheck] OnQuit raised");
    }
}