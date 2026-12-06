## What happens

In the Asset Dragnet window (**Tools > Toolbox > Asset Dragnet**), the **Refresh** button at the top right is cut off when the window is docked and narrow: only "Refres" shows, with the rest outside the window. It was found during the ARM64 re-run of pull request #55's manual check (part 1b of #88), with no Dragnet config in the project.

## Why

`Packages/com.toolbox.tools/Editor/AssetDragnet/DragnetWindow.cs`, lines 117 to 145, puts two things in one row (`dragnet-toolbar`):

- the "No Dragnet configs in the project: using a temporary config that is not saved. ..." label, with `flexGrow = 1` and wrapping text, but its starting width is still the whole sentence;
- the **Refresh** button, which keeps Unity's default and is allowed to shrink.

When the row is narrower than the sentence, the label keeps its width and the button shrinks until its text no longer fits. The same row holds the **Configs** popup instead of the label once a config exists, which could squeeze the button the same way.

## Also cut off: a change's details

Found in the same check, at step 11: in **All Changes**, a change's detail lines run past the right edge of a narrow window. The conflict line `Conflict: 'DragnetManual/Old/hero_01.txt' already moves to 'DragnetManual/New/...` was cut off mid-path. The detail text is one label per change with Unity's default of no wrapping (`DragnetWindow.cs:414`). The per-rule **Changes** list (`DragnetWindow.cs:581`) and the **Files** list (`DragnetWindow.cs:319`) draw paths the same way.

## Fix

- **Toolbar:** let the label (and the popup) start from zero width and take only the space left over, and stop the button from shrinking: `flexBasis = 0` and `flexShrink = 1` on the label and the popup, `flexShrink = 0` on the button. The label then wraps onto more lines instead of pushing the button out.
- **Change details and path lists:** turn on wrapping (`whiteSpace = Normal`) for the labels at lines 319, 414 and 581, so text breaks at its spaces. A single path with no spaces can still be wider than the window, so those labels also get the full text as a tooltip.

## Done when

- A docked Asset Dragnet window shows the whole **Refresh** button at any width down to the narrowest the dock allows, both with and without a Dragnet config in the project.
- The "No Dragnet configs" note wraps onto more lines instead of overlapping or hiding the button.
- In a narrow window, a change's details (Source Path, the rule line and the Conflict line) wrap onto more lines instead of running past the edge, and hovering a path shows it in full.
- An EditMode test builds the window at a narrow width and checks that the Refresh button's width is at least its text's width.
- EditMode and PlayMode pass twice.

## Depends on

Nothing.

## Depended on by

Nothing. It is one of the findings from #88's part 1b, like #105 and #106.

Opened by Edens Agent
