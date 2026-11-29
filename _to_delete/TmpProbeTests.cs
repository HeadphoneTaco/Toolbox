using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Toolbox.Core.Tests.PlayMode
{
    public class TmpProbeTests
    {
        [UnityTest]
        public IEnumerator Probe()
        {
            Debug.Log("PROBE start lockState=" + Cursor.lockState + " focused=" + Application.isFocused);
            Cursor.lockState = CursorLockMode.Locked;
            Debug.Log("PROBE after set Locked: lockState=" + Cursor.lockState + " focused=" + Application.isFocused);
            yield return null;
            Debug.Log("PROBE next frame: lockState=" + Cursor.lockState + " focused=" + Application.isFocused);
            Cursor.lockState = CursorLockMode.None;
            yield return null;
        }
    }
}
