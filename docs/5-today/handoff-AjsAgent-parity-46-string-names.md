# Handoff: AjsAgent/parity-46-string-names

## What the work is for
CoreUtils parity (parent #12): bring every remaining CoreUtils feature back in the two Unity 6 packages, com.toolbox.core and com.toolbox.tools, working as it did, with its known bugs fixed. This branch is pull request #75 for #46: three CoreUtils string helpers clashed with .NET's built-in string methods, so calls like text.Split(",") quietly ran the built-in method.

## Where it stands
Built and open for the owner's check. The owner chose option 1 (Decisions.md, 2026-11-28): the helpers are renamed SplitNonEmpty, ContainsSafe and ReplaceAll, and Split, Contains and Replace stay as [Obsolete] forwards. A builder made commit 640e848 (only StringUtils.cs and StringUtilsTests.cs change; no Toolbox caller used the old helpers). I checked its four result files: EditMode 471/472 twice, PlayMode 63/63 twice, and the four new tests passed. I pushed the branch and opened #75 with lettered manual steps and a check script (Assets/ManualChecks/Editor/Pr46Check.cs), which I compiled twice in the builder's worktree (15/15 string tests passed with it in place; the second time with #nullable enable added). #46 is labelled needs review. The builder's worktree, .claude/worktrees/agent-a9d1ca8171e476b0d, still holds the branch; the copies of the check script are in _to_delete/pr46-script.

## The next step
The owner checks #75 after #63 (or in either order; they do not touch the same files). Before the owner switches to this branch, release it from the builder's worktree (git switch --detach there) or remove that worktree with the owner's approval. After the merge: close #46 with the label and an evidence comment. Then the owner's x64 VM check ends round 2.

## What is unverified
- The exact Console text of the obsolete warning in step 3b (the message text is from the code; Unity's prefix around it was not seen).
- The step 2 Console lines were not seen in an open editor; they follow from the tests and .NET's documented Split behaviour.

## The issue numbers
Parity parent #12. This branch: #46 via pull request #75. Also in review: #42 (#63). Follow-ups: #64 to #74.
