# Handoff: AjsAgent/parity-24-input

## What the work is for
CoreUtils parity (parent #12), round 3: rebuild the input components (#24) on the new Input System in com.toolbox.core.

## Where it stands
Built by a builder in worktree .claude/worktrees/agent-a9ce4d5ea5f1a2773 (now detached, branch released). Commit dfbf7bc5: Runtime/Input holds BindingKey, KeyType, KeyAction, KeyBindings (CoreUtils `Keyboard`, renamed because it clashes with the Input System's `Keyboard`), RaiseEventOnKeyPress, RaiseGameEventOnInput, EscapeQuit and EventOnMouseDown, with three test files in Tests/Runtime/Input. Shared file touched: Tests/Runtime/Toolbox.Core.Tests.PlayMode.asmdef gains Unity.InputSystem and Unity.InputSystem.TestFramework (for InputTestFixture). I read the four result files myself; each names the builder's worktree: EditMode total 535, passed 534, skipped 1, twice; PlayMode 162 of 162, twice. The 0 `error CS` count is the builder's report; I did not count it in its logs.

Design choices in the draft: bindings use Input System `Key` and `MouseButton` through BindingKey, not InputActions, except RaiseGameEventOnInput, which looks its old button name up as an InputAction. EventOnMouseDown raycasts from the topmost camera under the pointer on a press, because OnMouseDown is not sent by the Input System. Drops: the shifted-symbol KeyCodes (bind Shift plus the base key), Mouse3 to Mouse6 and joystick KeyCodes. Command and Windows keys merge into one "Meta" pair. A key already saved on a RaiseEventOnKeyPress is not carried over (existing instances read as Escape).

I read the draft against the round 3 rules and checked step 2's list text (KeyAction.ToString is "<key label>: <name>", ordered by key) and the log line order (the action runs, then "<key> Down: <name>" is logged). I changed four things: step 1 now opens a new Basic scene first (the helper builds objects in the open scene); step 2b no longer guesses a grey colour and describes the box as a dimmed display-only text box near the bottom left; step 7c notes that Ctrl+K is also Unity's Search shortcut; clean-up discards the scene with Don't Save. Pushed; pull request #82 opened (MERGEABLE, no CI checks, first line "Refs #24 (part of #12)", no footer). #24 labelled needs review.

## The next step
The owner's manual check of #82 is in progress. Step 7c's Ctrl+K opened Unity's Search window instead of reaching the binding; the helper and steps now use Ctrl+J (free in the owner's editor), and the owner's helper copy is already updated and compiled. The owner redoes steps 7b to 7d after leaving and re-entering Play mode, then steps 8 and 9. #81 and #82 touch no common files, so either can merge first. Before the check: merge origin/master into the branch if master moved, then run EditMode and PlayMode twice. After the merge: close #24 with the AjsAgent completed this label and an evidence comment, and ask about removing the builder worktree.

## What is unverified
- The manual-check steps from step 7b onward in an open editor (steps 1 to 7a passed by the editor log).
- The on-screen list drawing, touch and pen pointers, pressing on UI in global mode, EscapeQuit really leaving Play mode, and RaiseGameEventOnInput against the project-wide actions asset.

## The issue numbers
Parity parent #12. This branch: #24 via pull request #82. Also in review: #23 (#81).
