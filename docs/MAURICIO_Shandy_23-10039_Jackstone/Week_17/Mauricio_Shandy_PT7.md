# PT7 - Final game refinement and release candidate

| | |
|---|---|
| Student | Shandy Anne Mauricio, 23-10039 |
| Course | MOBILE DEV 002 - Advanced Mobile Application Development, Module 5 |
| Game | JACKS, a Jackstone game |
| Theme | Philippine Games and Sports |
| Release candidate | **1.0.0-rc1**, Android version code 7 |
| Build under test | `J1_Jackstone_1.0.0-rc1.apk` - **44,773,592 bytes = 42.70 MB**, md5 **`99e7a86e9fb0f4ac1bea76e22562faa6`** |
| Repository | https://github.com/shandyanne/Jackstone, branch `main`, annotated tag `v1.0.0-rc1` |

This document is the front page of the Week 17 submission. It says what was frozen, what the release
candidate is, what was verified against it, what was found and fixed, and what remains unproven.
Where the module asks for something that could not be executed here - installing on a handset, with
no device attached - it is recorded as **BLOCKED** with the reason, not as a pass.

## 1. What PT7 asks for, and where each answer is

| # | Week 17 procedure step | Deliverable in this package |
|---|---|---|
| 1 | Review the theme-to-mechanics justification; check the shipped mechanics still communicate the theme | `Mauricio_Shandy_PT7_Technical_Documentation.md` section 1 - three rule-to-theme links, checked against the mechanisms that actually ship |
| 2 | Complete the loop, menus, instructions, feedback, progression, win/loss, settings, credits, and exit or restart | Sections 3 and 4 below; instructions, credits, exit and pause were the four that were missing and are now in |
| 3 | Integrate and verify the Week 13-16 player-data, service, security, usability, accessibility and testing work | Section 5 - 59 rules checks, 15 save checks and the usability audit, all re-run on this build |
| 4 | Clean the repository of secrets, unused files and temporary builds | Section 8, plus `Evidence/secret_scan.md` |
| 5 | Prepare a release candidate with a unique version and build identifier; install and run it from a clean state | Section 2 and section 7 - the version and identifier are unique; the **device install is BLOCKED** |
| 6 | Technical documentation: concept, theme, architecture, scripts, data flow, controls, setup, testing, performance, limitations, credits, licences | `Mauricio_Shandy_PT7_Technical_Documentation.md`, 12 sections |
| 7 | A concise user guide and an evidence index pointing at commits, tests, screenshots and findings | `Mauricio_Shandy_PT7_User_Guide.md`, `Mauricio_Shandy_PT7_Evidence_Index.md` |
| 8 | A timed mock demonstration and defensible answers on architecture, mechanics, data, security, testing and performance | Section 10 - a seven-minute script, each step tied to a screenshot that exists |

## 2. The release candidate

| | |
|---|---|
| File | `Week_17/J1_Jackstone_1.0.0-rc1.apk` |
| Size on disk | **44,773,592 bytes = 42.70 MB** |
| md5 | **`99e7a86e9fb0f4ac1bea76e22562faa6`** |
| Built | 10 December 2026, 20:03 local; the build took 514 s |
| Engine | Unity 6000.6.0f1, Universal Render Pipeline 17.6.0, Input System 1.20.0, uGUI 2.6.0 |
| Platform | Android, **release build** - Development Build off, Build App Bundle off |
| Scripting / architecture | IL2CPP, **ARMv7 and ARM64** (`lib/armeabi-v7a` and `lib/arm64-v8a` both present) |
| Minimum Android | API 26 (Android 8.0) |
| Orientation | Portrait |
| `productName` | `Jackstone` (no version in the product name, so the save folder does not move between builds) |
| `bundleVersion` / `AndroidBundleVersionCode` | **1.0.0-rc1** / **7** |
| Company | Shandy Mauricio |
| Application id | `com.mauricio.jackstone` |
| Scene | `Assets/Scenes/Jackstone.unity` - one scene |
| Archive | 415 entries, `classes.dex` and `AndroidManifest.xml` at the root, no `BundleConfig.pb` |
| Build report | `Succeeded`, 0 errors, 2 warnings (both are the URP terrain shaders that a phone build drops) |

