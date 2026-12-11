# AS3 - Performance and Packaging

| | |
|---|---|
| Student | Shandy Anne Mauricio, 23-10039 |
| Game | JACKS, a Jackstone game |
| Theme | Philippine Games and Sports |
| Week | 16 - performance, optimisation and the release package |
| Release | 1.0.0-rc1, Android version code 7, tag `v1.0.0-rc1` |
| Artefacts | `J1_Jackstone_1.0.0-rc1.apk` (42.70 MB) and `J1_Jackstone_1.0.0-rc1.aab` (42.04 MB) |

## 1. What this activity is

Week 16 is the performance week: measure the game, find what costs time, and ship it in the form the
store actually takes. The honest summary is that the measurement found the game already inside its
budget by a wide margin, and that the packaging was the real work.

![E1 - the build this activity measured and packaged. The version line on the title screen is filled from Application.version, so the screenshot and the binary cannot disagree.](../Week_17/Evidence/E1_title_release.png)

## 2. How it was measured

`Assets/Editor/Week16Profiler.cs` runs in play mode and records one row per frame:

| Column | Source |
|---|---|
| `frameMs` | `Time.unscaledDeltaTime` |
| `mainThreadMs` | `ProfilerRecorder` on the internal "Main Thread" marker |
| `gcKB` | `ProfilerRecorder` on "GC Allocated In Frame" |
| `managedMB` | `GC.GetTotalMemory(false)` |

The capture runs uncapped (`targetFrameRate = -1`, `vSyncCount = 0`) and requests 1080 x 1920. That
matters: the first attempt measured with the game's own 60 fps cap in place and reported a "16.65 ms
main thread", which was the cap, not the work. Uncapping is what turned the number into a
measurement.

It then plays four samples: one 10 s control (title screen, nothing happening) and three 20 s
gameplay samples that scatter, toss, grab, catch and advance round after round.

## 3. The results

| Phase | Avg frame | p95 frame | Main thread | GC allocated | Managed heap |
|---|---|---|---|---|---|
| Control - nothing happening | 1.71 ms | 2.35 ms | 1.70 ms | 9.53 KB/frame | 79.4 MB |
| Gameplay run 1 | 1.69 ms | 2.24 ms | 1.69 ms | 9.70 KB/frame | 81.6 MB |
| Gameplay run 2 | 1.68 ms | 2.19 ms | 1.67 ms | 9.69 KB/frame | 81.0 MB |
| Gameplay run 3 | 1.69 ms | 2.24 ms | 1.68 ms | 9.69 KB/frame | 83.2 MB |
| Budget at 60 fps | 16.67 ms | | | | |

![E4 - the state the gameplay samples ran in: the ball in the air, ten jacks to pick from, the count and the score live.](../Week_17/Evidence/E4_match_running.png)

## 4. What the numbers mean

The control run is the most important row. It drives no gameplay at all and still allocates 9.53 KB
per frame. That allocation is the editor's own frame loop, not the game. Playing adds 0.16 KB per
frame on top of it - about ten bytes a frame at 60 fps, which is nothing a player could ever feel.

The CPU cost of the game is below the noise floor of the machine. Gameplay measured 1.68-1.69 ms
against a 1.71 ms control: the game costs less than the difference between two runs of the same idle
editor.

The headroom is roughly eight times the budget. 1.69 ms average and 2.24 ms at the 95th percentile
against 16.67 ms means the frame uses 10-13 % of what 60 fps allows on this desktop.

## 5. The one thing worth changing, and why it is not in this build

Reading the code next to the data, the only per-frame waste is the shadow pass: all ten jacks rewrite
their shadow transform every frame, including the long stretches of a round when nothing moves.

| Version | Shadow transform writes per second | Frame time |
|---|---|---|
| shipped | 600 (10 jacks x 60 fps) | 1.68-1.69 ms |
| gated on movement | 0 at rest, 145-156 while playing | 1.81-2.00 ms |

