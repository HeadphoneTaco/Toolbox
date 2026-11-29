# Handoff: AjsAgent/parity-28-lifecycle

## What the work is for
CoreUtils parity (parent #12), round 3, plan step 3d: rebuild the object lifecycle and scene components in com.toolbox.core (DestroyAfterTime, DestroyOnAwake, HideOnAwake, DisableInBuild, DisableInRelease, ShowRandomly, RandomObjectSelection, PauseOnEnable, ForceCursorLock, AdditiveSceneLoader, CanvasSorter, CanvasSorterManager, TriggerEvents).

## Where it stands
Built by a builder (commit 6d92cd4, then the cursor-lock fix 5b96c71 after the owner found the list enabling before the cursor was really locked: 13 components in Runtime/Utils/Lifecycle, 20 play-mode tests in Tests/Runtime/Lifecycle). Shared file touched: Toolbox.Core.asmdef now references Unity.InputSystem (installed at 1.19.0) for ForceCursorLock, which reads the new Input System (Caps Lock by default) and locks as soon as it is enabled (CoreUtils waited for the first key press). Other changes: ShowRandomly with chance 1 always shows; CanvasSorterManager skips a missing camera and destroyed sorters; AdditiveSceneLoader strips only a leading Assets/ and trailing .unity; PauseOnEnable drops destroyed entries. No drops. I checked its result files, which name its worktree: EditMode 520/521 twice, PlayMode 83/83 twice (63 plus 20 new), 0 compile errors. I reworded the draft's steps 1c, 3c, 3d (random results may repeat) and 4a (stop Play before adding a component). Pushed, pull request #79 opened, #28 labelled needs review, branch released from the builder's worktree (.claude/worktrees/agent-ad733590be731da98, still on disk).

## The next step
The owner checks #79. #25 (UI bindings) is still being built and may also touch Toolbox.Core.asmdef (for uGUI); if both change the references list, the second merge needs that file merged by hand. After #79 merges: close #28 with the label and an evidence comment; ask about removing the builder's worktree.

## What is unverified
- DisableInBuild in a real build and DisableInRelease in a release build (the editor only runs the other branch).
- A real additive scene load and the Caps Lock key press (manual steps 2 and 4 cover the key).
- The manual steps have not been run in an open editor.

## The issue numbers
Parity parent #12. This branch: #28 via pull request #79. Being built: #25. Waiting on the owner's SQLite confirmation: #31.
