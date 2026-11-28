using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class TmpManualCheckProbe
{
    [UnityTest]
    public IEnumerator Probe()
    {
        new GameObject("Check").AddComponent(System.Type.GetType("AnimatorHelpersCheck, Assembly-CSharp"));
        yield return new WaitForSeconds(2f);
    }
}
