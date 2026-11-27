"""Writes one Markdown body per CoreUtils parity issue, plus manifest.tsv (slug, title).

Run: python make_issues.py <parent-number>
Each child body says "Part of #<parent>" and names other children by title, because their
numbers are not known until GitHub creates them.
"""
import os
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
SRC = "coreutils-COPY/Packages/CoreUtils/"

STANDARD_DONE = (
    "It behaves like the CoreUtils original listed above, in the house code style (`_camelCase` fields, "
    "braces on their own line, UI Toolkit for new editor UI, the new Input System wherever input is read), "
    "with the bugs listed above fixed. Logic has automated tests, and the package's EditMode and PlayMode "
    "tests pass twice in Unity 6000.3.15f1. Anything only a person can check is listed as a manual check "
    "in the pull request."
)

# slug, title, package, source files, what it is, bugs/notes, depends on, depended on by
ISSUES = [
    ("hub-events", "Restore the import events and the unbatched change event", "Core (editor)",
     ["Editor/Utils/AssetImportTracker.cs"],
     "Bring back CoreUtils' public import events on the asset change hub: SceneSaved, AssetImported, "
     "AssetsImported, AssetsDeleted, AssetsMoved, and the unbatched AssetsChanged (sent at once, before batching).",
     "Dropped in the foundation (decision A) because nothing inside CoreUtils listened to the five events; "
     "restored because game projects could, and because the Scene Bucket editor uses AssetsChanged.",
     ["Nothing (the hub is already built)."],
     ["Asset Buckets"]),
    ("value-text", "Restore converting game variable values to and from text", "Core (runtime)",
     ["Runtime/GameVariables/BaseGameVariable.cs", "Runtime/GameVariables/GameVariable*.cs"],
     "Bring back `Parse` and a settable `ValueString` on every game variable type, using invariant culture "
     "for numbers as CoreUtils did.",
     "Dropped in the foundation because only the save system used it; restored because saving is coming back.",
     ["Nothing (events and variables are built)."],
     ["Saving game variables"]),
    ("utility-libs", "Rebuild the utility and extension libraries", "Core (runtime)",
     ["Runtime/Utils/CollectionUtils.cs", "Runtime/Utils/ColorHSL.cs", "Runtime/Utils/Colors.cs",
      "Runtime/Utils/ExtensionUtils.cs", "Runtime/Utils/FileUtils.cs", "Runtime/Utils/FullNameExtensions.cs",
      "Runtime/Utils/MathUtils.cs", "Runtime/Utils/PoseExtensions.cs", "Runtime/Utils/PrimeHelper.cs",
      "Runtime/Utils/ReflectionUtils.cs", "Runtime/Utils/SerializableDictionary.cs", "Runtime/Utils/StringUtils.cs",
      "Runtime/Utils/TransformExtensions.cs", "Runtime/Utils/UnityExtensions.cs", "Runtime/Utils/UnityUtils.cs",
      "Runtime/Utils/UnityEvents.cs", "Runtime/Utils/UnityEventBool.cs", "Runtime/Utils/UnityEventFloat.cs",
      "Runtime/Utils/UnityEventGameObject.cs", "Runtime/Utils/UnityEventInt.cs", "Runtime/Utils/UnityEventString.cs",
      "Runtime/Utils/RuntimeSet.cs"],
     "The shared helpers most other CoreUtils code relies on: collection, string, math, colour, reflection and "
     "file helpers, Unity extensions, full-name paths, the serializable dictionary, typed UnityEvents and RuntimeSet.",
     "The foundation plan said the float and string extensions would come across with the core; they did not, "
     "so the foundation code uses inline equivalents. Replace those with these helpers where it simplifies code.",
     ["Nothing."],
     ["Most other parity issues, especially the components, Asset Buckets and the editor tools"]),
    ("attributes", "Rebuild the inspector attributes and editor base helpers", "Core (runtime and editor)",
     ["Runtime/Utils/ReadOnlyAttribute.cs", "Editor/Utils/ReadOnlyDrawer.cs", "Runtime/Utils/ToggleButtonAttribute.cs",
      "Editor/Utils/ToggleButtonAttributeEditor.cs", "Editor/Utils/AttributeDrawer.cs", "Editor/Utils/Editor.cs",
      "Editor/Utils/CustomEditorStyle.cs", "Editor/Utils/PropertyUtils.cs", "Editor/Utils/ReorderableListGUI.cs",
      "Editor/Utils/EditorSelectionTracker.cs"],
     "`[ReadOnly]` and `[ToggleButton]` with their drawers, the typed `Editor<T>` base class, shared editor styles, "
     "property helpers, the reorderable-list helper and the selection tracker.",
     "Drawers in UI Toolkit.",
     ["Rebuild the utility and extension libraries"],
     ["Components and editor tools that use these attributes or helpers"]),
    ("progress", "Rebuild the progress bars", "Core (editor)",
     ["Editor/Utils/ProgressBar.cs"],
     "Cancellable progress bars, including the step-by-step and counted kinds, for long editor jobs.",
     "Set aside in the foundation (decision E). Blocking jobs need a cancellable modal bar; consider Unity's "
     "Progress API for background jobs.",
     ["Nothing."],
     ["Asset Usages, Asset Dragnet, Find Missing Scripts, Asset Resaver"]),
    ("searchable-popup", "Rebuild the rest of the searchable popup", "Core (editor)",
     ["Editor/SearchablePopup/SearchablePopup.cs", "Editor/SearchablePopup/SearchablePopupEditorWindow.cs"],
     "The parts of CoreUtils' searchable popup the foundation did not cover: searchable enum fields "
     "(`EnumPropertyField`), grouped tree menus, the optional \"create new item\" entry, and the popup window.",
     "The foundation replaced only the asset list with Unity's AdvancedDropdown (decision C).",
     ["Nothing."],
     ["Editor tools that show searchable enum or tree menus"]),
    ("singleton", "Rebuild Singleton and the app lifecycle tracker", "Core (runtime)",
     ["Runtime/Utils/Singleton.cs", "Runtime/Utils/SingletonScriptableObject.cs", "Runtime/Utils/AppTracker.cs"],
     "`Singleton<T>` (finds, loads from Resources, or creates one instance; never during quit), "
     "`SingletonScriptableObject<T>` and `AppTracker` (playing/quitting state and a quit event).",
     "Must also work with code reloading off on Play (reset static state at start-up, like game events).",
     ["Rebuild the utility and extension libraries"],
     ["Saving game variables, input components, object lifecycle components"]),
    ("asset-buckets", "Rebuild Asset Buckets", "Core (runtime and editor)",
     ["Runtime/AssetBuckets/*.cs (14 files)", "Editor/AssetBuckets/*.cs (5 files)"],
     "Asset lists that keep themselves up to date from source folders, read by game code without Resources: "
     "object, prefab, prefab-reference, prefab-instance, audio, text, scene, game-variable and bucket buckets, "
     "the bucket watcher, the inspectors, and the settings switch to turn scanning off.",
     "Bug to fix: `PrefabInstanceBucket.GetOrCreate` returns nothing when the instance already exists.",
     ["Restore the import events and the unbatched change event", "Rebuild the utility and extension libraries"],
     ["Saving game variables, the option stack and variable initializer"]),
    ("saving", "Rebuild saving game variables", "Core (runtime)",
     ["Runtime/GameVariables/Storage.cs", "Runtime/GameVariables/SaveLoadVariables.cs"],
     "`Storage` (saves chosen variables to a JSON file) and `SaveLoadVariables` (saves a bucket of variables "
     "to PlayerPrefs, with a reset-progress event).",
     "Bugs to fix: `Storage` matches saved values by list position, so reordering the list loads values into "
     "the wrong variables; it writes inside `Application.dataPath`, which is read-only in builds on several platforms.",
     ["Restore converting game variable values to and from text", "Rebuild Asset Buckets",
      "Rebuild Singleton and the app lifecycle tracker"],
     ["Nothing yet."]),
    ("option-stack", "Rebuild the option stack and the variable initializer", "Core (runtime)",
     ["Runtime/GameVariables/OptionStackBool.cs", "Runtime/GameVariables/InitGameVariables.cs"],
     "`OptionStackBool` (a bool that several objects push and pop values onto; the latest wins) and "
     "`InitGameVariables` (initialises every variable in a bucket on Awake).",
     "",
     ["Rebuild Asset Buckets"],
     ["Nothing yet."]),
    ("listeners", "Rebuild the event and variable listener components", "Core (runtime)",
     ["Runtime/Utils/EnableOnBool.cs", "Runtime/Utils/OnFloatEventToBool.cs", "Runtime/Utils/OnGameEventSetActive.cs",
      "Runtime/Utils/OnGameEventSetAnimator.cs", "Runtime/Utils/OnGameVariableSetActive.cs",
      "Runtime/Utils/OnGameVariableSetEnabled.cs", "Runtime/Utils/OnGameVariableToggle.cs",
      "Runtime/Utils/OnVariableBoolEvents.cs", "Runtime/Utils/OnVariableFloatEvents.cs",
      "Runtime/Utils/OnVariableStringEvents.cs", "Runtime/Utils/QuitEventHandler.cs",
      "Runtime/Utils/SendGameEventOnEnter.cs", "Runtime/Utils/SetBoolOnEnable.cs",
      "Runtime/Utils/SetGameEventBoolWhenEnabled.cs", "Runtime/Utils/TriggerSound.cs",
      "Editor/Utils/TriggerSoundEditor.cs"],
     "The components that connect game events and variables to objects: show, hide, enable, toggle, set "
     "animator values, map floats to bools, raise events on enter or enable, and play sounds.",
     "`GameEventSender` and `OnGameEventDoAction` are already built.",
     ["Rebuild the utility and extension libraries", "Rebuild the inspector attributes and editor base helpers"],
     ["Nothing yet."]),
    ("input", "Rebuild the input components on the new Input System", "Core (runtime)",
     ["Runtime/Utils/Keyboard.cs", "Runtime/Utils/RaiseEventOnKeyPress.cs", "Runtime/Utils/RaiseGameEventOnInput.cs",
      "Runtime/Utils/EscapeQuit.cs", "Runtime/Utils/EventOnMouseDown.cs"],
     "The `Keyboard` key-binding service and the components that raise events or quit on key presses and "
     "mouse clicks.",
     "CoreUtils reads Unity's old input system (`KeyCode`, `Input`); the house standards require the new "
     "Input System, so key bindings map onto Input System controls or actions.",
     ["Rebuild Singleton and the app lifecycle tracker"],
     ["Nothing yet."]),
    ("ui-bindings", "Rebuild the UI bindings", "Core (runtime and editor)",
     ["Runtime/UI/*.cs (9 files)", "Editor/UI/ToggleBindingEditor.cs"],
     "Bindings between UI controls and game variables (button, toggle, slider, dropdown, value text, "
     "anti-aliasing option), canvas-group and text fades, and the aspect-ratio lock.",
     "`FadeCanvasGroup` and `TextFade` used the Delay system; rebuild them on the async wait helpers.",
     ["Rebuild the utility and extension libraries"],
     ["Nothing yet."]),
    ("state-machine", "Rebuild the state machine", "Core (runtime and editor)",
     ["Runtime/StateMachine/*.cs (4 files)", "Runtime/Utils/OnStateChangeEvents.cs",
      "Editor/StateMachine/StateEditor.cs", "Editor/StateMachine/StateMachineEditor.cs"],
     "Child objects as states with one active at a time, state events, and an inspector with a button per "
     "state that also works outside Play mode.",
     "",
     ["Rebuild the utility and extension libraries", "Rebuild the inspector attributes and editor base helpers"],
     ["Nothing yet."]),
    ("motion", "Rebuild the motion and visual effect components", "Core (runtime and editor)",
     ["Runtime/Utils/Bounce.cs", "Runtime/Utils/Pulse.cs", "Runtime/Utils/PulseMaterial.cs", "Runtime/Utils/ColorOffset.cs",
      "Runtime/Utils/RotateRigidbody.cs", "Runtime/Utils/RandomRotate.cs", "Runtime/Utils/RandomInitialRotation.cs",
      "Runtime/Utils/RotateWithTarget.cs", "Runtime/Utils/FollowTargets.cs", "Runtime/Utils/LookAtTarget.cs",
      "Editor/Utils/LookAtTargetEditor.cs", "Runtime/Utils/AlwaysOnTop.cs", "Runtime/Utils/DistributeChildren.cs",
      "Runtime/Utils/DistributeChildrenInGrid.cs"],
     "Components that move, rotate, pulse, colour, follow, face, or lay out objects.",
     "`AlwaysOnTop` used the Delay system; rebuild it on the async wait helpers.",
     ["Rebuild the utility and extension libraries"],
     ["Nothing yet."]),
    ("lifecycle", "Rebuild the object lifecycle and scene components", "Core (runtime)",
     ["Runtime/Utils/DestroyAfterTime.cs", "Runtime/Utils/DestroyOnAwake.cs", "Runtime/Utils/HideOnAwake.cs",
      "Runtime/Utils/DisableInBuild.cs", "Runtime/Utils/DisableInRelease.cs", "Runtime/Utils/ShowRandomly.cs",
      "Runtime/Utils/RandomObjectSelection.cs", "Runtime/Utils/PauseOnEnable.cs", "Runtime/Utils/ForceCursorLock.cs",
      "Runtime/Utils/AdditiveSceneLoader.cs", "Runtime/Utils/CanvasSorter.cs", "Runtime/Utils/CanvasSorterManager.cs",
      "Runtime/Utils/TriggerEvents.cs"],
     "Components that destroy, hide, disable or randomly show objects, pause, lock the cursor, load scenes "
     "additively, sort canvases and raise trigger events.",
     "",
     ["Rebuild the utility and extension libraries", "Rebuild Singleton and the app lifecycle tracker"],
     ["Nothing yet."]),
    ("animator", "Rebuild the animator helpers", "Core (runtime)",
     ["Runtime/Utils/ForceAnimState.cs", "Runtime/Utils/RandomAnim.cs", "Runtime/Utils/SetAnimatorBase.cs",
      "Runtime/Utils/SetAnimatorBool.cs", "Runtime/Utils/SetAnimatorInt.cs"],
     "Components that force or randomise animator states and set animator parameters.",
     "`SetAnimatorBase` used the Delay system; rebuild it on the async wait helpers.",
     ["Rebuild the utility and extension libraries"],
     ["Nothing yet."]),
    ("waits-viewer", "Rebuild a live view of running waits", "Core (editor)",
     ["Editor/Delay/DelayEditor.cs", "Runtime/Delay/Delay.cs"],
     "CoreUtils' Delay inspector listed every running delay and its name while playing. The foundation replaced "
     "Delay with async waits, which have no such list.",
     "Decide the design first: track waits started through the Wait helpers (name, owner, time left) and show "
     "them in an editor window. Plain `Awaitable` waits cannot be listed.",
     ["Nothing (the wait helpers are built)."],
     ["Nothing yet."]),
    ("asset-usages", "Rebuild Asset Usages and its reference database", "Tools (editor)",
     ["Editor/EditorTools/AssetUsages/*.cs (7 files)", "Editor/EditorTools/AssetUsages/SQLite4Unity/SQLite.cs"],
     "\"Find All Uses in Project\": a database of which assets use which, kept up to date on import, the "
     "Asset Usages and Asset Usage Analysis windows, and the settings switches. Also give `[AutoFillAsset]` "
     "its fast component-prefab search through the database again.",
     "Bug to fix: queries paste file paths into the SQL text, so a path containing a quote breaks them. "
     "Check the SQLite native library works on Windows ARM64 (this machine).",
     ["Rebuild the progress bars", "Rebuild the utility and extension libraries"],
     ["`[AutoFillAsset]` fast search"]),
    ("dragnet", "Rebuild Asset Dragnet", "Tools (editor)",
     ["Editor/EditorTools/AssetDragnet/Scripts/*.cs (8 files)"],
     "Batch rename and move of assets (and plain files) with ordered regex rules, a folder-tree preview and "
     "moves that keep asset IDs.",
     "",
     ["Rebuild the progress bars", "Rebuild the utility and extension libraries"],
     ["Nothing."]),
    ("transcribe", "Rebuild the Transcribe Components wizard", "Tools (editor)",
     ["Editor/EditorTools/TranscribeComponentsWizard.cs"],
     "Copies components from one object hierarchy to another (matching children by name, then position), "
     "and rewrites references so they point into the target hierarchy.",
     "",
     ["Rebuild the utility and extension libraries"],
     ["Nothing."]),
    ("missing-scripts", "Rebuild the Find Missing Scripts window", "Tools (editor)",
     ["Editor/EditorTools/FindMissingScriptsWindow.cs"],
     "Finds missing scripts in the open scenes or in every prefab, counts them, and removes them.",
     "",
     ["Rebuild the progress bars", "Rebuild the utility and extension libraries"],
     ["Nothing."]),
    ("bookmarks", "Rebuild the Object Bookmarks window", "Tools (editor)",
     ["Editor/EditorTools/ObjectBookmarkWindow.cs"],
     "Bookmarks for assets (by ID) and scene objects (by hierarchy path) to select and open them quickly.",
     "Scene bookmarks break when a parent is renamed; keep the behaviour but note it, or improve it if cheap.",
     ["Rebuild the utility and extension libraries"],
     ["Nothing."]),
    ("replace-prefab", "Rebuild Replace and Append Prefab Instance", "Tools (editor)",
     ["Editor/EditorTools/ReplacePrefabInstance.cs"],
     "Replaces (Ctrl+Alt+R) or appends (Ctrl+Alt+Shift+R) selected scene objects with a selected prefab, "
     "keeping position, rotation, scale and order, as one undo step.",
     "",
     ["Nothing."],
     ["Nothing."]),
    ("scene-commands", "Rebuild the scene editing commands", "Tools (editor)",
     ["Editor/Utils/EditorUtils.cs", "Editor/Utils/PrefabUtils.cs"],
     "Tools menu commands: Group (Ctrl+G), Ungroup (Ctrl+Shift+G), Zero Selected (Ctrl+Shift+Z), Zero to "
     "Children Center, Sort Siblings, Apply Selected (Ctrl+Shift+A), Revert Selected, Really Break Prefab "
     "Instance, Select Source Prefab, Reset Child Transform Overrides, Save Project Shortcut.",
     "Bug to fix: Apply Selected never applies anything; it only raises events nothing listens to. "
     "Zero also resets scale, which CoreUtils' docs did not say; document it.",
     ["Rebuild the utility and extension libraries"],
     ["Nothing."]),
    ("screenshot", "Rebuild the Instant Screenshot window", "Tools (editor)",
     ["Editor/EditorTools/Instant Screenshot/ScreenshotTaker.cs"],
     "Renders a chosen camera at any resolution multiplier and saves a PNG, in or out of Play mode.",
     "",
     ["Nothing."],
     ["Nothing."]),
    ("title-changer", "Rebuild the editor title changer", "Tools (editor)",
     ["Editor/Utils/UnityEditorTitleChanger.cs"],
     "Adds version-control details to the Unity editor's window title.",
     "Windows only (user32 calls); check it on Windows ARM64. Consider Unity's `EditorApplication.updateMainWindowTitle`, "
     "which works on every platform.",
     ["Nothing."],
     ["Nothing."]),
    ("resaver", "Rebuild the Asset Resaver", "Tools (editor)",
     ["Editor/Utils/AssetResaver.cs", "Editor/Utils/AssetResaver.Resaver.cs"],
     "Forces selected or all assets to re-save in the current format, with Perforce handling.",
     "",
     ["Rebuild the progress bars"],
     ["Nothing."]),
    ("lighting-copy", "Rebuild Copy and Paste Lighting Settings", "Tools (editor)",
     ["Editor/Utils/CopyLightingSettings.cs"],
     "Copies one scene's lighting and render settings and pastes them into another.",
     "It reaches Unity internals by reflection; check they still exist in Unity 6.",
     ["Nothing."],
     ["Nothing."]),
    ("delete-empty-folders", "Rebuild Delete Empty Folders", "Tools (editor)",
     ["Editor/EditorTools/DeleteEmptyFolders.cs"],
     "Deletes empty folders under Assets, deepest first, with their .meta files.",
     "",
     ["Nothing."],
     ["Nothing."]),
    ("editor-script-menu", "Rebuild the Create C# Editor Script menu", "Tools (editor)",
     ["Editor/EditorTools/CreateEditorScriptContextMenu.cs"],
     "Right-click a component script > Create > C# Editor Script to make a matching custom editor.",
     "Generated editors should follow the house style.",
     ["Nothing."],
     ["Nothing."]),
]


