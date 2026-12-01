using System.Reflection;
using Toolbox.Core;
using UnityEditor;
using UnityEngine;

public static class MotionCheck
{
    private const string CreateMenu = "Tools/Toolbox/Manual Checks/Motion/Create Check Objects";
    private const string LogMenu = "Tools/Toolbox/Manual Checks/Motion/Log Check Results";

    [MenuItem(CreateMenu)]
    private static void Create()
    {
        GameObject target = new GameObject("MotionTarget");
        target.transform.position = new Vector3(3, 5, 4);
        GameObject looker = GameObject.CreatePrimitive(PrimitiveType.Cube);
        looker.name = "MotionLooker";
        looker.transform.position = new Vector3(0, 0, -6);
        LookAtTarget look = looker.AddComponent<LookAtTarget>();
        Set(look, "_target", target.transform);
        Set(look, "_flip", true);
        look.UpdateLook();

        GameObject quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
        quad.name = "MotionPulseQuad";
        quad.transform.position = new Vector3(0, 0, -3);
        quad.GetComponent<MeshRenderer>().sharedMaterial = new Material(Shader.Find("Sprites/Default")) { color = Color.red };
        quad.AddComponent<PulseMaterial>();

        Log();
    }

    [MenuItem(LogMenu)]
    private static void Log()
    {
        GameObject looker = GameObject.Find("MotionLooker");
        GameObject target = GameObject.Find("MotionTarget");
        if (looker == null || target == null)
        {
            Debug.Log("Motion check: objects not found, run Create Check Objects first");
            return;
        }

        Vector3 away = (looker.transform.position - target.transform.position).normalized;
        Debug.Log("Motion check: looker faces away, angle " + Vector3.Angle(looker.transform.forward, away).ToString("F1"));
        Debug.Log("Motion check: scene material count " + CountSceneMaterials());
    }

    // Counts only materials that live in the scene or were made at runtime. Material files and Unity's own render and
    // editor materials (hidden ones, and any named "Hidden/...", such as URP's FallbackError) come and go by
    // themselves, so counting them makes the number drift.
    private static int CountSceneMaterials()
    {
        int count = 0;
        foreach (Material material in Resources.FindObjectsOfTypeAll<Material>())
        {
            if (!EditorUtility.IsPersistent(material)
                && (material.hideFlags & HideFlags.DontSave) == 0
                && !material.name.StartsWith("Hidden/", System.StringComparison.Ordinal))
            {
                count++;
            }
        }

        return count;
    }

    private static void Set(object target, string field, object value)
    {
        target.GetType().GetField(field, BindingFlags.Instance | BindingFlags.NonPublic).SetValue(target, value);
    }
}