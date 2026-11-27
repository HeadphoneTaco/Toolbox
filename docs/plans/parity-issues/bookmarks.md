Part of #12

Bookmarks for assets (by ID) and scene objects (by hierarchy path) to select and open them quickly.

**Package:** Tools (editor).

**CoreUtils source** (under `coreutils-COPY/Packages/CoreUtils/`):
- `Editor/EditorTools/ObjectBookmarkWindow.cs`

**Notes:** Scene bookmarks break when a parent is renamed; keep the behaviour but note it, or improve it if cheap.

## Depends on

- #15 Rebuild the utility and extension libraries

## Depended on by

- Nothing yet.

## Done when

It behaves like the CoreUtils original listed above, in the house code style (`_camelCase` fields, braces on their own line, UI Toolkit for new editor UI, the new Input System wherever input is read), with the bugs listed above fixed. Logic has automated tests, and the package's EditMode and PlayMode tests pass twice in Unity 6000.3.15f1. Anything only a person can check is listed as a manual check in the pull request.
