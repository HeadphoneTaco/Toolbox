## What happens

The Asset Resaver manual check (pull request #61, re-run in part 1b of #88) makes its test files with a helper script. Every file it makes is the same kind of asset: 403 materials (`One`, `Two`, `Inner/Three` and `Many000` to `Many399`), all using Unity's `Hidden/InternalErrorShader`. That shader draws everything solid magenta, and the owner noticed it in the material previews.

Because every file is the same kind, most of the Asset Resaver goes untested by hand:

- **Skipped extensions** (`.unity, .cs, .dll, .shader, .cginc` by default) is only tested by adding `.mat` in step 7. No file the check makes has a default skipped extension.
- **"without loadable assets"** (a file Unity loads nothing from, counted in `ResaveRunner.cs` lines 76 to 80) is always 0.
- **"shown in the Inspector first"** (an asset whose type has a custom Inspector and is not in **Ignored namespaces**, `InspectorNeeds.cs` line 64) is checked only with materials. A type with no custom Inspector, and a type in an ignored namespace, are never tried.
- **Files holding more than one asset,** such as a prefab with children or an asset with sub-assets, are never resaved.

The owner wants the generated test assets to be varied, so the check covers more of what the tool does.

## Where

- The helper script `ResaverCheckMaker.cs` in pull request #61's Manual checks. It is placed by hand at `Assets/ManualChecks/Editor/` and is not part of any package.
- The builder rules in `docs/plans/round3-builder-rules.md` on the `AjsAgent/foundation-plan` branch, which say how manual checks and their helper scripts are written.

## Change

1. Rewrite the Asset Resaver check's helper so it makes a mixed set of files in `Assets/ManualChecks/ResaverSample`. Keep the 400 `Many` files so the progress bar and **Cancel** still have time to show, and add at least one of each of these:
   - Materials on a real shader (URP Lit), so the previews look normal. Use the error shader only where a broken material is the point.
   - A prefab with child objects and components.
   - A ScriptableObject whose type has a custom Inspector, in the check's own namespace, so it counts as "shown in the Inspector first".
   - A ScriptableObject with no custom Inspector, which shouldn't count.
   - An asset whose type is in an ignored namespace, such as an `AnimationClip` or a `PhysicsMaterial`.
   - A file with sub-assets, such as a material plus a mesh saved into one `.asset` file.
   - Files with the default skipped extensions: a scene (`.unity`), a script (`.cs`) and a shader (`.shader`). These must be left out of the counts.
   - A file Unity loads nothing from, to make "without loadable assets" count 1. The builder finds which file type does this in Unity 6 and records it.
   - A texture (`.png`) and a text file (`.txt`).
   - A second level of folders, to show that folders are expanded.
2. Rewrite steps 4 to 7 of the check with the exact summary line for the new set: how many files, how many skipped and why, how many without loadable assets, and how many shown in the Inspector. Measure these by running the helper and the tool in an editor; don't work them out by hand.
3. Add a rule to the builder rules: a check helper that generates test assets makes a varied set covering each branch of the tool's logic (each skip rule, each counter, each kind of file). Each expected count goes in the steps.

## Done when

- The new helper makes every kind of file listed above. It compiles with 0 errors and 0 warnings, and a run in the editor gives the summary line written in the steps.
- In the rewritten check, every counter in the summary line is non-zero in at least one step, and the default skipped extensions are seen being skipped without changing the settings.
- The builder rules file has the new rule, committed on `AjsAgent/foundation-plan`.
- The owner runs the rewritten check and confirms it.

## Depends on

Nothing. It can be done when the Asset Resaver check is next run (part 2 of #88 on the x64 VM), or sooner.

## Depended on by

Nothing. It is one of the findings from #88's part 1b, alongside #111 to #117. It follows the same idea as #115 (visible test geometry in checks).

Opened by Edens Agent
