## What happens

**Tools > Toolbox > Replace Prefab Instance** (Ctrl+Alt+R) drops the icon of each object it replaces. An icon here is the coloured label you pick from the cube button at the top left of the Inspector. Unity shows it in the Scene view next to the object.

This came up during the ARM64 re-run of pull request #58's manual check (part 1b of #88). The owner gave `A` a teal icon, `B` a yellow one, `C` a red one and each `Nose` its own colour. Then they replaced `A` and `B` with the `Marker` prefab. The two new `Marker` instances took the places of `A` and `B`, with no icon. The owner wants the icon kept.

## Where

`Packages/com.toolbox.tools/Editor/PrefabInstanceReplacer.cs`, in `Replace` (lines 105 to 128). Each new instance gets the original's parent, sibling position, local position, rotation and scale, but nothing else, before it is registered for Undo.

## Change

- When replacing, give each new instance the replaced object's icon, using `EditorGUIUtility.GetIconForObject` and `EditorGUIUtility.SetIconForObject` (public API in Unity 6). The instance then shows that icon as a prefab override.
- When the replaced object has no icon, leave the instance with the prefab's own icon, as now.
- Only the replaced object's own icon is copied. Its children are destroyed with it and the prefab brings its own children, so there is nothing to pair them with. The icons on the old `Nose` children are not carried over.
- Append Prefab Instance is unchanged: the original stays, with its icon, and the new instance keeps the prefab's icon. (Decided here because the owner asked about replacing. Say so if Append should copy the icon too.)
- The icon is part of the same undo step: Undo brings back the original object with its icon, and Redo gives the instance the icon again.

## Done when

- In #58's manual check, after replacing `A` and `B`, the two `Marker` instances show `A`'s and `B`'s icons in the Scene view.
- Replacing an object with no icon leaves the instance with the prefab's own icon.
- Undo and Redo of the replace each work in one step, with the icons right.
- EditMode tests cover an object with an icon, an object without one, and Undo.
- EditMode and PlayMode pass twice.
- The owner reruns #58's manual check step 3 with icons on `A` and `B`.

## Depends on

Nothing.

## Depended on by

Nothing. It is one of the findings from #88's part 1b, like #111 to #114. Build it after the part 1b pass, as with those.

Opened by Edens Agent
