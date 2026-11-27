Part of #12

Asset lists that keep themselves up to date from source folders, read by game code without Resources: object, prefab, prefab-reference, prefab-instance, audio, text, scene, game-variable and bucket buckets, the bucket watcher, the inspectors, and the settings switch to turn scanning off.

**Package:** Core (runtime and editor).

**CoreUtils source** (under `coreutils-COPY/Packages/CoreUtils/`):
- `Runtime/AssetBuckets/*.cs (14 files)`
- `Editor/AssetBuckets/*.cs (5 files)`

**Notes:** Bug to fix: `PrefabInstanceBucket.GetOrCreate` returns nothing when the instance already exists.

## Depends on

- #13 Restore the import events and the unbatched change event
- #15 Rebuild the utility and extension libraries
- #16 Rebuild the inspector attributes and editor base helpers

## Depended on by

- #21 Rebuild saving game variables
- #22 Rebuild the option stack and the variable initializer

## Done when

It behaves like the CoreUtils original listed above, in the house code style (`_camelCase` fields, braces on their own line, UI Toolkit for new editor UI, the new Input System wherever input is read), with the bugs listed above fixed. Logic has automated tests, and the package's EditMode and PlayMode tests pass twice in Unity 6000.3.15f1. Anything only a person can check is listed as a manual check in the pull request.
