# Handoff: AjsAgent/parity-39-title-changer

## What the work is for
CoreUtils parity (parent #12), round 3: rebuild the editor title changer (#39) in com.toolbox.tools.

## Where it stands
Built by a builder in worktree .claude/worktrees/agent-a9a732094c550e69a (now detached, branch released). The builder handed back after one EditMode run; I committed Unity's filled-in folder meta (9c548fd2, same GUID) and ran the other three passes. Code: Editor/TitleChanger (TitleChangerSettings, TitleText, GitBranchReader, UnityEditorTitleChanger, TitleChangerSettingsSection) and Tests/Editor/TitleChangerTests.cs (14 tests). It uses Unity's EditorApplication.updateMainWindowTitle instead of CoreUtils' Windows user32 calls; two per-machine settings on Project Settings > Toolbox, "This machine only".

Tests: EditMode total 568, passed 567, skipped 1, twice (builder's run on 3279c595, mine on 9c548fd2; only the folder meta differs); PlayMode 218 of 218, twice on 9c548fd2. Every result file names the builder's worktree; 0 `error CS` lines in my runs' logs.

Draft checks: the editor reports Version Control mode "Visible Meta Files" with no plugin, so the git branch shows; Unity 6000.3.15f1; the folder rule gives "Toolbox" for this project. I wrote the exact titles into steps 2, 3, 4 and 5, added Don't Save to step 4's new scene, made the clean-up's `git switch master` unconditional, and rewrote two example paths without a drive letter. Pushed; pull request #85 opened (MERGEABLE). #39 labelled needs review.

## Decisions for the owner (in the draft)
- Settled 2026-12-01: the git branch is shown when Unity has no version control plugin (owner's choice, Decisions.md). No code change.

## The next step
Done. The owner merged #85 as bc559441 (2026-12-01); #39 is closed with the AjsAgent completed this label and an evidence comment. Follow-up: issue #86, options to show the scene name and the build target. The builder worktree was removed with the owner's yes (2026-12-01); the branch AjsAgent/parity-39-title-changer is kept.

## What is unverified
- The real title bar text (a test cannot read the window title); the manual check covers it.
- Settings surviving an editor restart; Unity's version control plugin path (no plugin here).

## The issue numbers
Parity parent #12. This branch: #39 via pull request #85, merged and closed. Follow-up: #86.
