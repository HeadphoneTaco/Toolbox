## What happens

In the Transcribe Components window (**Tools > Toolbox > Transcribe Components**), the list of objects and components is hard to read. This came up during the ARM64 re-run of pull request #56's manual check (part 1b of #88), step 2. The test scene there has `SourceRoot` with children `Arm`, `Hand` and `Tail`, and `TargetRoot` with children `hand` and an inactive `Arm`. The owner found these problems:

- **A component row shows its object's name, not the component's type.** Each ticked row is the `TranscribeCheck` component, but it reads "SourceRoot", "Arm" or "Tail", the same text as the object row above it. Nothing on the screen says "TranscribeCheck".
- **There are no column headings.** The top row reads "SourceRoot   TargetRoot", so it is not clear which column is the source and which is the target.
- **The columns don't line up.** The target names, the `->` buttons and "(will be added)" start at different places on object rows and on component rows, because each row is indented by its depth and the labels follow on from there.
- **Object rows and component rows look alike.** Both are plain text at nearly the same indent, so the tree is hard to follow.
- **It isn't clear what "(will be added)" and `->` do.** On `Tail` the `->` button stands alone with no text. On component rows, "(will be added)" doesn't say what will be added or where.

## Where

`Packages/com.toolbox.tools/Editor/Transcribe/TranscribeComponentsWindow.cs`:

- `AddNodeRows` (lines 115 to 147) builds the object rows: the source name, then either a `->` button or the target name.
- `AddComponentRow` (lines 149 to 159) builds the component rows: tick box, source label, `->`, then the target label or "(will be added)".
- `CreateObjectLabel` (lines 170 to 177) labels every row with `o.name`. For a component, that is the name of its GameObject.
- `CreateRow` (lines 161 to 168) indents the whole row by `depth * IndentWidth`, so the target column moves with depth.

## Change

- Label each component row with the component's type, for example "TranscribeCheck", with its icon if Unity has one.
- Add a heading row with **Source** and **Target** above the list.
- Indent only the source column, and give the target column a fixed start, so every target name, `->` button and "(will be added)" lines up.
- Make object rows stand out from component rows, for example bold names or a foldout per object.
- Explain the buttons. The `->` button gets a tooltip on every row: "Copy this component to the target" on component rows, and "Create this object under the target" on object rows. Replace "(will be added)" with "(added on transcribe)", with a tooltip naming the target object.
- Add tooltips to the fields of the manual check's example script, `TranscribeCheck` (in pull request #56's Manual checks, placed at `Assets/ManualChecks/TranscribeCheck.cs`). It doesn't ship in a package, so the updated script goes into this issue's pull request as its manual check script. Use `[Tooltip]` on each field:
  - **Score:** "A plain number. After transcribing, the target's copy has the same value."
  - **Friend:** "A GameObject inside the source hierarchy. After transcribing, the target's copy points at the matching object in the target hierarchy."
  - **Friend Transform:** "A Transform inside the source hierarchy. After transcribing, the target's copy points at the matching Transform in the target hierarchy."
  - **Outside:** "A GameObject outside the source hierarchy. After transcribing, the target's copy still points at this same object."
- Keep the behaviour as it is: the pairing, the tick boxes, Create Missing Objects, Transcribe All, undo and the click-to-ping rows.

## Done when

- With the test scene above, every component row reads "TranscribeCheck", a Source/Target heading row is shown, and the target column starts at the same place on every row.
- Every `->` button has a tooltip.
- In the Inspector, hovering over Score, Friend, Friend Transform and Outside on `TranscribeCheck` shows the tooltips above.
- EditMode tests check that a component row's label is the component type name and that the heading row exists.
- EditMode and PlayMode pass twice.
- The owner reruns steps 2 to 7 of pull request #56's manual check in the window and confirms it reads clearly.

## Depends on

Nothing.

## Depended on by

Nothing. It is one of the findings from #88's part 1b, like #105, #106, #111 and #112. Build it after the part 1b pass, as with those.

Opened by Edens Agent
