# AS3 Milestone - Jackstone 0.5.0

| | |
|---|---|
| Student | Shandy Anne Mauricio, 23-10039 |
| Game | Jackstone (shown in the game as JACKS) |
| Theme | Philippine Games and Sports |
| Week | 15 - AS3 Milestone |
| Milestone build | 0.5.0 (Android version code 6) |
| Repository | https://github.com/shandyanne/Jackstone, branch `main`, tag `v0.5` |
| Milestone commit | `4170dce`, recorded in `Evidence/repo_state.txt` |

## 1. What this milestone is

This is the first build of Jackstone that can be played from the title screen to the end of the tenth
round without me touching the editor to fix something. A player can throw the jacks into a scatter,
play ten rounds on the ground they landed on, watch the score and the speed bonus build up, fail,
retry, and keep a profile between sessions.

Everything below can be checked from the tagged source: the game runs from one scene, the checks are
menu items in the project, and the evidence is in `Evidence/`.

## 2. Build identity

| Item | Value |
|---|---|
| Build | 0.5.0, Android version code 6 |
| Tag | `v0.5` |
| Engine | Unity 6000.6.0f1, Universal Render Pipeline 17.6.0, Input System 1.20.0, uGUI 2.6.0 |
| Target | Android, portrait, IL2CPP, ARMv7 + ARM64, minimum SDK 26 |
| Application id | `com.mauricio.jackstone` |
| Scene | `Assets/Scenes/Jackstone.unity` - one scene, one ball, ten jacks, one canvas, four materials, no realtime shadows, no post-processing |
| Build artefact | none committed; the project builds from the tagged source (the repository ignores `*.apk` and `*.aab`) |

## 3. What is in the milestone

| Feature | State | Where it lives |
|---|---|---|
| Ten rounds, Ones to Tens | done | `Assets/Resources/` stage assets, `GameManager` |
| One scatter per run, played on the spots it lands | done | `StoneSelector.CaptureLayout` / `RestoreLayout`, `GameManager.BeginScatterPhase` |
| Scatter rating (Mahina / Ayos / Mahusay) with a 10-30 point bonus | done | `GameManager.ScatterRoutine`, `StoneSelector.AverageDistance` |
| Scatter controls: drag with an aim line and a power meter, tap for a gentle flick | done | `PointerInput`, `AimLine`, `UIManager` |
| Toss by swipe or tap, one bounce allowed, second bounce fails | done | `BallController.Toss`, `OnCollisionEnter` |
| Pick up by tapping or dragging across jacks | done | `StoneSelector.TryGrabAt` |
| Touch fault when two jacks are within 0.34 m | done | `StoneSelector.TryGrabAt`, `GameManager.RegisterTouch` |
| Catch by tapping anywhere, including on a jack | done | `PointerInput.Begin` |
| Score: 100 per clear, speed bonus up to 90, scatter bonus on the first clear, -25 per miss | done | `GameManager.WinRound`, `FailRound` |
| Profile: name, runs, clears, misses, best score, five best runs | done | `PlayerProfile`, `Panel_Profile` |
| Signed, tamper-evident local save | done | `PlayerProfile` (SHA-256 + device salt) |
| Readable HUD (WCAG AA) | done | `UIManager` HUD bands |
| Blue scene with spiky six-prong jacks and contact shadows | done | scene builder, `StoneView.SyncShadow` |
| English interface with the Filipino rating words | done | `Assets/Scripts/UI/Strings.cs` |

## 4. How a run plays

A run opens with the ten jacks in a pile. The player drags toward the pile and the ball is lobbed at
it; the spread is rated and those spots are fixed for the run. Then the game is the classic one:
swipe up to toss the ball, pick up the number of jacks the round asks for, and tap anywhere to catch
the ball after one bounce. Ones asks for one jack, Tens asks for all ten, and a dropped catch, a
second bounce, a wrong count or two touching jacks ends the round.

