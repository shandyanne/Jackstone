# Issue disposition - release candidate 1.0.0-rc1

Severity is about the release, not the effort: **A** means the package would be wrong for a reviewer
or a player, **B** means the evidence would be wrong or unrepeatable, **C** is cosmetic or process.

| Id | Sev | Issue | Disposition |
|---|---|---|---|
| DEF-17-01 | **A** | The editor tooling sat in `Assets/EditorTools`, which Unity does not treat as editor-only, so every `[MenuItem]` was compiled into the player. The first Android build failed with 25 `CS0246` errors in 91 s. | **Fixed** - folder moved to `Assets/Editor`; rebuild reached IL2CPP |
| DEF-17-02 | **A** | The Android application id was Unity's template id, `com.Unity-Technologies.com.unity.template.urp-blank`, not a project id | **Fixed** - `com.mauricio.jackstone`, set through `PlayerSettings` and saved to the project |
| DEF-17-03 | **A** | The usability audit measured button labels against the menu panel instead of the button, so it reported 10.8:1 to 18.6:1 where the honest ratio was 4.12:1 - below the 4.5:1 the audit itself calls a pass | **Fixed twice**: the audit composites the button colour, and the button blue was darkened until every label measures 5.03:1 |
| DEF-17-04 | **B** | `ScreenCapture.CaptureScreenshot` lagged behind the sequence: `E1` held the HOW TO PLAY screen and `E5`/`E6` were byte-identical, differing by 1 byte | **Fixed** - the harness captures a texture at the end of the frame and writes the PNG itself; all six re-captured and distinct |
| DEF-17-05 | **B** | The screenshot harness hung on the pause step, because `WaitForSeconds` stops with `Time.timeScale = 0` and the pause is exactly that | **Fixed** - the sequence waits in real time |
| DEF-17-06 | **B** | `PlayerSettings` writes did not survive the next domain reload: the version read back as 0.5.0 and the release string on screen was wrong | **Fixed** - the release settings are applied and then saved with `File/Save Project`; the build reads `1.0.0-rc1` |
| DEF-17-07 | **C** | The usability audit's one-handed-reach paragraph still said the only buttons were panel buttons | **Fixed** - it now names the HUD pause button |
| ENV-17-01 | C | `adb devices` returned an empty list | **Not a game defect** - no handset in this environment |
| BLOCKED-17-01 | - | Install and launch on a handset from a clean state | **BLOCKED**, see `clean_install.md` |

DEF-17-01 and DEF-17-02 were both found by doing the release, not by reading the code: the first by
building, the second by printing the player settings next to the build instead of trusting the plan
that said they were already correct.
