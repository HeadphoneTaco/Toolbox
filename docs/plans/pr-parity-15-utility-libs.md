Refs #15 (part of #12)

## What this adds

CoreUtils' shared helper libraries, rebuilt in `Toolbox.Core` with the same public names, in the house style:

- Collection, string, math, file, reflection and prime-number helpers (`CollectionUtils`, `StringUtils`, `MathUtils`, `FileUtils`, `ReflectionUtils`, `PrimeHelper`).
- Unity helpers and extensions (`UnityUtils`, `UnityExtensions`, `ExtensionUtils`, `TransformExtensions`, `PoseExtensions`) and object full-path names (`FullName`, `FullNameExtensions`).
- Colours: the 1,227-colour `Colors` table, identical in names and values to CoreUtils (checked field by field), and `ColorHSL`.
- `SerializableDictionary`, `RuntimeSet` (with `RuntimeItem` in its own file), `UnityEvents` and the typed UnityEvents for bool, float, int, string and GameObject.
- Two foundation files now use the shared helpers: `GameVariableFloat` (approximate compare) and `BaseGameEvent.Name` (empty-string check).

## Bugs fixed from CoreUtils

Each has a test.

1. `FullNameExtensions` treated a request for any one part (for example just the name) as a request for all parts, so `UnityUtils.GetPath` repeated parent names. It now needs every requested part.
2. `UnityUtils.Readopt` re-parented the wrong way round (`parent.SetParent(thing)`).
3. `StringUtils.ToUnderscored` and `ToKebab` dropped capital letters ("FooBar" became "foo_ar"); they now give "foo_bar".
4. `FileUtils.GetFilesByExtensions` produced a stray blank pattern from lists such as "*.txt, *.log".
5. `SerializableDictionary.Keys` and `Values` returned the wrong entries after a removal.
6. `UnityExtensions.SetParentRoot` made an object its own parent.
7. `UnityUtils.Camera` only ever tried `Camera.main`; its fallbacks now run in turn.
8. `UnityUtils.GetBounds` read a transform before checking it for null.

## Parity note (ledger K3)

Unity 6's .NET has built-in `string.Split`, `Contains` and `Replace` methods with the same signatures as some CoreUtils string helpers, and the built-in ones win when called as `"text".Split("x")`. The CoreUtils behaviour is still there when called by class name, for example `StringUtils.Split(text, "x")`, and code ported later will call them that way. Renaming them instead would be a separate issue.

## Evidence

Run in batch mode on a separate checkout with the `unity` command-line tool, Unity 6000.3.15f1:

- EditMode, first run: 9 failures, all real bugs in the new code; fixed before the next runs.
- EditMode, next two runs: `total="191" passed="190" failed="0" skipped="1"` both times. The skip is the dropdown real-window test from #5, which cannot open a window in batch mode.
- PlayMode, two runs: `total="32" passed="32" failed="0"` both times.
- No `error CS` lines in the Unity output.

## Not covered by tests

- `PlayOneShot` and `StopOneShot` (sound helpers) and some camera and child-type paths are only reached indirectly.
- Compile warnings could not be listed: the command-line runs left no editor log for that checkout.
