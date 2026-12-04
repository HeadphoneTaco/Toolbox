Refs #66 (part of #12)

## What this adds

Clears every compiler warning that comes from `Packages/com.toolbox.core` and `Packages/com.toolbox.tools`. The issue listed four; a clean compile of master showed 19 distinct warnings (earlier rounds had added more nullable warnings). No behaviour changes except one: `CollectionUtils.ShuffleInto` now throws `ArgumentNullException` for a null destination (it used to log a debug assertion and then fail with a null reference).

## Warnings

All 19 are from a clean compile (fresh Library) of master 98c83cea.

| File:line (master) | Warning | Can it really be null? | Change |
|---|---|---|---|
| tools/Editor/AssetDragnet/DragnetEngine.cs:17 | CS8602 | No. `string.IsNullOrEmpty` does not tell Unity's compiler that the value is non-null afterwards. | `root is { Length: > 0 } ? ... : ""`, same result |
| tools/Editor/AssetDragnet/DragnetMover.cs:79 | CS8604 | `Path.GetDirectoryName` can return null (root paths); the code already skips that. Same `IsNullOrEmpty` limitation. | `folder is { Length: > 0 } && ...` |
| tools/Editor/AssetDragnet/DragnetMover.cs:109 | CS8602 | Same as above (null at a root, already handled). | `folder is { Length: > 0 } && ...` |
| tools/Editor/MissingScripts/MissingScriptRemover.cs:64 | CS8602 | `AssetPath` is genuinely nullable and null is skipped; only the compiler lost track. | `path is not { Length: > 0 }` |
| tools/Tests/Editor/PrefabInstanceReplacerTests.cs:168 | CS8602 | No. `Assert.IsTrue(target != null)` made the compiler think `target` may be null. | `Assert.IsTrue(target, ...)` (Unity object to bool) |
| core/Editor/AssetBuckets/AssetBucketWatcher.cs:282 | CS8604 | `GetParentDirectory` returns null at the top; handled. Same `IsNullOrEmpty` limitation. | `path is { Length: > 0 } && ...` (the helper never returns an empty string) |
| core/Runtime/AssetBuckets/LazyAssetReference.cs:19 | CS8601 | Yes. The constructor takes `Object?`; a null asset is valid and means an empty reference. | Leave the reference at its default when `asset` is null, assign otherwise |
| core/Runtime/Utils/CollectionUtils.cs:71, 86 | CS8604, CS8602 | `Debug.Assert(destination != null)` made the compiler treat `destination` as maybe null. In a release build the assertion is gone, so a null destination would crash anyway. | Replaced the assertion with a real `ArgumentNullException` guard (new test) |
| core/Runtime/Utils/CollectionUtils.cs:119, 147 | CS8604 | The check is for destroyed Unity objects (and stray nulls) in a collection typed as non-null. | `if (!item)` (Unity's own test for null or destroyed) so the declared type stays non-null |
| core/Runtime/Utils/SerializableDictionary.cs:369 | CS8602 | No. `Initialize(0)` always assigns the buckets, but the compiler cannot see it. | `Initialize` now returns the array and `Insert` uses it |
| core/Tests/Editor/InspectorTestBase.cs:9 | CS0414 (unused field) | Not a null case. The field is read by reflection in the tests. | Added a read-only property that reads it |
| core/Tests/Editor/Utils/CollectionUtilsTests.cs:111 (two warnings) | CS8634, CS8622 | No. The test array was typed `string?[]` for no reason. | `string[]` |
| core/Tests/Editor/Utils/UnityUtilsTests.cs:123, 128, 138, 144 | CS8600, CS8602 | `GetOrSet` never returns null here; the field is `GameObject?` so the result is typed nullable. | `!` on the three `GetOrSet` results, the same pattern every non-test caller already uses |

## Account API warning

"Account API did not become accessible within 30 seconds" is logged by Unity's AI Assistant package (`com.unity.ai.assistant`, `ApiAccessibleState`). The owner found this and removed that package on master in commit 98c83cea "Remove AI Assistance Package". No Toolbox code logs it and no Toolbox action is needed.

## Evidence

Reviewer's run on 454dd4d in a clean copy of the branch: EditMode `total=645 passed=644 failed=0 skipped=1` (0 `error CS` lines, 0 warning lines naming `com.toolbox`), PlayMode `total=237 passed=237 failed=0`.

Builder's runs:

Toolbox compiler warnings in a clean compile (fresh Library): 19 before, 0 after. `error CS` lines: 0.

- EditMode: `total=645 passed=644 failed=0 skipped=1` (master baseline is 644 total, 643 passed, 1 skipped; the extra test is `ShuffleInto_NullDestination_Throws`).
- EditMode second run: `total=645 passed=644 failed=0 skipped=1`. (An earlier run launched with the `-nographics` flag failed 14 window and screenshot tests with "No graphic device is available"; that was the flag, not the code, and it is not counted as a result.)
- PlayMode run 1: `total=237 passed=237 failed=0 skipped=0`.
- PlayMode run 2: `total=237 passed=237 failed=0 skipped=0`.

## Not covered by tests

The nullable-annotation changes that keep the exact same behaviour have no new test; the existing tests for those files cover them. Only the `ShuffleInto` change has new behaviour, with a test.

## Manual checks

0. Switch to this branch.

   a. In the project folder (the folder that holds `Assets`, `Packages` and `ProjectSettings`), run `git switch AjsAgent/fix-66-warnings`.

   b. Move any other pull request's check scripts out of `Assets`.

   c. Return to Unity and let it recompile.

1. Make Unity compile both Toolbox packages again.

   a. In the Console window, click Clear.

   b. In the Project window, expand `Packages`, right-click `Toolbox Core` and choose Reimport. Wait for the progress bar to close.

   c. Right-click `Toolbox Tools` and choose Reimport. Wait for the progress bar to close.

2. Look for Toolbox warnings.

   a. In the Console toolbar, make sure the yellow warning-triangle toggle is on.

   b. Type `com.toolbox` in the Console search box. Expect no entries.

   c. Replace the search text with `warning CS`. Expect no entry naming a file under `Packages/com.toolbox.core` or `Packages/com.toolbox.tools`.

3. Clean up.

   a. Clear the Console search box. Nothing else changed in your project.