![E1 - the release-candidate title screen. The version line at the bottom reads v1.0.0-rc1, filled from Application.version, and the three new controls (HOW TO PLAY, CREDITS, EXIT) sit under PROFILE.](Evidence/E1_title_release.png)

**Why the md5 is the identifier of what was tested.** A commit id cannot identify this binary, because
the APK has to exist before the commit that ships it does. The md5 above is what every result in
`Evidence/readiness_results.md` was produced on. `Evidence/build_and_commit.txt` records the source
commit beside the md5.

## 3. The feature freeze

`Evidence/feature_freeze_checklist.md` is the checklist itself. Its substance:

- **Frozen tree:** commit `b23a76d` on `main` - the `v0.5` build plus the Week 15 package.
- **What may still change:** (1) completeness gaps the module itself requires - instructions, credits,
  exit, pause, a version string; (2) defect corrections that keep an accepted behaviour working;
  (3) release mechanics - version, build configuration, documentation. Nothing else.
- **Accepted change sets of Weeks 13-16** are listed with the script each one lives in and the
  evidence each was accepted on.
- **Checked at the freeze:** the game runs from the title screen to the tenth round; no half-finished
  mechanic is switched on; Android is IL2CPP, ARMv7 + ARM64, minimum SDK 26, portrait; the secret scan
  is clean; every Week 13-15 evidence file is present.

No new rule, no new art, no new mode was added after that commit.

## 4. The gaps closed after the freeze, and the three release blockers

All four gaps are things the module asks for, not new mechanics:

| Gap | Module requirement it answers | Fix |
|---|---|---|
| The game never explained itself to a new player | "instructions or tutorial" | `Panel_HowTo` - the seven rules in the order a round happens, built in `UIManager.BuildHowTo` |
| No credits anywhere | "credits" | `Panel_Credits` - author, course, theme, engine versions, sound and art provenance, build string filled from `Application.version` |
| No way to leave the game | "exit or restart behavior" | EXIT on the title calling `GameManager.QuitApplication` |
| No pause, and an abandoned run was never recorded | the Week 16 item, carried into the release | `Panel_Pause` with RESUME, RESTART RUN and QUIT TO TITLE; `GameManager.RecordAbandonedRun` writes the run to the profile |

Three release blockers were found after the freeze. All are fixed in the artefact in section 2:

| Id | What it was | Why it mattered | Fix |
|---|---|---|---|
| **DEF-17-01** | The whole editor tooling sat in `Assets/EditorTools`, which Unity does not treat as editor-only, so every `[MenuItem]` was compiled into the player. The first Android build failed with **25 `CS0246` errors in 91 s**. | Sixteen weeks of green checks said nothing about this, because the editor is the one place the mistake cannot appear | The folder is now `Assets/Editor`, the convention the project already used for its scene builder. The rebuild reached IL2CPP and finished |
| **DEF-17-02** | The Android application id was Unity's template id, `com.Unity-Technologies.com.unity.template.urp-blank` | Every install would share an identity with every other Unity template project | `com.mauricio.jackstone`, applied through `PlayerSettings` and saved to the project |
| **DEF-17-03** | The usability audit measured button labels against the menu panel instead of the button, reporting 10.8:1 to 18.6:1 where the honest ratio was **4.12:1** - below the 4.5:1 the audit itself calls a pass | The audit and the colour were both wrong, and only one of them was visible | The audit now composites the button colour, and the button blue was darkened until every label measures **5.03:1** |

DEF-17-02 was not found by inspection. It was found by printing the player settings next to the build
instead of trusting the plan that said they were already set. `Evidence/issue_disposition.md` records
the whole list, including three evidence-harness defects (DEF-17-04 to 06) that made the first
screenshot set wrong.

![E6 - the pause panel. The ball is frozen where it stopped, the round clock is held, and an abandoned run is recorded when the player restarts or quits.](Evidence/E6_pause_panel.png)

## 5. Readiness results

`Evidence/readiness_results.md` holds the detail and the pointers to the raw logs. The summary:

