# Handoff: AjsAgent/parity-20-asset-buckets

## What the work is for
CoreUtils parity (parent #12), round 3, plan step 3a: rebuild Asset Buckets in com.toolbox.core, the asset lists that refill themselves from their folders (object, prefab, prefab-reference, prefab-instance, audio, text, scene, game-variable and bucket buckets, the bucket watcher, the inspectors, and a settings switch to turn scanning off), with CoreUtils' PrefabInstanceBucket.GetOrCreate bug fixed.

## Where it stands
Paused by the owner on 2026-11-29 mid-build. The builder had committed 6b52698 "feat: add asset buckets (#20)" (58 files changed, 2265 lines added) and was waiting on its first EditMode test run when I stopped it at the owner's request. After building resumed, I ran the suites twice in its worktree: EditMode 493/496 with 2 failures both runs (WatcherRefillsBucketWhenFileIsAddedToItsFolder expected 2 got 1; WatcherRefillsBucketWhenFileIsDeleted expected 1 got 2), PlayMode 63/63 both runs, 0 compile errors. The GetOrCreate fix and its test are in the code. I sent the builder back to find and fix the watcher cause. I pushed the branch to GitHub (origin/AjsAgent/parity-20-asset-buckets at 6b52698) so nothing is lost. A pull request draft exists at the scratchpad path pr-20.md (not checked by me yet). The builder's worktree, .claude/worktrees/agent-ae6d64107eaafc503, still holds the branch, with only Unity's own ProjectSettings rewrites uncommitted. #20 stays labelled in progress.

## The next step
When the owner resumes building: run EditMode and PlayMode twice in that worktree, review the commit against the CoreUtils source and the issue's done-when, check the draft against docs/plans/round3-builder-rules.md, then push, open the pull request and label #20 needs review. Do not start another builder until the owner says to resume.

## What is unverified
- Everything in 6b52698: it has not been compiled or tested.
- The pull request draft's content.

## The issue numbers
Parity parent #12. This branch: #20 (in progress, paused). Also open for review: #34 (pull request #76). Waiting on the owner's SQLite confirmation: #31.
