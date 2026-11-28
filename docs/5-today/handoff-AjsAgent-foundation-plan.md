# Handoff: AjsAgent/foundation-plan

## What the work is for
Planning documents for the Toolbox packages: the Foundation plan (#1, done) and CoreUtils parity (#12), which brings back every remaining CoreUtils feature with its bugs fixed.

## Where it stands
Branch head af39f65, pushed. It holds the plan pages, PR copies, the parity issue texts and their generator scripts (docs/plans/parity-issues/), and the Foundation and Parity ledgers (docs/qa/). Parity issues exist on GitHub: parent #12, children #13 to #43, none started. Reversible defaults K1 and K2 are logged. This branch is edited through the worktree .claude/worktrees/plan-docs; the main folder is on master (bdb3450).

## The next step
Round 1: #17 merged in #44; its live test bar was cancelled at step 18, waiting for the owner's confirmation before closing. #15 (utility libraries) is still building. Verify #15, open its pull request, then the owner runs the x64 VM check at the end of the round. #30 is closed as not planned.

## What is unverified
- The parity issues describe CoreUtils behaviour from reading its code; none has been rebuilt or run yet.
- Whether the SQLite native library (#31) and the editor title changer (#39) work on Windows ARM64.

## The issue numbers
Parity parent #12; children #13 to #43, all open. Foundation #1 to #6, all closed.