| # | Check | Expected | Result |
|---|---|---|---|
| 1 | Play-mode rules suite | 59 of 59 | **59 passed, 0 failed** |
| 2 | Save and profile suite | 15 of 15 | **15 passed, 0 failed** |
| 3 | Usability and accessibility audit | every measured item passes | **all pass**, lowest contrast 5.03:1, smallest tap target 210 px |
| 4 | Six release screens | title, how-to, credits, round, result, pause | **all six captured and distinct** |
| 5 | The package is a real APK, not an `.aab` | `classes.dex` at the root | **`classes.dex` and `AndroidManifest.xml` at the root of 415 entries, no `BundleConfig.pb`** |
| 6 | Install and launch on a handset from a clean state | the module's checkpoint | **BLOCKED - no device** (section 7) |

The rules suite is the one that carries the game: it drives the real `GameManager`, `BallController`
and `StoneSelector` and asserts on state, score and object identity. It includes S22b-S22e (a cleared
round does not scatter again; the jacks move 0.000 m) and S48-S50 (a tap on a jack still catches the
ball), which are the two rules that used to be wrong.

![E4 - a round in play on the release candidate: the PAUSE control top-left, the stage and the count in the accessible HUD band, the ball in the air, and the ten jacks sitting exactly where the scatter left them.](Evidence/E4_match_running.png)

## 6. Issue disposition

| Id | Sev | Issue | Disposition |
|---|---|---|---|
| DEF-17-01 | **A** | Editor tooling compiled into the player; first APK build failed with 25 errors | **Fixed**, rebuild succeeded |
| DEF-17-02 | **A** | Application id was the Unity template id | **Fixed**, APK rebuilt |
| DEF-17-03 | **A** | Audit measured button labels against the wrong background; labels were 4.12:1 | **Fixed** - audit corrected, button darkened to 5.03:1 |
| DEF-17-04 | B | Screenshot harness captured the wrong frame; `E1` held the how-to screen and `E5`/`E6` were byte-identical | **Fixed**, all six re-captured and distinct |
| DEF-17-05 | B | The harness hung on the pause step because `WaitForSeconds` stops when `timeScale` is 0 | **Fixed**, the sequence waits in real time |
| DEF-17-06 | B | `PlayerSettings` writes did not survive a domain reload; the version read back as 0.5.0 | **Fixed**, settings saved with `File/Save Project` |
| DEF-17-07 | C | The audit still said the only buttons were panel buttons | **Fixed**, it names the HUD pause button |
| ENV-17-01 | C | `adb devices` returned an empty list | **Not a game defect** - no handset here |
| BLOCKED-17-01 | - | Install and launch on a handset from a clean state | **BLOCKED**, section 7 |

## 7. Clean install on the target device: BLOCKED

`adb`, the one shipped with this Unity's Android player, was run on 10 December 2026:

```
Android Debug Bridge version 1.0.41
Version 36.0.0-13206524

List of devices attached

```

There is no handset, tablet or emulator to install 42.70 MB onto, so the module's checkpoint is
**BLOCKED**, not passed. `Evidence/clean_install.md` records the command, the output, and what stands
in for each device check - in every row, editor play mode, which is weaker and labelled as such.

A reviewer with a handset can close the gap in about two minutes:

```
adb install -r J1_Jackstone_1.0.0-rc1.apk
adb shell am start -n com.mauricio.jackstone/com.unity3d.player.UnityPlayerActivity
```

and should expect the title screen with `v1.0.0-rc1` at the bottom, then HOW TO PLAY, CREDITS, a run,
PAUSE, and EXIT.

## 8. Repository hygiene

- **No credential of any kind is versioned.** `Evidence/secret_scan.md` records the two matches the
  scan returned - an empty Windows Store stub field and the scan's own pattern list - and the checks
  for keystores and network calls.
- **No APK, AAB, build folder or log is versioned.** `Builds/`, `Logs/`, `Library/` and `Temp/` are
  ignored; the release candidate is the file in `Week_17/` and the Drive submission, identified by
  its md5.
- **The editor tools moved out of the player.** `Assets/EditorTools` is now `Assets/Editor`, which is
  both the defect fix and the reason a reviewer can build a player without tooling in it.
