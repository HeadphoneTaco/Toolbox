using Toolbox.Core.Editor;
using UnityEditor;
using UnityEngine;

/// <summary>Logs every immediate asset change event from AssetChangeHub, for the manual check in PR #51.</summary>
[InitializeOnLoad]
public static class AssetHubLogger
{
    static AssetHubLogger()
    {
        AssetChangeHub.SceneSaved += path => Debug.Log($"[AssetHubLogger] SceneSaved: {path}");
        AssetChangeHub.AssetsImported += paths => Debug.Log($"[AssetHubLogger] AssetsImported: {string.Join(", ", paths)}");
        AssetChangeHub.AssetsDeleted += paths => Debug.Log($"[AssetHubLogger] AssetsDeleted: {string.Join(", ", paths)}");
        AssetChangeHub.AssetsMoved += paths => Debug.Log($"[AssetHubLogger] AssetsMoved: {string.Join(", ", paths)}");
        AssetChangeHub.AssetsChanged += changes => Debug.Log($"[AssetHubLogger] AssetsChanged: {changes.Imported.Length} imported, {changes.Deleted.Length} deleted, {changes.MovedTo.Length} moved");
    }
}