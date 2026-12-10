# Week 14 - Usability and Accessibility Test Record

| | |
|---|---|
| Student | Shandy Anne Mauricio, 23-10039 |
| Game | Jackstone (JACKS) |
| Build | 0.5.0, tag `v0.5` |
| Environment | Unity 6000.6.0f1, Windows editor, Game view 1080x1920 portrait |
| Audit script | `Assets/EditorTools/Week14Audit.cs` |
| Audit output | `Evidence/week14_audit.log` |

## 1. How this record was produced

The measurements are taken by a script that runs inside the game while it plays, so the numbers come
from the same canvas, the same camera and the same colours the player sees. It is run from
**Tools > Week 14 > Run Usability Audit (press Play first)**; the screenshots come from
**Tools > Week 14 > Capture Usability Screenshots (press Play first)**.

The audit measures in three ways:

- **Targets:** each jack's collider is projected with `Camera.WorldToScreenPoint` and its size read
  in pixels.
- **Contrast:** the text colour is composited over the colour behind it (the HUD band over the sky,
  or the menu backdrop) and the WCAG relative-luminance ratio is computed.
- **Layout:** each active button's rect is read in pixels and its distance from the bottom edge.

## 2. Measurement table

| # | What it checks | Expected | Actual | Status |
|---|---|---|---|---|
| M1 | Jacks present and measured | 10 | 10 | PASS |
| M2 | Tap target size, long side | at least 144 px (48 dp) | 210-255 px | PASS |
| M3 | Tap target size in mm at 440 dpi | at least about 7 mm | 12.1-14.7 mm | PASS |
| M4 | HUD stage text contrast | 4.5:1 | 9.06:1 | PASS |
| M5 | HUD count text contrast | 4.5:1 | 7.32:1 | PASS |
| M6 | HUD hint text contrast | 4.5:1 | 8.33:1 | PASS |
| M7 | HUD score and best contrast | 4.5:1 | 9.06:1 | PASS |
| M8 | Menu title and subtitle contrast | 4.5:1 | 10.82:1 and 16.70:1 | PASS |
| M9 | Menu button labels contrast | 4.5:1 | 18.63:1 | PASS |
| M10 | PLAY button size | at least 144 x 144 px | 440 x 150 px | PASS |
| M11 | PROFILE button size | at least 144 x 144 px | 400 x 110 px | PASS |
| M12 | Camera movement during play | none | none | PASS |
| M13 | Screen flashes per second | below 3 | 0 | PASS |
| M14 | Rules that depend on colour alone | none | none | PASS |
| M15 | Actions that need a specific thumb position | none | none (full-screen gestures) | PASS |

The "before" numbers for M4-M7 are in SA6 section 6: the HUD measured 2.29-2.84:1 before the
backdrop bands were added, which is why they were added.

## 3. Behaviour the usability work depends on

The usability of the game is not only its layout; a clean screen with a broken catch is unusable.
The play-mode check driver `Assets/EditorTools/ScatterChecks.cs` is run in the same session and
records 59 checks. The ones that matter to this week:

| Check | What it proves | Result |
|---|---|---|
| S22b | After a cleared round the next round starts ready, with no second scatter | PASS |
| S22c | The jacks stay on the spots they landed on, to the millimetre | PASS, maxMove 0.000 |
| S22d | The next round asks for the next number of jacks (Twos) | PASS |
| S33 | A retry keeps the same scatter | PASS |
| S37 | A retry restores the same spread | PASS |
| S41-S45 | One bounce is allowed; the second one ends the round with "The ball bounced twice" | PASS |
| S48 | A tap that lands on a jack is not swallowed as a grab once the count is reached | PASS |
| S50 | That tap wins the round instead of losing it | PASS |

Full log: `docs/MAURICIO_Shandy_23-10039_Jackstone/Release_0.4/Evidence/scatter_checks.log`.

## 4. Screenshots

| Shot | What it shows | What it is for |
|---|---|---|
| `A1_title_screen.png` | The title screen with PLAY and PROFILE | the first thing a new player sees |
| `A2_scatter_prompt.png` | The pile, the ball in the hand, "Flick the ball into the pile" | the first instruction must be readable on its own |
| `A3_hud_toss.png` | The scattered jacks, the HUD band, "Swipe up or tap to toss the ball" | the state the player spends most time in |
| `A4_result_panel.png` | The result panel with RETRY | the recovery path after a miss |

![A1 - the title screen. The dark backdrop keeps every line above 10:1 contrast, and both buttons are large and centred.](Evidence/A1_title_screen.png)

![A2 - the start of a run: the jacks are in a pile, the ball is in the hand, and the prompt names the gesture.](Evidence/A2_scatter_prompt.png)

![A3 - a round in progress. The navy band behind the HUD is what lifts the white text from 2.8:1 to 9.1:1; the jacks keep the spots they landed on.](Evidence/A3_hud_toss.png)

## 5. What this record does not claim

- No external tester played this build; the record measures the build, it does not measure people.
- Frame rate was not measured on a phone. The scene is ten jacks, one ball, one canvas, no realtime
  shadows and no post-processing, but that is an argument, not a measurement.
- Contrast is computed from the colours the UI uses. Daylight, screen brightness and screen protectors
  change what a player actually sees.

## 6. How to reproduce

1. Open `Assets/Scenes/Jackstone.unity` and press Play.
2. Run **Tools > Week 14 > Run Usability Audit (press Play first)**.
3. Run **Tools > Week 14 > Capture Usability Screenshots (press Play first)**.
4. Run **Tools > Jackstone > Run Scatter Checks (press Play first)** for the behaviour record.

The log and the four PNGs are written into `docs/MAURICIO_Shandy_23-10039_Jackstone/Week_14/Evidence/`.
