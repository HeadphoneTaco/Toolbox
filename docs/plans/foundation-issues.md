# Foundation issues

Copies of the issue texts as created on GitHub on 2026-11-27 (HeadphoneTaco/Toolbox). GitHub is the live copy.

---

## #1 Foundation: Core and Tools packages for Unity 6

Build the foundation of the toolbox: two Unity 6 packages, a small Core package that games can use on their own and a Tools package on top of it, with four rebuilt CoreUtils ideas in Core.

The plan is `docs/plans/foundation-plan.html` on branch `AjsAgent/foundation-plan`. The owner approved it with every suggestion on 2026-11-27.

### Decisions recorded with the approval

- Packages `com.toolbox.core` and `com.toolbox.tools`, namespaces `Toolbox.Core` and `Toolbox.Tools`, Unity 6000.3 only.
- Editor UI uses UI Toolkit; code follows the C# and Unity house standards (`_camelCase` private fields, braces on their own line).
- A: the change hub has one batched event only.
- B: variables reset on Play through a shared list and `RuntimeInitializeOnLoadMethod`, without relying on code reloading.
- C: the searchable dropdown is `AdvancedDropdown`, opened from a UI Toolkit button.
- D: settings have a shared project file and a per-user file.
- E: progress bars wait until a tool needs them.
- F: timers include a real-time wait and use `AwaitableCompletionSource` for manual waits.
- G: an editor test runs the play-mode tests once with code reloading on and once with it off.

### Steps

The five child issues below, built in order, each on its own branch with a pull request.

### Depends on

Nothing. This is the first build work in the repo.

### Depended on by

Every later tool in the Tools package. The owner's first goals come after this.

### Done when

All five child issues are closed, both packages compile in Unity 6000.3.15f1 with no errors, and every edit-mode and play-mode test in both packages passes in the Test Runner.

---

## #2 Foundation step 1: create the Core and Tools package skeletons

Part of #1

Create the two empty packages, `com.toolbox.core` and `com.toolbox.tools`, in the project's `Packages/` folder. Each gets four code libraries (assemblies): game code, editor-only code, editor tests and play-mode tests. Tools lists Core as a dependency in its `package.json`, and each Tools library references the matching Core library. Each package carries a `Third Party Notices.md` with the CoreUtils MIT licence (Copyright (c) 2021 Fantabulous Tech), because later steps copy CoreUtils code.

### Depends on

Nothing.

### Depended on by

#3, #4, #5 and #6: every other step builds inside these packages.

### Done when

Unity 6000.3.15f1 opens the project with no compile errors, and the Test Runner lists the edit-mode and play-mode test libraries of both packages (a `testables` entry is added to `Packages/manifest.json` if Unity does not list them on its own).

---

## #3 Foundation step 2: rebuild the asset change hub

Part of #1

Rebuild CoreUtils' asset change hub (`AssetImportTracker`) in the Core package's editor code. It gathers every file Unity imports, deletes or moves in one editor frame and sends one batched notice on the next editor update, or straight away when a `.cs` script is in the batch. It has one event only (decision A). The import logger becomes an on/off switch on the settings page once #5 builds it. The five unused single-purpose events and the unbatched `AssetsChanged` event are dropped.

### Depends on

#2 (the package skeletons). The logger switch also needs the settings page from #5.

### Depended on by

Later tools such as asset lists and asset-usage search, which react to file changes.

### Done when

Editor tests that import, move and delete files in a temporary Assets folder each produce exactly one batched notice on the next editor update. A test passing a `.cs` path gets the notice at once. The test files are removed afterwards.

---

## #4 Foundation step 3: rebuild game events and variables

Part of #1

Rebuild CoreUtils' game events and game variables in the Core package's game code. Events are asset files; a variable is an event that also holds a value and skips unchanged values. Values and old listeners reset when Play starts through a shared list and `RuntimeInitializeOnLoadMethod` (decision B), so the reset works with code reloading switched off. The range variable's limit events are fixed, the unused `thisT` type parameter is removed, and two listener components are ported: `GameEventSender` and `OnGameEventDoAction`. The inspector keeps its Raise button, built with UI Toolkit.

### Depends on

#2 (the package skeletons).

### Depended on by

Later game-side tools and listener components that connect objects through events.

### Done when

Play-mode tests pass for raising, changing, skipping unchanged values and resetting on Play. An editor test runs them once with code reloading on and once with it off (decision G), and both runs pass.

---

## #5 Foundation step 4: build the shared editor helpers

Part of #1

Build the shared editor helpers in the Core package's editor code: a Project Settings page with a shared project settings file and a per-user settings file (decision D, using `ScriptableSingleton` with `[FilePath]`); the `[AutoFill]`, `[AutoFillFromParent]`, `[AutoFillFromChildren]` and `[AutoFillFromScene]` attributes, with UI Toolkit drawers that also find components on switched-off objects; a searchable dropdown using `AdvancedDropdown` from a UI Toolkit button (decision C); and `[AutoFillAsset]`, searching with `AssetDatabase.FindAssets`. Progress bars are left out (decision E).

### Depends on

#2 (the package skeletons).

### Depended on by

The events and variables inspector in #4, and every later tool window and inspector.

### Done when

The settings page appears under Project Settings. In a test scene, every AutoFill attribute fills its field from switched-off objects when the Inspector shows the field. The dropdown filters as you type, and `[AutoFillAsset]` finds an asset by type.

---

## #6 Foundation step 5: replace Delay with async timer helpers

Part of #1

Replace CoreUtils' Delay system and its borrowed promise library with small helpers around Unity 6's `Awaitable`, in the Core package's game code. Helpers cover waiting until a test passes (with a time limit), waiting a number of frames, and waiting in real time while the game is paused (decision F). Manual waits use `AwaitableCompletionSource`. Every helper takes a cancel token so a wait stops when its object is destroyed.

### Depends on

#2 (the package skeletons).

### Depended on by

Later components that wait or fade over time, such as ports of `FadeCanvasGroup` and `TextFade`.

### Done when

Play-mode tests pass for each wait type, the time limit, waiting while the game is paused, and cancelling when the object is destroyed.
