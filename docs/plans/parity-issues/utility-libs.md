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

- Most other parity issues, especially the components, Asset Buckets and the editor tools

## Done when

It behaves like the CoreUtils original listed above, in the house code style (`_camelCase` fields, braces on their own line, UI Toolkit for new editor UI, the new Input System wherever input is read), with the bugs listed above fixed. Logic has automated tests, and the package's EditMode and PlayMode tests pass twice in Unity 6000.3.15f1. Anything only a person can check is listed as a manual check in the pull request.
