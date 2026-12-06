## What happens

In the Asset Dragnet window (**Tools > Toolbox > Asset Dragnet**), each rule shows three text fields straight after each other with the same look and no gap: **Name**, **Find Regex** and **Replace Regex**. During the ARM64 re-run of pull request #55's manual check (part 1b of #88), the owner typed the Find pattern into **Name**, because Name reads as the first of the pattern fields.

## Where

`Packages/com.toolbox.tools/Editor/AssetDragnet/DragnetWindow.cs`, lines 522 to 524, in `RuleView`: the three fields are added to the rule's foldout one after another, below the row of rule buttons.

## Change

Separate the rule's name from its patterns:

- Leave **Name** where it is, directly under the rule buttons.
- Add a visible break after it: a gap of about 8 pixels and a thin divider line.
- Put **Find Regex**, **Replace Regex** and **Only Search Changes** together below the break, so they read as one group.

## Done when

- In a rule, a gap and a divider line sit between **Name** and **Find Regex**, and Find, Replace and Only Search Changes sit together below them.
- An EditMode test finds the divider element between the `rule-name-N` and `rule-find-N` fields.
- EditMode and PlayMode pass twice.
- The owner confirms in the window that the name no longer reads as a pattern field.

## Depends on

Nothing. It touches the same file as #111 (the cut-off Refresh button), so the two can be built in one pull request.

## Depended on by

Nothing. It is one of the findings from #88's part 1b, like #105, #106 and #111.

Opened by Edens Agent
