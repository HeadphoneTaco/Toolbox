Bring every CoreUtils feature back in the Toolbox packages, working as it did in CoreUtils, with its known bugs fixed.

The Foundation plan (#1) rebuilt the core: package skeletons, the asset change hub, game events and variables, editor helpers and async waits. This issue covers everything else, one child issue per piece. A full inventory of the 199 CoreUtils C# files was checked on 2026-11-27: 172 are named in the child issues, and the other 27 were rebuilt or replaced in #1 (AutoFill, game events and variables, settings, the import logger, `MenuOrder`, `OnGameEventDoAction`, and the Delay system with its promise library, replaced by async waits).

## Decisions recorded with this issue

Taken as reversible defaults during the build stage (docs/qa/parity/ledger.md):

- K1: restore the five import events, the unbatched change event and variable value-to-text conversion; keep the unused `thisT` type parameter dropped.
- K2: same features under the `Toolbox.Core` / `Toolbox.Tools` names, not a drop-in CoreUtils replacement.
- Runtime systems and components go in the Core package; editor windows and commands go in the Tools package.

## Steps

One child issue per piece. The build plan (docs/plans/parity-build-plan.html on the plan branch) orders them into four rounds by their "Depends on" sections: #15 and #17 come first.

- [ ] #13 Restore the import events and the unbatched change event
- [ ] #14 Restore converting game variable values to and from text
- [ ] #15 Rebuild the utility and extension libraries
- [ ] #16 Rebuild the inspector attributes and editor base helpers
- [ ] #17 Rebuild the progress bars
- [ ] #18 Rebuild the rest of the searchable popup
- [ ] #19 Rebuild Singleton and the app lifecycle tracker
- [ ] #20 Rebuild Asset Buckets
- [ ] #21 Rebuild saving game variables
- [ ] #22 Rebuild the option stack and the variable initializer
- [ ] #23 Rebuild the event and variable listener components
- [ ] #24 Rebuild the input components on the new Input System
- [ ] #25 Rebuild the UI bindings
- [ ] #26 Rebuild the state machine
- [ ] #27 Rebuild the motion and visual effect components
- [ ] #28 Rebuild the object lifecycle and scene components
- [ ] #29 Rebuild the animator helpers
- [ ] #30 Rebuild a live view of running waits
- [ ] #31 Rebuild Asset Usages and its reference database
- [ ] #32 Rebuild Asset Dragnet
- [ ] #33 Rebuild the Transcribe Components wizard
- [ ] #34 Rebuild the Find Missing Scripts window
- [ ] #35 Rebuild the Object Bookmarks window
- [ ] #36 Rebuild Replace and Append Prefab Instance
- [ ] #37 Rebuild the scene editing commands
- [ ] #38 Rebuild the Instant Screenshot window
- [ ] #39 Rebuild the editor title changer
- [ ] #40 Rebuild the Asset Resaver
- [ ] #41 Rebuild Copy and Paste Lighting Settings
- [ ] #42 Rebuild Delete Empty Folders
- [ ] #43 Rebuild the Create C# Editor Script menu
- [ ] #46 Resolve name clashes between CoreUtils string helpers and .NET's built-in string methods
- [ ] #47 Make the reset-on-Play test editor-only so player test runs pass

## Depends on

#1 (Foundation), which is closed.

## Depended on by

Nothing yet.

## Done when

Every child issue is closed, both packages compile in Unity 6000.3.15f1 with no errors, and every EditMode and PlayMode test in both packages passes on a clean checkout of master, both on the ARM64 PC and on the owner's x64 Windows VM.
