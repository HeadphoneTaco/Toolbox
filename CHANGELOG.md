# Changelog

What changed in this repo, newest first. One line per change: plain words first, exact detail after.
Built from `master`'s history on 2026-11-30; pull request numbers are GitHub's.

## Unreleased

- Makes the Force Cursor Lock start test editor-only so player test runs pass (#90 for #89, `b7121077`). Round 3's x64 VM check passed.
- Adds the TextMesh Pro essential resources to the project, so fresh copies need no import (#92 for #91, `7595d1b1`).
- Notes: the TextMesh Pro essentials are in review as pull request #92 (#91); the editor-only cursor test fix as #90 (#89).
- Adds Asset Usages and its reference database on SQLite 3.54.1 for x64 and ARM64 (#87 for #31, `0656054c`). Round 3 complete.
- Fixes Auto Fill's search button being clipped in a narrow Inspector (on the #31 branch, `35ce3ff1`, for pull request #87).
- Notes: #31 is built and in review as pull request #87.
- Adds the editor title changer on Unity's own title hook, showing the git branch (#85 for #39, `bc559441`).
- Notes: #39 is built and in review as pull request #85.
- Adds the motion and visual effect components and the Look At Target inspector (#84 for #27, `f34966eb`).
- Adds the state machine and its inspectors (#83 for #26, `2593da6c`).
- Notes: #26 and #27 are built and in review as pull requests #83 and #84.
- Adds the input components on the new Input System: key bindings, key-press and input events, Escape Quit, mouse-down events (#82 for #24, `99817239`).
- Adds the event and variable listener components (#81 for #23, `6a3495f0`).
- Notes: #23 and #24 are built and in review as pull requests #81 and #82.
- Adds the documentation tiers 1 to 4 and this changelog on the notes branch.
- Adds the UI bindings: button, toggle, slider, dropdown, value text, anti-aliasing option, canvas-group and text fades, aspect-ratio lock (#80 for #25, `4289a31f`).
- Adds the object lifecycle and scene components, including Force Cursor Lock that follows the real cursor lock (#79 for #28, `efb8f600`).
- Adds Asset Buckets and the bucket watcher (#78 for #20, `5d5463ef`).
- Adds the Create C# Editor Script menu under Assets > Create (#77 for #43, `5da4d19c`).
- Adds the Find Missing Scripts window (#76 for #34, `8d3aa06f`).
- Renames the CoreUtils string helpers that clashed with .NET's own methods (#75 for #46, `d74c2427`).
- Adds Delete Empty Folders (#63 for #42, `4bb6cf76`).
- Adds Copy and Paste Lighting Settings under Tools > Toolbox (#62 for #41, `00d6a94b`).
- Adds the Asset Resaver, with settings on Project Settings > Toolbox (#61 for #40, `b5a996a4`).
- Adds the scene editing commands; Group and Ungroup moved to new shortcuts (#60 for #37, `cf7e4926`).
- Adds the Instant Screenshot window, default size 2560x1440 (#59 for #38, `8789f3e0`).
- Adds Replace and Append Prefab Instance (#58 for #36, `8d75ffbf`).
- Adds the Object Bookmarks window (#57 for #35, `3209ad3f`).
- Adds the Transcribe Components wizard (#56 for #33, `b8888e53`).
- Adds Asset Dragnet (#55 for #32, `063e1821`).
- Adds the animator helpers (#54 for #29, `77c1dc41`).
- Adds the rest of the searchable popup (#53 for #18, `18d46026`).
- Adds converting game variable values to and from text (#52 for #14, `a9227613`).
- Adds the import events and the unbatched change event to the asset change hub (#51 for #13, `93e7d178`).
- Adds the inspector attributes and editor base helpers (#50 for #16, `8b7ceb31`).
- Adds Singleton and the app lifecycle tracker (#49 for #19, `0593dda0`).
- Makes the reset-on-Play test editor-only so player test runs pass (#48 for #47, `7f2647c2`).
- Adds the utility and extension libraries (#45 for #15, `4a825145`).
- Adds the progress bars (#44 for #17, `944c504c`).
- Adds game events and game variables (#11 for #4, `bdb34506`).
- Adds the asset change hub (#10 for #3, `0955d7f6`).
- Adds the async wait helpers that replace Delay (#9 for #6, `9e85dc77`).
- Adds the shared editor helpers (#8 for #5, `0607bad2`).
- Adds the Core and Tools package skeletons (#7 for #2, `50aa94c7`).
- Adds the project README with credits and licence (`06531877`, `b8e24c09`).
- Starts tracking the daily notes folder on master (`f6043709`).
- Creates the Unity project and `.gitignore` (`683fd2ff`, `7a180367`).
