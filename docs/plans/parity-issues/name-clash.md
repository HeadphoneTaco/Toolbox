Part of #12

Three CoreUtils string helpers have the same name and parameters as methods built into Unity 6's .NET (.NET Standard 2.1). CoreUtils targeted Unity 2019.4, where those built-in methods did not exist. Now, when code calls them on a string directly (`text.Split("x")`), the built-in method runs instead of the helper, and two of them behave differently.

**The clashes** (helpers in `Packages/com.toolbox.core/Runtime/Utils/StringUtils.cs`, added in #15):

- `Split(this string, string separator)`: CoreUtils removes empty entries, the built-in keeps them. `"a,,b".Split(",")` gives 2 parts in CoreUtils and 3 with the built-in.
- `Contains(this string, string search, StringComparison)`: CoreUtils returns `false` for a null text and `true` for an empty search; the built-in throws an error on a null text.
- `Replace(this string, string, string, StringComparison)`: the same result on normal input; they differ only on edge cases (an empty or null `oldValue`).

Not a clash: `CollectionUtils.Contains(this IList<string>, string, StringComparison)`, because no built-in list method has those parameters.

**Where it matters:** CoreUtils itself calls only `Contains(..., StringComparison.OrdinalIgnoreCase)`, twice, in `Editor/Utils/UnityEditorTitleChanger.cs` (lines 138 and 152), on values that are never null. Any project code that used these helpers through `text.X(...)` would quietly get the built-in behaviour.

**Current default** (parity ledger K3): keep CoreUtils' names, and call the helpers by class name (`StringUtils.Split(text, "x")`) in ported code.

**Options to decide in this issue:**

1. Rename the three helpers to names that cannot clash, for example `SplitNonEmpty`, `ContainsSafe` and `ReplaceAll`, and keep the old names as thin forwards marked `[Obsolete]` with a message pointing to the new names.
2. Keep the names and rely on calling them by class name (today's default), plus a note in each helper's documentation.
3. Remove the helpers whose behaviour matches the built-in method (`Replace`), and rename only the ones that differ (`Split`, `Contains`).

## Depends on

- #15 Rebuild the utility and extension libraries (pull request #45)

## Depended on by

- #39 Rebuild the editor title changer (calls `Contains` with a comparison)
- Any later issue that ports CoreUtils code calling these helpers

## Done when

The chosen option is recorded in the decisions log. No call in the Toolbox packages runs the built-in method where CoreUtils behaviour was intended (checked by a search of the packages). Tests show `Split` dropping empty entries and `Contains` returning `false` for a null text through whichever names are chosen. The package's EditMode and PlayMode tests pass twice in Unity 6000.3.15f1.
