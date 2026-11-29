# Handoff: AjsAgent/parity-43-editor-script

## What the work is for
CoreUtils parity (parent #12), round 3: rebuild the Create C# Editor Script menu in com.toolbox.tools. Right-clicking a component script in the Project window > Create > C# Editor Script makes a matching custom editor script in house style.

## Where it stands
Built by a builder (commit 40752d4: EditorScriptGenerator.cs, CreateEditorScriptMenu.cs and 13 tests). The item stays under Assets > Create, not Tools > Toolbox, because only Assets menus show in the Project window's right-click menu (Decisions.md, 2026-11-29). EditMode run 1 failed to compile: the generated editor needed using UnityEditor.UIElements, which the builder added to the generator. Run 2 and my run 3 (with the helper and a generated editor compiled in) both passed 494/495 with the 13 new tests passing; PlayMode 63/63 twice. I checked the expected generated code in the PR against EditorScriptGenerator.BuildText line by line and against the compiled file. Bugs fixed from CoreUtils, each with a test: "namespace" in comments, file-scoped namespaces, EditorTools counted as an Editor folder, the CoreUtils-only Editor<T> base, silent overwrite and a stream leak, null selection. Decided by the builder: ScriptableObject scripts are accepted as well as MonoBehaviours (CoreUtils accepted any .cs file). Pushed, pull request #77 opened, #43 labelled needs review, branch released from the builder's worktree (.claude/worktrees/agent-ab9ce5e69d08a3971, still on disk).

## The next step
The owner checks #77. After the merge: close #43 with the label and an evidence comment; ask about removing the builder's worktree.

## What is unverified
- The right-click menu, the dialog, the greyed-out state and opening the file in an open editor (the manual steps cover them).
- A target script inside an assembly definition that the editor assembly does not reference may need a reference added by hand.

## The issue numbers
Parity parent #12. This branch: #43 via pull request #77. Also in review: #34 (#76). Being fixed: #20. Waiting on the owner's SQLite confirmation: #31.
