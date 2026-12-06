## What happens

The project wiki (HeadphoneTaco/Toolbox, wiki pages Editor Tools and Runtime Systems) has 17 tool entries: 13 on Editor Tools and 4 on Runtime Systems. Most entries give a menu path and one sentence. They don't say when you would reach for the tool, or how to use it from start to finish. For example, Replace Prefab Instance says only that it "quickly replace[s] game objects with a replacement prefab" plus a note about selection. It doesn't say what happens to children, sibling order or scale, or how to undo it. The owner asked for use cases and instructions in every entry.

While reading the pages against master, some menu paths turned out to be out of date:

- Editor Tools says `Asset Dragnet Window`, `Object Bookmarks Window` and `Transcribe Components Window`. master's menus are **Tools > Toolbox > Asset Dragnet**, **Object Bookmarks** and **Transcribe Components**.
- Runtime Systems says `Create Menu > Toolbox > Buckets > ...` and `Game Events > ...`. master's create menus are **Toolbox/Bucket/...** and **Toolbox/Game Event/...**.

## Where

The wiki repository `HeadphoneTaco/Toolbox.wiki`:

- `Editor-Tools.md`: Asset Dragnet, Asset Usages, AutoFill Attributes, Create Editor Script, Delete Empty Folders, Find Missing Scripts, Group/Ungroup Selected, Instant Screenshot, Object Bookmark Window, Replace Prefab Instance, Toolbox Settings, Transcribe Components Wizard, Zero Selected.
- `Runtime-Systems.md`: Asset Buckets, GameEvents and GameVariables, Singleton, StateMachine.

## Change

Give every entry the same four parts, under the existing heading and menu line:

- **Use it when:** two or three real situations where the tool helps. For example, for Transcribe Components: "you set up colliders and scripts on one character's .fbx hierarchy and want the same setup on a second character with the same bone names".
- **How to use it:** numbered steps from opening the tool to the result, naming the exact menu items, fields and buttons as master shows them.
- **What you'll see:** the result, and any Console line it writes, quoted exactly as master's code writes it.
- **Limits:** known limits and what Undo covers, for example "scene bookmarks are stored as paths, so renaming a parent greys the row out".

Also:

- Correct every menu path to match master, checked against the `MenuItem`, `CreateAssetMenu` and `AddComponentMenu` attributes in `Packages/`.
- Fix the spelling slips met on the way ("serialzed", "conveniant").
- Every step is checked against master's code, not CoreUtils. Where the behaviour came from a manual check in #88, the entry can say so.

## Not in this issue

Some rebuilt tools have no wiki entry yet, for example Asset Resaver, Copy and Paste Lighting Settings and the editor title changer. Adding entries for them is a separate piece of work and needs its own issue if wanted.

## Done when

- All 17 entries have the four parts, and every menu path matches master.
- The owner reads both pages and confirms each entry tells them when and how to use the tool.
- The change is committed in the wiki repository. The owner pushes it, because the wiki has no pull requests and the house rules refuse a direct push to its master branch.

## Depends on

Nothing. If #113 (the Transcribe Components window's readability) or #114 (the scene name on Object Bookmarks rows) is merged first, those entries describe the new behaviour.

## Depended on by

Nothing.

Opened by Edens Agent