![M3 - a round in progress: the HUD says how many jacks the round needs, the jacks keep the spots they landed on, and the hint names the gesture.](Evidence/M3_round_hud.png)

![M2 - the scatter throw: the ball leaves the hand and comes down on the pile, which is what decides the spread for the whole run.](Evidence/M2_scatter_lob.png)

## 5. Verification for this milestone

| Check | Result | Evidence |
|---|---|---|
| Play-mode rules and scatter checks | 59 passed, 0 failed | `Evidence/checks_scatter.log` |
| Profile, save integrity and tamper checks | 15 passed, 0 failed | `Evidence/checks_profile.log` |
| Usability and accessibility measurements | 15 measures, all pass | `Evidence/audit_usability.log` |
| Console during a full check run | no warnings, no errors | editor console |
| Compile | no errors | editor console |
| Screenshots at the design resolution 1080x1920 | 6 | `Evidence/M1`-`M6` |

The checks are not a formality: two of them exist because of bugs that got past me. S48 and S50
assert that a tap that lands on a jack still catches the ball - before that fix a player could do
everything right and still lose the round. S22b-S22e assert that a cleared round does not re-scatter
and that the jacks move 0.000 m, which is the rule this milestone is built on.

![M4 - a cleared round: the score carries the speed bonus and the scatter bonus.](Evidence/M4_clean_round.png)

![M6 - the profile panel: name, runs, clears, misses and the five best runs, all kept on the phone.](Evidence/M6_profile.png)

## 6. What is not in this milestone

| Missing | Why | Consequence |
|---|---|---|
| An attached `.apk` / `.aab` | Build artefacts are not committed; they can be rebuilt from the tag | the milestone is the tagged source plus this record |
| On-device testing | No Android phone was available in this environment | frame rate on a 2 GB phone is still an argument, not a measurement |
| Pause and quit | Not built yet | an abandoned run is not recorded in the profile |
| Ball selection | The light and heavy balls exist as data but there is no screen to choose one | the medium ball is always used |
| Leaderboard, daily challenge | Out of scope for the first release | - |

## 7. Risks at this point

| Risk | Impact | Mitigation |
|---|---|---|
| A run that starts with a bad scatter is hard for all ten rounds | a player may quit early | the touch fault is visible in words, and starting a new run re-throws; a "throw again" option is a candidate for the last weeks |
| The game has never run on a phone | performance and touch feel unknown | the scene is deliberately small: 12 moving objects, no shadows, no post-processing, one canvas |
| No external player has tested it | the first real feedback may change the tuning | weeks 16-18 include a playtest with 3-5 people |
| Physics makes the scatter vary a little between throws | the rating may feel slightly random | the rating is coarse on purpose (three levels), and the settled layout is stored, not re-simulated |

## 8. Remaining work

| Week | Work |
|---|---|
| 16 | Pause and quit, so an abandoned run can be recorded; build an `.aab` and test on a 2 GB Android phone with the Profiler |
| 17 | Playtest with 3-5 people who played jackstone as children; fix what they trip over, not what they say they like |
| 18 | Final tuning, store screenshots and listing, submission build |

## 9. How to run this milestone

1. Open the project in Unity 6000.6.0f1 and open `Assets/Scenes/Jackstone.unity`.
2. Press Play. The UI is built at runtime, so no scene wiring is needed.
3. To reproduce the evidence, run **Tools > Jackstone > Run Scatter Checks**, **Tools > Week 13 > Run
   Data Checks**, **Tools > Week 14 > Run Usability Audit** (each after pressing Play), and the
   matching screenshot commands.
4. To build for Android, switch the build target to Android and build with the player settings that
   are already in `ProjectSettings/ProjectSettings.asset`.

## 10. References

- Britannica, *Jacks* (the game and its escalating counts).
- W3C, *Web Content Accessibility Guidelines 2.1* (contrast and flashing thresholds).
- Unity Technologies, *Universal Render Pipeline*, *Input System* and *Profiler* manual pages.
