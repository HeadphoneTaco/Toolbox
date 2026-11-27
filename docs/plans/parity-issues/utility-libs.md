Part of #12

The shared helpers most other CoreUtils code relies on: collection, string, math, colour, reflection and file helpers, Unity extensions, full-name paths, the serializable dictionary, typed UnityEvents and RuntimeSet.

**Package:** Core (runtime).

**CoreUtils source** (under `coreutils-COPY/Packages/CoreUtils/`):
- `Runtime/Utils/CollectionUtils.cs`
- `Runtime/Utils/ColorHSL.cs`
- `Runtime/Utils/Colors.cs`
- `Runtime/Utils/ExtensionUtils.cs`
- `Runtime/Utils/FileUtils.cs`
- `Runtime/Utils/FullNameExtensions.cs`
- `Runtime/Utils/MathUtils.cs`
- `Runtime/Utils/PoseExtensions.cs`
- `Runtime/Utils/PrimeHelper.cs`
- `Runtime/Utils/ReflectionUtils.cs`
- `Runtime/Utils/SerializableDictionary.cs`
- `Runtime/Utils/StringUtils.cs`
- `Runtime/Utils/TransformExtensions.cs`
- `Runtime/Utils/UnityExtensions.cs`
- `Runtime/Utils/UnityUtils.cs`
- `Runtime/Utils/UnityEvents.cs`
- `Runtime/Utils/UnityEventBool.cs`
- `Runtime/Utils/UnityEventFloat.cs`
- `Runtime/Utils/UnityEventGameObject.cs`
- `Runtime/Utils/UnityEventInt.cs`
- `Runtime/Utils/UnityEventString.cs`
- `Runtime/Utils/RuntimeSet.cs`

**Notes:** The foundation plan said the float and string extensions would come across with the core; they did not, so the foundation code uses inline equivalents. Replace those with these helpers where it simplifies code.

## Depends on

- Nothing.

## Depended on by

- #13 Restore the import events and the unbatched change event
- #14 Restore converting game variable values to and from text
- #16 Rebuild the inspector attributes and editor base helpers
- #18 Rebuild the rest of the searchable popup
- #19 Rebuild Singleton and the app lifecycle tracker
- #20 Rebuild Asset Buckets
- #21 Rebuild saving game variables
- #23 Rebuild the event and variable listener components
- #24 Rebuild the input components on the new Input System
- #25 Rebuild the UI bindings
- #26 Rebuild the state machine
- #27 Rebuild the motion and visual effect components
- #28 Rebuild the object lifecycle and scene components
- #30 Rebuild a live view of running waits
- #31 Rebuild Asset Usages and its reference database
- #32 Rebuild Asset Dragnet
- #33 Rebuild the Transcribe Components wizard
- #34 Rebuild the Find Missing Scripts window
- #35 Rebuild the Object Bookmarks window
- #36 Rebuild Replace and Append Prefab Instance
- #37 Rebuild the scene editing commands
- #38 Rebuild the Instant Screenshot window
- #39 Rebuild the editor title changer
- #40 Rebuild the Asset Resaver
- #42 Rebuild Delete Empty Folders
- #43 Rebuild the Create C# Editor Script menu
- #46 Resolve name clashes between CoreUtils string helpers and .NET's built-in string methods

## Done when

It behaves like the CoreUtils original listed above, in the house code style (`_camelCase` fields, braces on their own line, UI Toolkit for new editor UI, the new Input System wherever input is read), with the bugs listed above fixed. Logic has automated tests, and the package's EditMode and PlayMode tests pass twice in Unity 6000.3.15f1. Anything only a person can check is listed as a manual check in the pull request.
