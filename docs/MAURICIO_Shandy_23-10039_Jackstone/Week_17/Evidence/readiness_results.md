# Readiness results - release candidate 1.0.0-rc1

Every number below was produced on this machine, in Unity 6000.6.0f1, at 1080 x 1920, on the source
that builds the tagged release candidate.

| # | Check | Expected | Result |
|---|---|---|---|
| 1 | Play-mode rules suite | 59 of 59 | **59 passed, 0 failed** (`readiness_scatter.log`) |
| 2 | Save and profile suite | 15 of 15 | **15 passed, 0 failed** (`readiness_profile.log`) |
| 3 | Usability and accessibility audit | every measured item passes | **all pass** (`readiness_usability.log`) |
| 4 | Six release screens | title, how-to, credits, round, result, pause | **all six captured** (`E1`-`E6`) |
| 5 | Package is a real APK | `AndroidManifest.xml` and `classes.dex` at the archive root | see `build_and_commit.txt` |
| 6 | Install and launch on a handset from a clean state | the module's checkpoint | **BLOCKED - no device** (`clean_install.md`) |

## 1. Rules suite

`readiness_scatter.log`: 59 checks, 0 failed, run at 8:09 PM on the exact source the release
candidate was built from. The checks that matter most for this release:

- S22b-S22e: a cleared round does not scatter again; the jacks move 0.000 m.
- S6b: the scatter ball peaks at 2.09 m, so the throw goes up rather than sliding at the pile.
- S48-S50: a tap that lands on a jack still catches the ball and the round clears.
- S43-S45: the second bounce fails the round with the reason "The ball bounced twice".

## 2. Save suite

`readiness_profile.log`: 15 checks, 0 failed. A hand-edited file is refused and quarantined, corrupt
JSON and a newer schema are refused, the board keeps five entries and breaks ties by time, reset takes
two presses, and the pre-profile best score migrates once. L14 reports 0 networking or service
references in the game code.

## 3. Usability audit

`readiness_usability.log`, section by section:

| Measure | Result |
|---|---|
| Jack tap targets | 210-255 px, 12.1-14.7 mm at 440 dpi, 1.46x the 48 dp minimum |
| HUD text contrast | 7.32:1 to 9.06:1, every line PASS AA |
| Title text contrast | 10.82:1 to 16.70:1, version line 11.17:1, every line PASS AA |
| Button labels on the blue buttons | 5.03:1, PASS AA at 40-46 px |
| Button sizes | PLAY 440x150, PROFILE/HOW TO PLAY/CREDITS/EXIT 400x110, PAUSE 220x150, panel buttons 460-480x130-140 |
| Motion | fixed camera, 0 flashes per second, one moving object at a time |
| Colour | no rule is carried by colour alone; counts and faults are also words |

The button labels were 4.12:1 before this release - the audit had been measuring them against the
panel instead of the button - and the button blue was darkened until every label cleared 4.5:1
(DEF-17-03).

## 4. Screens

`week17_shots.txt` lists the six files, their sizes and their md5s. Each was captured from the running
game with `ScreenCapture.CaptureScreenshotAsTexture`, so the frame in the file is the frame that was
on screen when the step ran.

## 5. Package

The build is a release `.apk` (`BuildOptions.None`, so no development build and no profiler hooks).
`build_and_commit.txt` records the size, the md5, the version and the commit.

## 6. Device

BLOCKED. `adb devices` returned an empty list; see `clean_install.md` for the command, the output and
what stands in for each device check.