- **The documentation is generated, not hand-copied.** `Week_17/tools/md2html.py` turns every `.md` in
  the folder into HTML with the figures base64-inlined, and a headless browser prints the PDF, so the
  figures in the PDF are the files in `Evidence/`.

## 9. The submission package

| File | What it is |
|---|---|
| `J1_Jackstone_1.0.0-rc1.apk` | the release candidate (44,773,592 bytes, md5 `99e7a86e...`) |
| `Mauricio_Shandy_PT7.pdf` | this document |
| `Mauricio_Shandy_PT7_Technical_Documentation.pdf` | concept, theme, architecture, scripts, data, save format, controls, setup, testing, performance, limitations, credits, licences |
| `Mauricio_Shandy_PT7_User_Guide.pdf` | install, first launch, every screen, controls, rules, pausing, troubleshooting |
| `Mauricio_Shandy_PT7_Evidence_Index.pdf` | claim to file to what it shows, for Weeks 13-17 |
| `Mauricio_Shandy_Week17_Reflection.pdf` | the week's reflection, signed |
| `Evidence/` | the raw material: freeze checklist, readiness results, issue disposition, secret scan, clean-install record, six screenshots with hashes, three check logs, build record |

## 10. Timed mock demonstration

Seven minutes, run in the Unity editor until a handset is available. Each step is tied to a file that
already exists, so the demonstration can be given from the evidence set alone.

| Time | Show | Backing evidence |
|---|---|---|
| 0:00 - 0:40 | Launch: title, five controls, the version line `v1.0.0-rc1` | `E1_title_release.png` |
| 0:40 - 1:30 | HOW TO PLAY, then CREDITS: author, course, theme, engine, build string | `E2_how_to_play.png`, `E3_credits.png` |
| 1:30 - 2:10 | A run: the scatter flick, the rating, the ground that stays for ten rounds | `E4_match_running.png`, `readiness_scatter.log` S6-S22 |
| 2:10 - 2:50 | The rules in one breath: one bounce, the count, the touch fault, the catch anywhere | `GameManager.TryCatch`, `StoneSelector.TryGrabAt` |
| 2:50 - 3:30 | An ending, then PAUSE, RESTART RUN and QUIT TO TITLE | `E5_result_panel.png`, `E6_pause_panel.png` |
| 3:30 - 4:30 | Architecture: one scene, one `Game` object, the state machine, one rules authority | Technical documentation section 2 |
| 4:30 - 5:30 | The save: signed JSON, quarantine on tamper, the five-run board | `readiness_profile.log` L3-L8 |
| 5:30 - 6:20 | The proof: 59/59, 15/15, every text and target passing, an APK with a hash | `readiness_results.md`, `build_and_commit.txt` |
| 6:20 - 7:00 | What is not proven: no device run, no external playtest, tamper-evident not encrypted | `clean_install.md` |

## 11. What this package does not prove

- **It is not device-verified.** Every runtime result comes from Unity play mode at 1080 x 1920 on a
  Windows machine. The APK is build-verified and structurally checked, but no handset has run it. A
  mid-range phone will show a different frame rate from this machine.
- **Nobody else has played it.** The numbers here are measurements of the built UI and of the rules,
  not of a person. The first external playtest is Week 18.
- **The screenshots are scripted.** The harness calls the same public methods the player's gestures
  reach, so the states are real, but a script, not a thumb, produced them.
- **The profile is tamper-evident, not encrypted.** The salt lives on the same phone as the file it
  signs, so a determined player can still edit the save.
- **The 2.3 GB of build intermediates are not shipped.** The build number in the report is total build
  size, not the APK, which is 42.70 MB.

## 12. References

- Britannica, *Jacks* - the traditional game, its counts and its variations.
- World Wide Web Consortium. (2023). *Web Content Accessibility Guidelines 2.2*. https://www.w3.org/TR/WCAG22/
- Unity Technologies. (2024). *Building and distributing for Android*. https://docs.unity3d.com/Manual/android-building.html
- Unity Technologies. (2024). *Unity Profiler documentation*. https://docs.unity3d.com/Manual/Profiler.html
- Android Developers. (2024). *Application bundles and APK structure*. https://developer.android.com/guide/app-bundle
- OWASP Foundation. (2024). *Mobile Application Security*. https://mas.owasp.org/
