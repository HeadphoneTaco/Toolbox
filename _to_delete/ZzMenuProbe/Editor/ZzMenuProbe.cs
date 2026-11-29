using UnityEditor;

// Throwaway probe: which menu-item spelling makes Unity call the validate function. Delete after use.
public static class ZzMenuProbe
{
    [MenuItem("Tools/ZzProbe/P1 %&#k", false, 2000)] private static void P1() { }
    [MenuItem("Tools/ZzProbe/P1", true, 2000)] private static bool V1() { return false; }

    [MenuItem("Tools/ZzProbe/P2 %&#j", false, 2000)] private static void P2() { }
    [MenuItem("Tools/ZzProbe/P2 %&#j", true, 2000)] private static bool V2() { return false; }

    [MenuItem("Tools/ZzProbe/P3 %&#h", false, 2000)] private static void P3() { }
    [MenuItem("Tools/ZzProbe/P3", true)] private static bool V3() { return false; }

    [MenuItem("Tools/ZzProbe/P4", false, 2000)] private static void P4() { }
    [MenuItem("Tools/ZzProbe/P4", true, 2000)] private static bool V4() { return false; }

    [MenuItem("Tools/ZzProbe/P5 %&#g", false, 2000)] private static void P5() { }
    [MenuItem("Tools/ZzProbe/P5 %&#g", true)] private static bool V5() { return false; }
}
