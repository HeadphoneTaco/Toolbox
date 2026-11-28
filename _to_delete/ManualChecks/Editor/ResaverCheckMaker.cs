using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>Makes the sample materials for the Asset Resaver manual check in the pull request for issue 40.</summary>
public static class ResaverCheckMaker
{
    private const string Root = "Assets/ManualChecks/ResaverSample";

    [MenuItem("Tools/ManualChecks/Make Resaver Sample Assets")]
    private static void Make()
    {
        Directory.CreateDirectory(Root + "/Inner");
        AssetDatabase.Refresh();
        Shader shader = Shader.Find("Hidden/InternalErrorShader");
        AssetDatabase.CreateAsset(new Material(shader), Root + "/One.mat");
        AssetDatabase.CreateAsset(new Material(shader), Root + "/Two.mat");
        AssetDatabase.CreateAsset(new Material(shader), Root + "/Inner/Three.mat");
        for (int i = 0; i < 400; i++)
        {
            AssetDatabase.CreateAsset(new Material(shader), Root + "/Many" + i.ToString("000") + ".mat");
        }

        AssetDatabase.SaveAssets();
        Debug.Log("Resaver sample assets made in " + Root);
    }
}
