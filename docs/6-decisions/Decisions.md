# Decisions

Dated record of design decisions for the Toolbox project. The first two entries are newest first; every entry after them is added at the end, so read from the third entry down for the order things happened.


## 2026-11-27: Foundation build plan approved

The owner wrote "Build plan approved: Foundation" after approving `docs/plans/foundation-plan.html` with every suggestion. No separate design page was approved first; the plan page served as the design. Issues: parent #1, steps #2 to #6.

- Two packages: `com.toolbox.core` (games can use it alone) and `com.toolbox.tools` (depends on Core), namespaces `Toolbox.Core` and `Toolbox.Tools`, Unity 6000.3 only.
- Core holds four rebuilt CoreUtils ideas: the asset change hub, events and variables, shared editor helpers, and async timers.
- Editor UI uses UI Toolkit. Code follows the house C# and Unity standards (`_camelCase` private fields, braces on their own line), so ported CoreUtils code is restyled.
- A: the asset change hub has one batched event; the unbatched `AssetsChanged` event and five unused single-purpose events are dropped.
- B: variables and their listeners reset on Play through a shared list and `RuntimeInitializeOnLoadMethod`, without relying on code reloading.
- C: the searchable dropdown is `AdvancedDropdown`, opened from a UI Toolkit button.
- D: settings have a shared project file and a per-user file.
- E: progress bars are left out until a tool needs them.
- F: timers include a real-time wait; manual waits use `AwaitableCompletionSource`; the Delay system and promise library are dropped.
- G: an editor test runs the play-mode tests once with code reloading on and once off.
- Each copied CoreUtils file keeps its MIT licence: each package ships a `Third Party Notices.md`.

## 2026-11-26: This workspace follows the house rules in full

The owner chose to follow the house-rules plugin as written in this workspace only, including pushing `AjsAgent/` branches and opening issues and pull requests with `gh`.

## 2026-11-27: Foundation build order changed

Steps are built #5 and #6 first (in parallel), then #3 and #4, instead of #3 to #6 in order. Reason: #3 needs the settings page from #5, #4 uses #5's helpers, and #6 depends only on #2. Reversible: nothing is lost by switching back.

## 2026-11-27: Live Inspector edits notify listeners

The #4 builder dropped CoreUtils' behaviour where editing a variable in the Inspector during Play notifies its listeners. The owner chose to bring it back. Parse/string conversion stays dropped, because only the dropped save system used it.

## 2026-11-27: Foundation plan complete

