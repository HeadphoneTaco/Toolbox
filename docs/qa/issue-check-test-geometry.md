## What happens

Several manual checks ask the owner to make empty GameObjects, move or rotate or scale them with a tool, and then read the numbers in the Inspector. An empty GameObject has nothing to see in the Scene view. So the owner can't see whether an object moved, turned or grew. The only way to tell is to compare the Transform values one by one. The owner raised this during the ARM64 re-run of pull request #58's manual check (part 1b of #88). Step 1 of that check builds `Holder`, `A`, `B`, `C` and `Marker` as empty GameObjects with chosen Position, Rotation and Scale values.

## Where

The manual checks still to run in part 1b whose steps set or check Position, Rotation or Scale:

- #58 Replace and Append Prefab Instance: `Holder`, `A`, `B`, `C` and the `Marker` prefab are all empty GameObjects.
- #60 Scene editing commands: grouping, sorting and the transform commands.
- #79 Object lifecycle and scene components.
- #84 Motion and visual effect components: this check already builds a cube target and a quad, but `MotionLooker` is an empty GameObject.

New checks are written from the builder rules in `docs/plans/round3-builder-rules.md` on the `AjsAgent/foundation-plan` branch. Those rules say nothing about visible test objects yet.

## Change

- In any check that changes or reads Position, Rotation or Scale, build each test object from visible geometry, not an empty GameObject.
- Use a shape that shows its direction, so a rotation can be seen: a cube with a smaller cube attached to its front (+Z) face as a "nose". Use Unity's built-in cube, with no new materials or assets.
- Give objects that should end up looking different clearly different starting values, so the Scene view shows the change at a glance. For #58, that means `Marker` uses a different shape from `A` and `B`, for example a sphere with a nose, so a replaced object is obvious.
- Build the objects with a helper menu under **Tools > Manual Checks**, as was done for #56. The helper is not recorded in Undo, and it frames the objects in the Scene view.
- Keep the Inspector values in the steps, because they stay the exact check. The geometry is there so the change can also be seen.
- Add a rule to `docs/plans/round3-builder-rules.md`: a manual check that changes or reads a Transform builds visible test geometry with a nose, using a helper menu.

## Done when

- The remaining part 1b checks listed above (#58, #60, #79 and #84) are handed to the owner with a helper that builds visible geometry, and the owner confirms they can see each move, turn and change of scale in the Scene view.
- The builder rules file has the new rule, committed on `AjsAgent/foundation-plan`.

## Depends on

Nothing.

## Depended on by

The part 1b checks #58, #60, #79 and #84, and the same checks if they are run again on the x64 VM in part 2 of #88.

Opened by Edens Agent