def bullet_list(items):
    return "\n".join("- " + item for item in items)


# Dependencies by issue number, from a scan of each issue's CoreUtils source files for uses of what
# other issues provide (2026-11-27). Erring toward a dependency only costs waiting time.
DEPS = {
    "13": ["15"], "14": ["15"], "15": [], "16": ["15"], "17": [], "18": ["15"], "19": ["15"],
    "20": ["13", "15", "16"], "21": ["14", "15", "19", "20"], "22": ["20"], "23": ["15", "16"],
    "24": ["15", "19"], "25": ["14", "15"], "26": ["15", "16"], "27": ["15", "16", "19"],
    "28": ["15", "19"], "29": [], "30": ["15", "19"], "31": ["14", "15", "16", "17"], "32": ["15"],
    "33": ["15"], "34": ["15", "16"], "35": ["15"], "36": ["15"], "37": ["15"], "38": ["15"],
    "39": ["15", "46"], "40": ["15", "17"], "41": [], "42": ["15"], "43": ["15", "16"],
    "46": ["15"],
}


def load_numbers():
    """Maps issue titles to numbers from created.tsv, once the issues exist."""
    numbers = {}
    path = os.path.join(HERE, "created.tsv")
    if os.path.exists(path):
        with open(path, encoding="utf-8") as handle:
            for line in handle:
                slug, number, title = line.rstrip("\n").split("\t")
                numbers[title] = number
    return numbers


