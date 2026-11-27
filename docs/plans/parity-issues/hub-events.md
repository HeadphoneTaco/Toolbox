Part of #12

Bring back CoreUtils' public import events on the asset change hub: SceneSaved, AssetImported, AssetsImported, AssetsDeleted, AssetsMoved, and the unbatched AssetsChanged (sent at once, before batching).

**Package:** Core (editor).

**CoreUtils source** (under `coreutils-COPY/Packages/CoreUtils/`):
- `Editor/Utils/AssetImportTracker.cs`

**Notes:** Dropped in the foundation (decision A) because nothing inside CoreUtils listened to the five events; restored because game projects could, and because the Scene Bucket editor uses AssetsChanged.

## Depends on

- #15 Rebuild the utility and extension libraries

## Depended on by

- #20 Rebuild Asset Buckets

## Done when

It behaves like the CoreUtils original listed above, in the house code style (`_camelCase` fields, braces on their own line, UI Toolkit for new editor UI, the new Input System wherever input is read), with the bugs listed above fixed. Logic has automated tests, and the package's EditMode and PlayMode tests pass twice in Unity 6000.3.15f1. Anything only a person can check is listed as a manual check in the pull request.