The second row is real and was measured: the gate removes 600 transform writes a second. It also did
not move the frame time - the control run in the same session went from 1.71 to 2.03 ms without
changing at all, which is the machine, not the code.

So it was not shipped. The release candidate is frozen, the freeze allows only defect corrections,
and a change with no measurable effect is not one. It is recorded, with its numbers, for the Week 18
submission build, where it costs nothing to take.

That is the useful lesson of the week: a change is not an optimisation because it looks like one. It
is an optimisation when the second measurement is better than the first, and here it was not.

## 6. Packaging

The module asks for the store format, so the release was built twice from the same source:

| | APK | AAB |
|---|---|---|
| File | `J1_Jackstone_1.0.0-rc1.apk` | `J1_Jackstone_1.0.0-rc1.aab` |
| Size | 44,773,592 bytes (42.70 MB) | 44,082,411 bytes (42.04 MB) |
| md5 | `99e7a86e9fb0f4ac1bea76e22562faa6` | `4ecac9af8d62c45dc7a60612c1c604e3` |
| Entries | 415 | 424 |
| Proof of format | `classes.dex` and `AndroidManifest.xml` at the root | `BundleConfig.pb`, `base/dex/classes.dex`, `base/manifest/AndroidManifest.xml` |
| Native libraries | `lib/armeabi-v7a`, `lib/arm64-v8a` | `base/lib/armeabi-v7a`, `base/lib/arm64-v8a` |

Both carry 1.0.0-rc1, version code 7, `com.mauricio.jackstone`, IL2CPP, minimum SDK 26 and portrait.
The bundle build ran with 0 errors and 0 warnings; the APK build had two warnings, both URP terrain
shaders that a phone build drops.

![E6 - the paused state, where a run is recorded if the player leaves; the pause panel is one of the four screens the release added.](../Week_17/Evidence/E6_pause_panel.png)

## 7. Regression after the work

`Evidence/regression_scatter.log` is the full rules suite re-run after the profiler and the
editor-only counter were added: 59 passed, 0 failed. The counter compiles out of the player
(`#if UNITY_EDITOR`), so the APK and the AAB contain exactly the code the tag names.

The usability audit was not re-run, because nothing it measures - text, colour, button size, motion -
changed.

## 8. What is not proven

- No GPU measurement. Editor play mode has no GPU timing, and the frame is likely GPU-bound on a
  phone because of fill rate at 1080 x 1920. The CPU headroom says nothing about that.
- No device. `adb devices` is empty, so neither artefact has run on hardware.
- The desktop numbers do not transfer. A 2 GB phone will be several times slower than a Ryzen 5 and a
  GTX 1070; the useful number from here is the shape of the cost, not its size.
- The AAB has never been through Play. It is structurally a bundle (it has `BundleConfig.pb` and no
  root dex), but only an upload would prove it is accepted.

## 9. How to reproduce

1. Open the project in Unity 6000.6.0f1 and open `Assets/Scenes/Jackstone.unity`.
2. Press Play, then Tools > Week 16 > Run Performance Capture. It writes one CSV per frame set into
   `Evidence/raw_csv/` and the summary into `Evidence/perf_summary.txt`, then stops the game. The raw
   CSVs are regenerable and are not kept in the repository; every number quoted here comes from the
   summaries, which are.
3. Tools > Week 17 > Build Release Candidate APK and Build Release Candidate AAB write the two
   artefacts and their md5s into `Evidence/`.
4. Tools > Jackstone > Run Scatter Checks re-runs the 59-check regression.

## 10. References

- Unity Technologies. ProfilerRecorder API and Profiler markers manual pages.
- Unity Technologies. Building and distributing for Android - APK and AAB formats.
- Android Developers. Application bundles and APK structure.
- World Wide Web Consortium. (2023). Web Content Accessibility Guidelines 2.2, for the contrast
  budget kept from Week 14.
