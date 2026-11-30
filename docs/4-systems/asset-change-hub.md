# Asset change hub

Editor only. All file references are to `master`. Paths start at `Packages/com.toolbox.core/`.

## What it owns

The one place editor code hears about asset imports, deletes and moves. Every tool that reacts to
asset changes (asset buckets today, Asset Usages in #31 later) subscribes here instead of writing its
own `AssetPostprocessor`.

## How it works

- `AssetChangeHub` (`Editor/AssetChanges/AssetChangeHub.cs:13`) is the `AssetPostprocessor`. Each
  `OnPostprocessAllAssets` call does two things (`:62`, `:63`):
  1. **At once**, it raises the unbatched events: `SceneSaved` (per `.unity` path), `AssetImported`
     (per path), `AssetsImported`, `AssetsDeleted`, `AssetsMoved` and `AssetsChanged`. These came back
     in #13.
  2. **Batched**, it hands the paths to `AssetChangeBatcher`
     (`Editor/AssetChanges/AssetChangeBatcher.cs:11`). That class merges every call in one editor frame
     into a single `AssetChanges` and sends it as `Changed` on the next `EditorApplication.delayCall`.
- If any changed path is a `.cs` script, the batcher flushes at once (`AssetChangeBatcher.cs:44`)
  instead of waiting. A script change starts a code reload, and a pending `delayCall` would be lost
  with it.
- With the user setting "log asset imports" on, each batch is logged
  (`AssetChangeHub.cs:52`; see [Toolbox settings](toolbox-settings.md)).
- The batcher holds no Unity state, so it is unit tested directly.

## Invariants

- **`Changed` fires once per batch, never once per postprocess call.** Subscribers do expensive work
  (refilling buckets) and depend on this.
- **A batch that contains a script is never deferred.**
- Subscribers hook in from `[InitializeOnLoadMethod]` and unsubscribe before they subscribe, so a code
  reload never doubles a handler. `AssetBucketWatcher.Init` is the pattern to copy.

## Traps

- A real `.cs` import through the hub reloads code and ends a running test session, so it cannot be
  covered by an automated test. It is listed as unverified in the handoff notes for #13.
