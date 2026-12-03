# Handoff: AjsAgent/parity-31-asset-usages

## What the work is for
CoreUtils parity (parent #12), round 3, the last issue: rebuild Asset Usages and its reference database (#31) in com.toolbox.tools.

## Where it stands
Built by a builder in worktree .claude/worktrees/agent-a18ce6ea27641472a (now detached, branch released). One commit, f9daf42c (52 files): Editor/AssetUsages (the Asset Usages and Asset Usage Analysis windows in UI Toolkit, GuidDataService, GuidDatabase, settings, AutoFillPrefabSearch), the sqlite-net wrapper unchanged with its licence, and SQLite 3.54.1 as Plugins/x86_64/sqlite3.dll and Plugins/ARM64/sqlite3.dll, each Editor-only on its own CPU. I checked both DLLs are byte-for-byte the verified downloads in _downloads/sqlite-3.54.1. The repo's .gitignore ignores *.dll and ARM64/, so those files went in with `git add -f`.

Shared files touched: Core's Editor/AutoFill/AutoFillAssetFinder.cs (an internal ComponentPrefabSearch hook; null or an exception falls back to the normal search), Core's Editor/AssemblyInfo.cs (InternalsVisibleTo for Toolbox.Tools.Editor and its tests), and the Tools package's Third Party Notices.md.

Tests: all four runs came after the commit (commit 16:55, runs 16:57 to 17:02). EditMode total 606, passed 605, skipped 1, twice; PlayMode 218 of 218, twice. Every result file names the builder's worktree; no "multiple plugins" message. The SQLite version tests (QueriesRunOnTheCurrentSqliteLibrary, QueriesGoThroughTheBundledSqlite: `select sqlite_version()` is 3.54.1) passed in both EditMode runs. The logs are only 79 bytes each, so the 0 `error CS` count proves little; the passing runs do. Result files: the session scratchpad folder results.

Twelve CoreUtils bugs fixed, each with a regression test: parameterised queries (the quoted-path bug), removing by path never removed usage rows, a moved asset lost its users, every file counted as using itself, chunking duplicates, folders stored as files, a dependency with no GUID threw, an open transaction after a failure, Auto Fill missing prefab variants and derived components, Find in Hierarchy passing an int where Unity 6.3 takes an EntityId, lost back and forward history, and a stale Analysis window. Drops: the always-empty "References in Hierarchy" list, the 900-ID limit, CustomEditorStyles, UsageInfo.OnGUI and the unused IsReferencedBy, and the no-op "Removing Old Files" step. The database stays at Library/GuidRefs.db; the settings are shared (ProjectSettings/ToolboxAssetUsages.asset), as CoreUtils had them. The old EditorPrefs scan date is no longer read, so the first start may rescan once.

My draft changes: the helper's menu moved to Tools/Toolbox/Manual Checks/Asset Usages/ (a text constant only), step 3's right-hand counts marked as measured on a clean master (the owner's folder has uncommitted Assets/Settings changes), step 7 asks the owner to report if the Hierarchy filter does not narrow to Check Holder (no test or run has shown it), and clean-up now names both helper files and ends with `git switch master`. Pushed; pull request #87 opened (MERGEABLE). #31 labelled needs review.

## The next step
Done. The owner merged #87 as 0656054c (2026-12-03); #31 is closed with the AjsAgent completed this label and an evidence comment. Round 3 is complete. Testing in the native ARM64 editor is issue #88. The builder worktree was removed with the owner's yes (2026-12-03); the branch AjsAgent/parity-31-asset-usages is kept.

## What is unverified
- The ARM64 library has never loaded or run a query (the editor here is x64 under emulation).
- Window looks, and the Hierarchy search that Find in Hierarchy starts (manual step 7).
- The database on macOS or Linux: no library is shipped, as in CoreUtils.

## The issue numbers
Parity parent #12. This branch: #31 via pull request #87, merged and closed. ARM64 testing: #88.
