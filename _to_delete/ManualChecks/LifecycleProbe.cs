using System.Collections;
using Toolbox.Core;
using UnityEngine;

// Manual check helper for the lifecycle components. Lives in Assets/ManualChecks, not in the package.
public class LifecycleProbe : MonoBehaviour
{
    public TriggerEvents Zone;
    public Transform Mover;
    public GameObject PausePanel;
    public CanvasSorter[] Canvases;

    private void Start()
    {
        Zone.OnEnter.AddListener(() => Debug.Log("LifecycleCheck: TriggerEvents OnEnter"));
        Zone.OnExit.AddListener(() => Debug.Log("LifecycleCheck: TriggerEvents OnExit"));
        StartCoroutine(MoveRoutine());
        StartCoroutine(PauseRoutine());
        StartCoroutine(SortReport());
    }

    private IEnumerator MoveRoutine()
    {
        while (true)
        {
            Mover.position = Zone.transform.position + new Vector3(8, 0, 0);
            yield return new WaitForSecondsRealtime(1.5f);
            Mover.position = Zone.transform.position;
            yield return new WaitForSecondsRealtime(1.5f);
        }
    }

    private IEnumerator PauseRoutine()
    {
        yield return new WaitForSecondsRealtime(2f);
        PausePanel.SetActive(true);
        Debug.Log("LifecycleCheck: pause on, timeScale=" + Time.timeScale);
        yield return new WaitForSecondsRealtime(2f);
        PausePanel.SetActive(false);
        Debug.Log("LifecycleCheck: pause off, timeScale=" + Time.timeScale);
    }

    private IEnumerator SortReport()
    {
        yield return new WaitForSecondsRealtime(1f);
        string text = "";
        foreach (CanvasSorter c in Canvases)
        {
            text += c.name + "=" + c.Order + " ";
        }

        Debug.Log("LifecycleCheck: canvas orders " + text.Trim());
    }
}
