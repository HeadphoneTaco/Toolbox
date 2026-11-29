# Handoff: AjsAgent/parity-20-asset-buckets

## What the work is for
CoreUtils parity (parent #12), round 3, plan step 3a: rebuild Asset Buckets in com.toolbox.core, the asset lists that refill themselves from their folders (object, prefab, prefab-reference, prefab-instance, audio, text, scene, game-variable and bucket buckets, the bucket watcher, the inspectors, and a settings switch to turn scanning off), with CoreUtils' PrefabInstanceBucket.GetOrCreate bug fixed.

## Where it stands
Paused by the owner on 2026-11-29 mid-build. The builder had committed 6b52698 "feat: add asset buckets (#20)" (58 files changed, 2265 lines added) and was waiting on its first EditMode test run when I stopped it at the owner's request. After building resumed, I ran the suites twice in its worktree: EditMode 493/496 with 2 failures both runs (WatcherRefillsBucketWhenFileIsAddedToItsFolder expected 2 got 1; WatcherRefillsBucketWhenFileIsDeleted expected 1 got 2), PlayMode 63/63 both runs, 0 compile errors. The GetOrCreate fix and its test are in the code. I sent the builder back. It measured the cause: Unity gives a deleted-then-recreated asset at the same path the same GUID, so the watcher's cached bucket list (compared by GUID) kept destroyed bucket objects. Fix a81ffc7: both cached lists also rebuild when a cached bucket is destroyed (2 lines in AssetBucketWatcher.cs). I checked its final result files, which name its worktree: EditMode 495/496 twice with all 4 watcher tests passing, PlayMode 63/63 twice; the fix was committed after those runs. Dropped: GenericBucketEditor (an empty subclass). The scanning switch is per machine (the builder's choice; the issue did not say). I changed the draft's file steps to use File Explorer > New > Text Document, and checked the Console line and the "Remove bucket source" undo name against the code. Pushed, pull request #78 opened, #20 labelled needs review, branch released from the builder's worktree (.claude/worktrees/agent-ae6d64107eaafc503, still on disk).

## The next step
The owner checks #78 (alongside #76 and #77; they touch different files). After the merge: close #20 with the label and an evidence comment, and ask about removing the builder's worktree.

## What is unverified
- The inspectors, the live watcher and the settings toggle on screen (manual steps 2 to 9 cover them).
- The compile-error count for the final four runs (their logs were not kept; the XML results are clean).

## The issue numbers
Parity parent #12. This branch: #20 via pull request #78. Also in review: #34 (#76), #43 (#77). Waiting on the owner's SQLite confirmation: #31.
