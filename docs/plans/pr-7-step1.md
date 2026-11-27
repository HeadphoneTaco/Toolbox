Refs #2 (part of #1)

## What this adds

Two embedded packages in `Packages/`, empty apart from their setup:

- `com.toolbox.core` and `com.toolbox.tools` (Tools depends on Core), version 0.1.0, Unity 6000.3.
- Four code libraries (assemblies) per package: game code, editor-only code, editor tests and play-mode tests. Each game and editor library has an `AssemblyInfo.cs` that lets its tests see internal code.
- One smoke test per test library, checking that the libraries under test load.
- `Third Party Notices.md` in each package with the CoreUtils MIT licence, because later steps copy CoreUtils code.

## Also changed

- `.gitignore`: a NuGet rule (`**/[Pp]ackages/*`) was hiding the whole `Packages/` folder, so `Packages/manifest.json` had never been committed. The rule now lets through `manifest.json`, `packages-lock.json` and the `com.toolbox.*` packages.
- `Packages/manifest.json` and `packages-lock.json` are now tracked. The manifest adds `"testables": ["com.toolbox.core", "com.toolbox.tools"]` so the Test Runner lists the package tests.
- `.gitignore` now excludes `.claude/settings.local.json`, which an automatic checkpoint commit had picked up.

## Evidence

Run in batch mode on a separate checkout with the `unity` command-line tool, Unity 6000.3.15f1:

- `unity test <checkout> --mode EditMode`: `result="Passed" total="2" passed="2" failed="0"`
- `unity test <checkout> --mode PlayMode`: `result="Passed" total="2" passed="2" failed="0"`
- No `error CS` lines in the Unity logs.

## Before merging

The main checkout has `Packages/manifest.json` on disk but not tracked. After this merges, switching that checkout to `master` may report that the untracked manifest would be overwritten. The committed manifest is that file plus the `testables` entry.
