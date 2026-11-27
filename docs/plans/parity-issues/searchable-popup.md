Part of #12

The parts of CoreUtils' searchable popup the foundation did not cover: searchable enum fields (`EnumPropertyField`), grouped tree menus, the optional "create new item" entry, and the popup window.

**Package:** Core (editor).

**CoreUtils source** (under `coreutils-COPY/Packages/CoreUtils/`):
- `Editor/SearchablePopup/SearchablePopup.cs`
- `Editor/SearchablePopup/SearchablePopupEditorWindow.cs`

**Notes:** The foundation replaced only the asset list with Unity's AdvancedDropdown (decision C).

## Depends on

- Nothing.

## Depended on by

- Editor tools that show searchable enum or tree menus

## Done when

It behaves like the CoreUtils original listed above, in the house code style (`_camelCase` fields, braces on their own line, UI Toolkit for new editor UI, the new Input System wherever input is read), with the bugs listed above fixed. Logic has automated tests, and the package's EditMode and PlayMode tests pass twice in Unity 6000.3.15f1. Anything only a person can check is listed as a manual check in the pull request.
