# Handoff: AjsAgent/parity-38-screenshot

## What the work is for
CoreUtils parity (parent #12): bring every remaining CoreUtils feature back in the two Unity 6 packages, com.toolbox.core and com.toolbox.tools, working as it did, with its known bugs fixed. This branch is pull request #59 for #38, the Instant High-Res Screenshot window.

## Where it stands
The owner switched the main folder to AjsAgent/parity-38-screenshot (head c0f3e59) to run #59's manual check; `Assets/ShotCheck` already exists there, so the check has started. #58 is merged (8d75ffb) and #36 is closed. At the owner's request every pull request's manual checks now use numbered titles with lettered a, b, c sub-steps (#8, #11 and #49 to #63), and the "Generated with Claude Code" footer is gone from every pull request (a scan of all 23 finds none). The rewrites were checked by script: no backticked or bold value from the old steps is missing. #59's builder runs: EditMode 364/365 twice, PlayMode 63/63 twice. Step 6b was wrong: the Inspector shows the imported texture (512x256) because Unity's default Non-Power of 2 setting (ToNearest) rescales it; the PNG headers of the owner's two files read 600x300. Step 6 now explains this and adds 6c (set Non-Power of 2 to None under Advanced, Apply, expect 600x300). Not a tool bug. Step 8 found a real bug: the transparent PNG is RGBA but all 180000 pixels have alpha 255, so Unity imports it without alpha (no A button). Cause, measured with a script-eval probe in the owner's editor (64x32 renders, settings restored): URP post-processing on the camera removes alpha (HDR on or off: 0 of 2048 transparent); with post-processing off, 1985 of 2048 are transparent and the cube stays solid. CoreUtils had the same weakness (it relied on the built-in pipeline). The owner chose fix 1 (2026-11-28): turn URP post-processing off for the transparent shot only, through reflection on the camera's URP data, and restore it afterwards. Code edits on this branch are locked by the design-loop hook until the owner types "Continue from: AjsAgent/parity-36-replace-prefab"; nothing is edited yet.

## The next step
Support the owner through #59's steps 1 to 12. After the merge: close #38 with the "AjsAgent completed this" label and an evidence comment, and the owner switches back to master. Then #60 to #63, and #46 once the owner picks an option.

## What is unverified
- #59 has not yet been run by hand in an open editor beyond the owner's current check.
- The rewritten manual checks were compared by script and spot-read for #8 and #11; #49 to #57 were not read line by line by me.

## The issue numbers
Parity parent #12. This branch: #38 via pull request #59. In review: #37 (#60), #40 (#61), #41 (#62), #42 (#63). Waiting on the owner: #46. Closed this session: #36.
