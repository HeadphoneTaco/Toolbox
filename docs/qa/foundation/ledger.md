# Design review loop: deviations and parked decisions

Every change from the approved build plan, and every question parked instead of asked. Each row says what the plan said, what was done, why, and how to undo it. aj reviews this on the QA page.

## Deviations

| # | Step | The plan said | What was done | Why | How to undo |
|---|---|---|---|---|---|
| D1 | #3-#6 order | build #3, #4, #5, #6 in that order | build #5 (editor helpers) and #6 (timers) first, in parallel, then #3 and #4 | #3's logger switch needs #5's settings page and #4's inspector uses #5's helpers; #6 depends only on #2 | build #3 next instead; no work is lost either way |

## Parked decisions

| # | Step | Question | Default taken for now | What it affects | How to answer |
|---|---|---|---|---|---|