All five steps (#2 to #6) merged into master by bdb3450; the owner approved closing the parent #1. Next work comes from the owner's first goals for the Tools package.

## 2026-11-27: Goal is full CoreUtils parity

The owner set the goal: every CoreUtils feature working as it did, with its bugs fixed. This reverses the earlier "comes back only when a goal needs it" stance for set-aside pieces, and reverses decision A (dropping the unbatched AssetsChanged event) and the value-to-text drop. Defaults taken in the build stage, reversible: K1 restore the five import events, AssetsChanged and value-to-text, keep thisT dropped; K2 same features under Toolbox names, not drop-in. Parent issue #12 with children #13 to #43.

## 2026-11-27: Parity build plan approved, with choices

The owner wrote "Build plan approved: Parity" with these choices:

- A: one pull request per issue (31), to isolate changes for later troubleshooting.
- B: ship an ARM64 SQLite library alongside the x64 one, to avoid problems from translating between architectures.
- C: x64 VM check at the end of each round.
- D: the four rounds unchanged.
- E: drop the running-waits viewer (#30); plain Unity waits cannot be listed.
- F: use Unity's own title hook (EditorApplication.updateMainWindowTitle) instead of CoreUtils' direct Windows calls.
- G: a cancellable pop-up progress bar only, as CoreUtils did.

## 2026-11-27: Daily notes go into git

The owner asked to commit the docs/5-today notes (Today.md and the handoff notes), so the handoff check stops flagging them. This reverses the session-start instruction to keep scaffolded docs on this machine only. docs/6-decisions/ stays local until the owner says otherwise.

## 2026-11-27: Decisions log goes into git

The owner asked to commit docs/6-decisions/ as well. Nothing from the house-rules docs is kept local any more.

## 2026-11-28: All rebuilt tool menus go under Tools > Toolbox

The owner chose one menu home for every rebuilt tool: Tools > Toolbox (CoreUtils used Tools/CoreUtils and others). Item names and shortcuts stay as in CoreUtils; each pull request lists old path → new path. At decision time master already used Toolbox everywhere; #55 (Dragnet) and #57 (Bookmarks) already did; #56 (Transcribe) is being moved; the #36 and #37 builders were told. Deviation: the #56 fix ran alongside two builders, three Unity runs at once instead of the two-builder limit.

## 2026-11-28: "Create new" duplicate check stays as in CoreUtils

In the searchable pop-up (#18, pull request #53), a typed name counts as a duplicate only when it matches a whole entry name, ignoring case and spaces, as CoreUtils did. So `bow` is allowed when the list holds `Weapons/Bow`. The owner chose this over also refusing last-part matches. The #53 manual check (step 5) had wrongly promised `bow` would be refused; it now uses `potion`.

## 2026-11-28: Group and Ungroup Selected leave CoreUtils' shortcuts

During pull request #60's manual check, Ctrl+G opened a clash dialog: in the owner's editor it is also used by Assets/Generate (the AI Assistant package) and ShaderGraph's Node Group, and Ctrl+Shift+G is Unity's own GameObject/Create Empty Parent. The owner chose to move them: Group Selected is now Ctrl+Alt+Shift+G and Ungroup Selected is Alt+Shift+G (eded237), each bound to nothing else in that editor. This departs from CoreUtils parity on purpose. A clean-project shortcut check for every tool is part of #65.

## 2026-11-28: Select Source Prefab is dropped

During pull request #60's manual check, the owner pointed out that Unity's Inspector already does what Select Source Prefab did: clicking a prefab instance's Prefab field highlights the source prefab in the Project window, and the Select button selects it. The owner chose to drop the command rather than keep it for parity. Removed in 0b7e2a6: the menu item, its lookup helper and that helper's test; the menu-count test now expects ten commands.

## 2026-11-28: Really Break Prefab Instance is dropped

During pull request #60's manual check, the owner compared it with Unity's own Prefab menu. The rebuilt command called the same function as Prefab > Unpack Completely; its only extra was starting from any object inside the prefab (Unity offers Unpack only on the outermost prefab root). The check also found its undo entry was named "Unpack Prefab instance" rather than its own name. The owner chose to drop it. Removed in 28b1752 with its two tests; the menu-count test now expects nine commands.

## 2026-11-28: Save Project Shortcut is dropped

During pull request #60's manual check, the owner asked how it differed from Unity's File > Save Project. The rebuilt command called AssetDatabase.SaveAssets (the asset save) and logged a Console line; its only real addition was the Ctrl+Alt+Shift+S shortcut, and Unity's own Save Project can be bound to a key in the Shortcut Manager. Whether Unity's Save Project also writes project settings stayed unverified (its menu item is in native code, and the Unity manual page returned 404). The owner chose to drop it. Removed in 839cd25 with ProjectCommands.cs and its test; the menu-count test now expects eight commands.

## 2026-11-28: CoreUtils string helpers are renamed (#46, option 1)

Three CoreUtils string helpers share their names and parameters with methods built into Unity 6's .NET, so `text.Split("x")` and similar calls quietly run the built-in method. The owner chose option 1: rename them to `SplitNonEmpty`, `ContainsSafe` and `ReplaceAll`, and keep the old names as thin forwards marked `[Obsolete]` that point to the new names. This replaces parity ledger K3's default (keep the names, call them by class name). The owner also chose to build only #46 next, then stop for the x64 VM check at the end of round 2.

## 2026-11-29: Create C# Editor Script stays under Assets > Create (#43)

The owner's rule puts every rebuilt tool's menu under Tools > Toolbox. Create C# Editor Script is a right-click action on a script in the Project window, and only items under Unity's Assets menu appear in that right-click menu, so moving it would remove the feature. It stays at Assets > Create, as in CoreUtils. Decided by the agent when building resumed; the owner can reverse it.

## 2026-11-29: Force Cursor Lock's key is a real off switch (#28)

In the editor, Escape frees the cursor but a click in the Game view locks it again, while Force Cursor Lock's own key (Caps Lock by default) frees it until the key is pressed again; clicks do not relock. The owner chose to keep this: the key is a deliberate off switch (so menus can be clicked), as in CoreUtils, and Escape is Unity's temporary editor release. Step 4 of pull request #79 explains the difference.

## 2026-11-30: The documentation tiers are committed on the notes branch

**Context.** The house-rules plugin found four tiers missing and asked for them to be scaffolded. It also said the repo is owned by `HeadphoneTaco`, not the account the plugin is set up for (`Ajw2003`), so the new files should go in `.git/info/exclude` and never leave this machine. They were first written that way.

**Decision.** The owner chose to commit and push them: `docs/1-landing/`, `docs/2-roadmap/`, `docs/3-state/`, `docs/4-systems/`, `docs/README.md`, `docs/archive/README.md`, `docs/generated/README.md` and `CHANGELOG.md`, all on `AjsAgent/foundation-plan`, beside tiers 5 and 6.

**Why.** The owner owns the repo, so the plugin's "someone else's repo" default does not fit here. Keeping every tier on one branch keeps the notes in one place.

**Status.** Standing.

## 2026-11-30: Listener components listen for their whole lifetime (#23)

**Context.** The #23 builder made most of the rebuilt listener components (EnableOnBool, OnGameEventSetActive, OnGameVariableSetActive, OnGameVariableSetEnabled, OnGameVariableToggle, OnVariableBoolEvents, OnVariableFloatEvents and TriggerSound) subscribe in Awake and unsubscribe in OnDestroy, not OnEnable and OnDisable. Pull request #81 asked the owner to confirm.

**Decision.** The owner chose to keep it ("Yes, keep it"). OnFloatEventToBool, OnVariableStringEvents and QuitEventHandler keep OnEnable and OnDisable, as in the draft.

**Why.** These components usually hide their own object. With OnEnable and OnDisable, a hidden object stops listening and never hears the event that should show it again. Every listener still unsubscribes when destroyed, and the tests check that no listener is left behind.

**Status.** Standing.

## 2026-12-01: Look At Target does nothing with an empty target (#27)

**Context.** The #27 builder made the rebuilt LookAtTarget face the camera when its target is empty, using a fallback that CoreUtils declared but never used. Pull request #84 asked the owner to choose.

**Decision.** The owner chose "Do nothing as before": an empty target leaves the object's rotation alone. The fallback was removed in 06a324b4, with a test that checks the rotation is unchanged.

**Why.** Scenes built with CoreUtils that leave the target empty would otherwise start turning towards the camera.

**Status.** Standing.

## 2026-12-01: The title changer shows the git branch (#39)

**Context.** CoreUtils' editor title changer only knew Unity's version control plugins, such as Perforce, so in a git project it showed `[no version control]`. The #39 rebuild reads the current branch from `.git/HEAD` when Unity has no version control plugin. Pull request #85 asked the owner to confirm.

**Decision.** The owner chose "Show the git branch". When Unity has no plugin and the project folder holds a git repository, the title ends with the branch name, or the short commit id on a detached HEAD. `[no version control]` remains for a project with no repository.

**Why.** This project uses git with Unity's Version Control mode set to Visible Meta Files, so CoreUtils' text would carry no information here.

**Status.** Standing.

## 2026-12-01: Asset Usages uses SQLite 3.54.1 for both CPUs (#31)

**Context.** Choice B (2026-11-27) said to ship an ARM64 SQLite library beside CoreUtils' x64 one, each loading only on its own CPU, with the ARM64 file and its source confirmed before any download. Checking first showed that CoreUtils' `sqlite3.dll` is SQLite 3.6.23 from March 2010, x64 only. It also showed that the Unity editor on the owner's machine is an x64 program running under emulation on Windows ARM64, so it loads the x64 library.

**Decision.** The owner chose option 1: replace CoreUtils' 2010 library with SQLite 3.54.1 for both CPUs, x64 and ARM64, each set to load only in the Editor on its own CPU. With the owner's go-ahead, both official builds were downloaded from sqlite.org and matched the page's sizes and SHA3-256 hashes. They are kept in `_downloads/sqlite-3.54.1` in the owner's project folder, with a README.

**Why.** The alternatives were to keep the 2010 library and add only ARM64 (two versions side by side, one of them 16 years old), or to ship only x64 for now (which would reverse choice B). SQLite's C interface, which CoreUtils' wrapper calls by name, is still present in current builds, and SQLite is in the public domain.

**Status.** Standing. It refines choice B (same layout, current versions), so choice B's entry stays.


## 2026-12-04: Native ARM64 editor tests move to this weekend

The owner changed the timing of #88 (test every feature in the native Windows ARM64 Unity editor): it was set for after the owner's final assignments, a few weeks from 2026-12-03, and is now this weekend, 2026-12-05 and 2026-12-06. The owner has another machine at home for work outside this project, so this ARM64 PC can have its Unity install changed. Everything else in #88 stands, including confirming from Unity's documentation whether the x64 Hub and editor must be uninstalled first. Recorded on #88.

## 2026-12-04: ARM64 tests start from a clean Unity install

For #88, the owner will uninstall the x64 Unity Hub and editor before installing the ARM64 ones, whether or not Unity requires it, so the test starts from a clean point on an architecture CoreUtils never supported. This settles the open question in #88 of whether the uninstall is needed (Unity's documentation did not say). Recorded on #88.

## 2026-12-05: Toolbox settings keep both sections, now explained (revisits Foundation choice D)

The owner asked why the Toolbox settings page has a Shared section (#107). Choice D (2026-11-27) kept CoreUtils' two scopes without saying what they meant, and the two shared files had never been committed here, so nothing was actually shared. The owner chose option A: keep "Shared" (saved in `ProjectSettings/`, travels through git to a team or to the owner's second machine) and "This machine only" (saved in the per-user preferences folder). Each heading gets a line saying where it is saved, and `ProjectSettings/ToolboxAssetUsages.asset` and `ProjectSettings/ToolboxAssetResaver.asset` are committed with their default values. Rejected: B (everything per machine) and C (everything shared, which would push the title switches onto everyone).

## 2026-12-05: Keep the Asset Resaver; Perforce and other version control come back after release 1.0 (revisits the #61 drop)

The owner asked why the Asset Resaver exists when Unity has Assets > Reimport All. Reimport All rebuilds the Library cache and leaves the files in `Assets` untouched; the Resaver loads and saves every asset so the files are rewritten in the current format (after a Unity upgrade or a script field change), giving one reviewable commit. Unity has no menu item for that: the owner's editor lists only `Assets/Reimport`, `Assets/Reimport All` and `Tools/Toolbox/Resave Assets...`. The owner chose to keep the Resaver.

The owner also judged that dropping CoreUtils' Perforce bulk mode in #61 was a mistake for a shared package, since many teams use Perforce or other systems. #108 brings it back and adds other version control support, in milestone "After Release 1.0".

## 2026-12-05: Settings section explanations go in the wiki, not on the page (revises the option A entry above)

Seeing the explanation lines on the Toolbox settings page, the owner found them awkward. The "Shared" and "This machine only" headings stay as they were, and the explanations live in the project wiki's Editor Tools page, section "Toolbox Settings". The rest of option A stands: both sections stay, and the two shared settings files are committed (PR #109).

## 2026-12-07: The title changer keeps Unity's "Administrator:" prefix, behind its own switch

Found on the x64 school VM in #88 part 2: Unity runs elevated there and puts "Administrator: " in front of its title, and turning "Include Graphics API" off removed that prefix too, because the tag is hidden by rewriting the whole window title. The owner decided to keep the prefix and give it a switch of its own, "Include Administrator", on by default. Issue #122; built after the part 2 pass with the other findings.

## 2026-12-11: Release 1.0 includes publishing on OpenUPM

Asked how close the project is to a 1.0 release, the owner was shown a proposed list (roadmap milestone 7): installing works from the README (pull request #130), the seven open findings from #88's checks are fixed, #65's clean-project re-run passes, both packages move to 1.0.0 with a `v1.0.0` tag and GitHub release, and #12 closes. The proposal left OpenUPM out. The owner kept the list and added OpenUPM: both packages are published there from the `v1.0.0` tag, and the README's OpenUPM option gets its exact steps.

Status: current. Source: the owner's answer in chat, 2026-12-11.

## 2026-12-11: The tests move out of the released packages

The owner asked for the release to ship without the tests. Of two ways offered, the owner chose moving them (suggested): both packages' `Tests` folders move into `Packages/com.toolbox.tests`, a third package that lives only in this repository and is never published. Every install route (Git URL, OpenUPM, folder copy) then gets no tests, with no release-time step. The other way, keeping the tests in the packages and stripping them when making the release tag, was turned down. The assembly names are unchanged, so the packages' `InternalsVisibleTo` grants still apply. Done in pull request #130, which also drops the Test Framework guard added earlier the same day, since the tests no longer ship.

Status: current. Source: the owner's answer in chat, 2026-12-11.

## 2026-12-12: #135 is part of Release 1.0

The owner added #135 (the Asset Resaver saves an open scene after the user chose Don't Save in Unity's prompt) to the Release 1.0 list. It was found while building #119 and parked in pull request #132; 1.0 now waits for it as for the other findings.

## 2026-12-12: Asset Usages, the longer list gives way first

Issue #106 said that when the Asset Usages window is too narrow for both lists, both shrink in proportion to their needs. In the manual check of pull request #134 the owner saw the short "Referenced by" list cut along with the long "Referencing" list and chose instead: the list with the longer names shrinks first and the other keeps its full width; once both are the same width, they shrink together. This applies to whichever side is longer, not always the right. Pull request #134 changes the rule before it merges.

## 2026-12-12: #65's full re-run dropped from Release 1.0

The owner closed #65 ("close #65, I've been doing manual checks for the past two weeks"). This reverses the 2026-12-11 release list, which had #65 as item 3. The owner ran every pull request's manual check over the past two weeks, so a separate start-to-finish re-run is not needed. Not done as a result: the shortcut table checked in a clean project with only the two Toolbox packages, and the round 2 items listed as unverified in ProjectState.md. A shortcut clash found later gets its own issue. #65 was closed as not planned, with a comment saying so.
