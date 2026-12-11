# Final Build Record — JACKS 1.0.0

| | |
|---|---|
| Student | Shandy Anne Mauricio, 23-10039 |
| Game | JACKS, a Jackstone game |
| Theme | Philippine Games and Sports |
| Release | 1.0.0, Android version code 8, tag `v1.0.0` |
| Engine | Unity 6000.6.0f1, URP 17.6.0 |
| Built | 11 December 2026, on Windows, Android build target |

## 1. The two artefacts

| | APK | App bundle |
|---|---|---|
| File | `J1_Jackstone_1.0.0.apk` | `J1_Jackstone_1.0.0.aab` |
| Bytes | 44,172,304 (42.13 MB) | 44,082,885 (42.04 MB) |
| md5 | `950bda15c02104f8e8a006d13177b994` | `d840be74cf7bc6d1e5b67de932484e8c` |
| Entries | 413 | 424 |
| Format proof | `AndroidManifest.xml` and `classes.dex` at the archive root | `BundleConfig.pb`, `base/manifest/AndroidManifest.xml`, `base/dex/classes.dex` |
| Native libraries | `lib/armeabi-v7a`, `lib/arm64-v8a` | `base/lib/armeabi-v7a`, `base/lib/arm64-v8a` |
| Build report | Succeeded, 0 errors, 0 warnings, 182 s | Succeeded, 0 errors, 0 warnings, 211 s |

Both were built from the same source in the same session, by `Assets/Editor/Week18Release.cs`, which
writes `Evidence/build_apk_status.txt` and `Evidence/build_aab_status.txt` as it goes. Those two files
are the raw build reports; this document is the reading of them.

## 2. Player settings at build time

| Setting | Value |
|---|---|
| Product name | Jackstone |
| Bundle version | 1.0.0 |
| Version code | 8 (rc1 was 7) |
| Application id | `com.mauricio.jackstone` |
| Company | Shandy Mauricio |
| Scripting backend | IL2CPP |
| Architectures | ARMv7 and ARM64 |
| Minimum SDK | 26 (Android 8.0) |
| Target SDK | Auto (highest installed) |
| Orientation | Portrait |
| Scene | `Assets/Scenes/Jackstone.unity` |
| Development build | off |
| Build app bundle | on for the `.aab` only, restored to off afterwards |

## 3. What changed since the release candidate

`v1.0.0-rc1` was built from a frozen tree in Week 17. Week 18 unfreezes it for one reason: the
optimisation measured in Week 16 now goes in.

| Change | Evidence it is real |
|---|---|
| Shadow sync is gated on movement in `Assets/Scripts/Stones/StoneView.cs` | Week 16 measured 600 transform writes a second with the gate off and 0 at rest with it on |
| Version raised 1.0.0-rc1 → 1.0.0, code 7 → 8 | `PlayerSettings`, visible as `v1.0.0` on the title screen in `S1_title.png` |
| Editor-only probe code and the failed Game view helper removed | compile clean; nothing in the player is affected by editor code |

Nothing else moved. The rules, the UI layout, the ten jacks, the stages, the profile and the audio are
byte-for-byte the same game that passed Week 17. That is deliberate: a final build is the wrong place
to also change how the game plays.

## 4. The old artefact for comparison

| | rc1 (Week 17) | 1.0.0 (this build) |
|---|---|---|
| APK bytes | 44,773,592 | 44,172,304 |
| APK md5 | `99e7a86e9fb0f4ac1bea76e22562faa6` | `950bda15c02104f8e8a006d13177b994` |
| AAB bytes | 44,082,411 | 44,082,885 |
| Version / code | 1.0.0-rc1 / 7 | 1.0.0 / 8 |

The rc1 tag stays where it is. Week 18 adds a tag; it does not move one.

## 5. Regression on the final build

| Check | Result |
|---|---|
| Rules suite (`Evidence/regression_scatter.log`) | 59 passed, 0 failed |
| Usability and accessibility audit (`Evidence/audit_usability.log`) | 0 failures; six HUD texts at 5.03:1 to 9.06:1 against a 4.5:1 AA floor; tap targets 210–255 px on a 1080x1920 canvas |
| Compile | clean |

Both were run in play mode at 1080x1920 on the source that produced these two files, not on an earlier
tree.

## 6. What this record cannot prove

- **Neither artefact has run on a phone.** `adb devices` is still empty, so every runtime statement in
  this package comes from the editor.
- **The bundle has never been through Play.** It is structurally a bundle — it has `BundleConfig.pb`
  and no root dex — but only an upload proves the store accepts it.
- **No signing key is stored in the repository.** Both artefacts are debug-signed, which is enough to
  install and test, not enough to publish. A release keystore is the one piece of Week 18 that has to
  be created outside the project.
