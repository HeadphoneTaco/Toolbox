#nullable enable
using System;
using Toolbox.Core;
using UnityEditor;
using UnityEngine;

/// <summary>Manual check for pull request #46: the renamed string helpers against .NET's built-in methods.</summary>
public static class Pr46Check
{
    [MenuItem("Tools/PR46 Check/Run String Helper Check")]
    private static void Run()
    {
        string[] builtIn = "a,,b".Split(",");
        string[] helper = "a,,b".SplitNonEmpty(",");
        Debug.Log($"PR46 Split: built-in gives {builtIn.Length} parts, SplitNonEmpty gives {helper.Length} parts");

        string? missing = null;
        Debug.Log($"PR46 ContainsSafe on a null text: {missing.ContainsSafe("x", StringComparison.Ordinal)}");

        Debug.Log($"PR46 ReplaceAll: {"Hello hello HELLO".ReplaceAll("hello", "bye", StringComparison.OrdinalIgnoreCase)}");
    }
}
