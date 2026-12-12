# Toolbox

A collection of tools and systems that streamline the use of Unity.

Toolbox is a Unity 6 rebuild of [CoreUtils](https://github.com/fantabulous-tech/coreutils). It comes as two packages:

| Package | Name | What it holds |
|---|---|---|
| Toolbox Core | `com.toolbox.core` | Runtime systems and components: game events and variables, asset buckets, singletons, waits, input, UI bindings, motion, state machine, saving, and their editor support. |
| Toolbox Tools | `com.toolbox.tools` | Editor windows and commands under **Tools > Toolbox**: Asset Usages, Asset Dragnet, Asset Resaver, Object Bookmarks, Instant Screenshot, Replace Prefab Instance, scene editing commands and more. It needs Toolbox Core. |

## Requirements

- **Unity 6000.3 (Unity 6.3) or newer.** Toolbox is developed and tested on 6000.3.15f1, in the Windows x64 and Windows ARM64 editors.
- **Git 2.14.0 or newer**, installed and on your `PATH`, for the first two install options below. Unity uses it to download the packages. Check with `git --version` in a terminal; if it is missing, get it from [git-scm.com](https://git-scm.com/downloads) and restart Unity and Unity Hub afterwards.
- Toolbox Core brings in two Unity packages by itself: **Input System** (`com.unity.inputsystem`) and **Unity UI** (`com.unity.ugui`, which includes TextMesh Pro).
- **Asset Usages** (in Toolbox Tools) stores its data with SQLite, and ships SQLite only for Windows x64 and Windows ARM64. It has not been tried in the macOS or Linux editors.

## Installation

Install **Toolbox Core first, then Toolbox Tools.** Toolbox Tools depends on Toolbox Core, and Unity can only find Toolbox Core if your project already lists it.

### Option 1: Package Manager window (needs Git)

1. In Unity, open the Package Manager: **Window > Package Management > Package Manager**.
2. Open the **+** (Add) menu in the Package Manager's toolbar and choose **Install package from git URL**. A text box and an **Install** button appear.
3. Paste this URL and click **Install**:

   ```text
   https://github.com/HeadphoneTaco/Toolbox.git?path=Packages/com.toolbox.core
   ```

4. Wait for Unity to finish importing and compiling. Toolbox Core appears in the package list with a **git** label.
5. Open the **+** menu again, choose **Install package from git URL**, paste this URL and click **Install**:

   ```text
   https://github.com/HeadphoneTaco/Toolbox.git?path=Packages/com.toolbox.tools
   ```

6. When Unity has compiled, the menu bar has a **Tools > Toolbox** menu.

### Option 2: Edit `manifest.json` (needs Git)

1. Close Unity.
2. Open `Packages/manifest.json` in your project folder (the folder that holds `Assets`, `Packages` and `ProjectSettings`) in a text editor.
3. Add these two lines at the top of the `"dependencies"` list, so it starts like this:

   ```json
   {
     "dependencies": {
       "com.toolbox.core": "https://github.com/HeadphoneTaco/Toolbox.git?path=Packages/com.toolbox.core",
       "com.toolbox.tools": "https://github.com/HeadphoneTaco/Toolbox.git?path=Packages/com.toolbox.tools",
   ```

   Keep every line that was already there below them.
4. Save the file and open the project in Unity. Unity downloads both packages, then the Input System and Unity UI, and compiles them.

### Option 3: Copy the package folders (no Git needed)

1. Download this repository: on its GitHub page, click **Code > Download ZIP**, then unzip it.
2. Copy the two folders `Packages/com.toolbox.core` and `Packages/com.toolbox.tools` from the unzipped folder into your own project's `Packages` folder.
3. Open the project in Unity. Unity treats the copied folders as packages of your project and still installs the Input System and Unity UI for them.

Copied packages do not update themselves; to update, replace the two folders with newer copies.

### OpenUPM

Toolbox is not published on [OpenUPM](https://openupm.com) yet.

### Choosing a version

The URLs above follow the newest commit on `master`. Unity records the exact commit in `Packages/packages-lock.json`, so your project keeps that version until you update it: select the package in the Package Manager and click **Update**, or install from the same URL again. Each release has a Git tag; the first is `v1.0.0`. To stay on a release, add `#` and the tag to the end of both URLs. Install Toolbox Core first, then Toolbox Tools, as in the options above.

In the Package Manager's **Install package from git URL** box, use these two URLs, one after the other:

```text
https://github.com/HeadphoneTaco/Toolbox.git?path=Packages/com.toolbox.core#v1.0.0
```

```text
https://github.com/HeadphoneTaco/Toolbox.git?path=Packages/com.toolbox.tools#v1.0.0
```

In `manifest.json`, the two lines become:

```json
"com.toolbox.core": "https://github.com/HeadphoneTaco/Toolbox.git?path=Packages/com.toolbox.core#v1.0.0",
"com.toolbox.tools": "https://github.com/HeadphoneTaco/Toolbox.git?path=Packages/com.toolbox.tools#v1.0.0",
```

### After installing: turn on the Input System

Toolbox's input components read input through the Input System package. If the project was made from a template without it, Unity still uses the old input handling. Open **Edit > Project Settings > Player > Other Settings**, set **Active Input Handling** to **Input System Package (New)** or **Both**, and let Unity restart.

### Removing Toolbox

In the Package Manager, select **Toolbox Tools** and click **Remove**, then do the same for **Toolbox Core**. With Option 3, delete the two copied folders instead.

## Toolbox Documentation

The [wiki](https://github.com/HeadphoneTaco/Toolbox/wiki) describes every tool and system: [Editor Tools](https://github.com/HeadphoneTaco/Toolbox/wiki/Editor-Tools) and [Runtime Systems](https://github.com/HeadphoneTaco/Toolbox/wiki/Runtime-Systems). What changed and when is in [CHANGELOG.md](CHANGELOG.md).

## Tests

The EditMode and PlayMode tests live in `Packages/com.toolbox.tests` in this repository, not in the two packages, so installing Toolbox never brings them in. Open this repository as a Unity project and use **Window > General > Test Runner** to run them.

## Credits

[Coreutils](https://github.com/fantabulous-tech/coreutils) Rebuilding this from the ground up, updating the tools to work with Unity 6000.3
[HouseRules](https://github.com/Ajw2003/AjsClaudeCodeTools) Using this plugin for documentation and subagent auditing

## License

MIT License

Copyright (c) 2026 Taco Technologies

Permission is hereby granted, free of charge, to any person obtaining a copy of this software and associated documentation files (the "Software"), to deal in the Software without restriction, including without limitation the rights to use, copy, modify, merge, publish, distribute, sublicense, and/or sell copies of the Software, and to permit persons to whom the Software is furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY, FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM, OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE SOFTWARE.
