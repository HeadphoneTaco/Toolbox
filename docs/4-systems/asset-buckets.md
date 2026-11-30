# Asset buckets

All file references are to `master`. Paths start at `Packages/com.toolbox.core/`.

## What it owns

Named lists of assets (audio clips, prefabs, scenes, text assets, game variables, other buckets) that
game code looks up by name at runtime. In the editor, buckets fill themselves from source folders.
Saving game variables and the option stack (#21, #22, round 4) depend on it.

## How it works

- `BaseBucket` (`Runtime/AssetBuckets/BaseBucket.cs:7`) is the runtime contract: a bucket name,
  `ItemNames` and `Has(name)`. The generic buckets add typed lookups. `BaseAssetBucket` holds
  direct asset references; `BaseAssetReferenceBucket` holds `LazyAssetReference` entries that load
  only when read, which keeps heavy prefab buckets light. `SceneBucket` can also write its scenes into
the build scene list (`Runtime/AssetBuckets/SceneBucket.cs:54`).
- `IAssetBucket` (`Runtime/AssetBuckets/IAssetBucket.cs`) is what the editor watcher needs: source
  folders, a `ManualUpdate` switch and two path checks. Those members are editor-only (`EDITOR_` names).
- `AssetBucketWatcher` (`Editor/AssetBuckets/AssetBucketWatcher.cs:15`) subscribes to the
  [asset change hub](asset-change-hub.md)'s batched `Changed` (`:61`). For each batch, it skips work
  when scanning is switched off (`:70`), while compiling or building (`:76`), for manual buckets
  (`:121`), and for buckets whose source folders did not change. It also skips small batches of
  imports that the bucket already holds (`:133`). Otherwise it refills the bucket. Saving is pushed to
  one `delayCall` per editor frame (`:295`).
- The watcher caches the list of buckets and rebuilds it when the set of bucket GUIDs changes or a
  cached bucket was destroyed. The destroyed-bucket check was the #20 fix `a81ffc7`.
- Inspectors (`Editor/AssetBuckets/*Editor.cs`, built through `BucketInspectorBuilder`) show the
  sources, a Force Refresh button, the found assets and duplicate names. Each change is one undo step.

## Invariants

- **The watcher never refills during compilation or a player build.**
- **A `ManualUpdate` bucket changes only through Force Refresh.**
- **Saving is batched.** One `AssetDatabase.SaveAssets` per editor frame at most; saving inside the
  postprocess callback would start another import.

## Traps

- A bucket deleted while cached left a destroyed object in the watcher's cache. That is the
  `a81ffc7` fix; keep the destroyed check (`_assetBuckets.Any(b => !b)`) when touching the cache.
- Two items with names that differ only in case count as duplicates in the inspector.
