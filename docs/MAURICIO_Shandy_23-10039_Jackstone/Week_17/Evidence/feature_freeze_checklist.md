# Feature freeze - Week 17

Frozen tree: commit `b23a76d` on `main` (tag `v0.5` plus the Week 15 documentation package).
Frozen on 10 December 2026, at the start of the release-candidate work.

## What may still change after the freeze

1. **Completeness gaps the module requires** - instructions, credits, exit, pause, a version string.
2. **Defect corrections** that keep an accepted behaviour working.
3. **Release mechanics** - version number, build settings, documentation, evidence.

Nothing else. No new rule, no new art, no new mode. Every commit after `b23a76d` belongs to one of
those three categories, and each one is listed in `issue_disposition.md`.

## Accepted change sets from Weeks 13-16, and where they live

| Week | Accepted work | Lives in | Evidence it was accepted on |
|---|---|---|---|
| 13 | Signed, tamper-evident local profile | `PlayerProfile.cs` | 15/15 save checks (`readiness_profile.log`) |
| 13 | Name rules, best-run board, reset with a two-press confirm | `PlayerProfile.cs`, `UIManager.BuildProfile` | same log, L2 / L8 / L9 |
| 14 | Readable HUD (WCAG AA) | `UIManager.HudBackdrop` and the HUD bands | `readiness_usability.log` section 2 |
| 14 | Tap targets and button sizes | `UIManager.NewButton`, jack colliders | `readiness_usability.log` sections 1, 3, 5 |
| 14 | Lobbed scatter throw, contact shadows, catch on a jack | `BallController.Flick`, `StoneView.SyncShadow`, `PointerInput.Begin` | `readiness_scatter.log` S6b, S9, S48-S50 |
| 15 | One scatter per run, jacks stay where they land | `StoneSelector.CaptureLayout` / `RestoreLayout` | `readiness_scatter.log` S22b-S22e |
| 15 | Scatter rating and bonus | `GameManager.ScatterRoutine` | `readiness_scatter.log` S7-S14, S21 |

## Checked at the freeze

- [x] The game runs from the title screen to the end of the tenth round in play mode.
- [x] No half-finished mechanic is switched on; the ball picker exists only as data.
- [x] Android is a supported target, IL2CPP, ARMv7 + ARM64, minimum SDK 26, portrait.
- [x] The secret scan is clean (`secret_scan.md`).
- [x] Every Week 13-15 evidence file is present in `docs/`.

## Change log after the freeze

| Change | Category | File |
|---|---|---|
| HOW TO PLAY panel | completeness gap | `UIManager.cs`, `Strings.cs` |
| CREDITS panel with the build string | completeness gap | `UIManager.cs`, `Strings.cs` |
| EXIT on the title screen | completeness gap | `UIManager.cs`, `GameManager.QuitApplication` |
| Version line on the title screen | release mechanics | `UIManager.BuildMenu` |
| PAUSE with resume, restart and quit, abandoned runs recorded | completeness gap | `GameManager.cs`, `GameState.cs`, `UIManager.cs`, `PointerInput.cs` |
| Android application id corrected | defect | `ProjectSettings` via `Week17Release.ApplySettings` |
| Editor tools moved out of the player build | defect | `Assets/EditorTools` -> `Assets/Editor` |
| Button blue darkened for 5.03:1 | defect | `UIManager.NewButton` |
| Audit measures button labels against the button | defect | `Week14Audit.MeasureTexts` |
| Release settings and build entry points | release mechanics | `Week17Release.cs`, `Week17Entry.cs` |
| Release screenshot sequence | evidence | `Week17Screenshots.cs` |
