Refs #3 (part of #1)

## What this adds

`Toolbox.Core.Editor.AssetChangeHub`, the single place to hear about asset changes in the editor:

- One event, `AssetChangeHub.Changed`, carrying an `AssetChanges` batch with the imported, deleted, moved-from and moved-to paths.
- Every import Unity reports within one editor frame is merged into one batch (paths de-duplicated) and sent once on the next editor update.
- When a batch contains a `.cs` script, it is sent straight away, because a script change reloads the code and a delayed send would be lost.
- When "Log asset imports" is on (Edit > Project Settings > Toolbox, this machine only), each batch is logged with its counts and file lists, capped at 5,000 paths per list.

The merging logic lives in `AssetChangeBatcher`, which holds no Unity state, so it is unit tested directly.

## Changes from CoreUtils

- Dropped five single-purpose events (`SceneSaved`, `AssetImported`, `AssetsImported`, `AssetsDeleted`, `AssetsMoved`); nothing in CoreUtils listened to them.
- Dropped the unbatched `AssetsChanged` event (decision A); only Scene Buckets used it, and that is not part of the foundation.

## Evidence

Run in batch mode on a separate checkout with the `unity` command-line tool, Unity 6000.3.15f1:

- EditMode, first run: `total="26" passed="25" failed="0" skipped="1"`.
- EditMode, second run: `total="26" passed="25" failed="0" skipped="1"`.
- PlayMode: `total="9" passed="9" failed="0"`.
- The skipped test is the dropdown real-window test from #5, which cannot open a window in batch mode.
- The new tests (batcher merging, de-duplication, immediate send for scripts, empty batches; hub create, move and delete of real files in a temporary Assets folder) all passed in both runs.
- No `error CS` lines in the Unity logs.

## Not covered by tests

- The immediate send for a real `.cs` import is tested only through the batcher; importing a real script inside a test would trigger a recompile.
- The import logging has no automated test. To check it by hand: turn on "Log asset imports", then create or rename any asset; the Console shows one summary per change.
