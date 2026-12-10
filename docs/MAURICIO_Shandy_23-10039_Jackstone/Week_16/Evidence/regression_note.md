# Regression after the performance work

`regression_scatter.log` is the 59-check rules suite, re-run after the profiling harness and the
shadow-write counter were added to the project, at 8:29 PM on the release source.

Result: **59 passed, 0 failed.** The counter is editor-only (`#if UNITY_EDITOR`), so the player build
is unchanged and the release candidate in `Week_17/` still matches this source.

The usability audit was not re-run: the change touches no text, no button and no colour.
