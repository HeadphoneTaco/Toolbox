# Design review loop: deviations and parked decisions

Every change from the approved build plan, and every question parked instead of asked. Each row says what the plan said, what was done, why, and how to undo it. aj reviews this on the QA page.

## Choices

| # | Step | Choice made | Assumption | Why | How to undo |
|---|---|---|---|---|---|
| K1 | dropped items | restore the five single-purpose import events, the unbatched AssetsChanged event and variable value-to-text conversion (Parse, settable ValueString); keep the unused thisT type parameter dropped | the owner's goal is every CoreUtils feature working as before; thisT changes declarations only, not behaviour | the three restored items are public behaviour or are used by Scene Buckets and saving, which are coming back | close the restore issues, or reopen a thisT issue |
| K2 | compatibility | same features under the Toolbox.Core / Toolbox.Tools names, not a drop-in CoreUtils replacement | existing projects can make small code edits to switch | matches the already-approved namespaces and naming; a drop-in layer would keep old naming and add work | add a compatibility issue that maps CoreUtils names onto Toolbox types |
| K3 | #15 string helpers | keep CoreUtils' names (Split, Contains, Replace with these signatures); code ported later calls them as StringUtils.X(...) so the CoreUtils behaviour applies | Unity 6's .NET Standard 2.1 has instance string methods with the same signatures, which win over extension calls; CoreUtils targeted 2019.4 where they did not exist | renaming would break the same-names parity default (K2); calling by class name keeps behaviour identical | rename the helpers (for example SplitNonEmpty) in a new issue |

## Deviations

| # | Step | The plan said | What was done | Why | How to undo |
|---|---|---|---|---|---|

## Parked decisions

| # | Step | Question | Default taken for now | What it affects | How to answer |
|---|---|---|---|---|---|