def with_number(text, numbers):
    return "#" + numbers[text] + " " + text if text in numbers else text


def main():
    parent = sys.argv[1]
    numbers = load_numbers()
    by_slug = {}
    if numbers:
        with open(os.path.join(HERE, "created.tsv"), encoding="utf-8") as handle:
            for line in handle:
                slug, number, title = line.rstrip("\n").split("\t")
                by_slug[slug] = (number, title)
    title_of = {number: title for number, title in by_slug.values()}
    manifest = []
    for slug, title, package, sources, what, notes, depends, depended in ISSUES:
        if slug in by_slug:
            number = by_slug[slug][0]
            depends = ["#" + d + " " + title_of[d] for d in DEPS[number]] or ["Nothing."]
            users = sorted((n for n, ds in DEPS.items() if number in ds), key=int)
            depended = ["#" + u + " " + title_of[u] for u in users] or ["Nothing yet."]
        lines = [
            "Part of #" + parent,
            "",
            what,
            "",
            "**Package:** " + package + ".",
            "",
            "**CoreUtils source** (under `" + SRC + "`):",
            bullet_list("`" + s + "`" for s in sources),
        ]
        if notes:
            lines += ["", "**Notes:** " + notes]
        lines += [
            "",
            "## Depends on",
            "",
            bullet_list(with_number(d, numbers) for d in depends),
            "",
            "## Depended on by",
            "",
            bullet_list(depended),
            "",
            "## Done when",
            "",
            STANDARD_DONE,
            "",
        ]
        with open(os.path.join(HERE, slug + ".md"), "w", encoding="utf-8", newline="\n") as handle:
            handle.write("\n".join(lines))
        manifest.append(slug + "\t" + title)
    with open(os.path.join(HERE, "manifest.tsv"), "w", encoding="utf-8", newline="\n") as handle:
        handle.write("\n".join(manifest) + "\n")
    print(len(ISSUES), "issue bodies written")


if __name__ == "__main__":
    main()
