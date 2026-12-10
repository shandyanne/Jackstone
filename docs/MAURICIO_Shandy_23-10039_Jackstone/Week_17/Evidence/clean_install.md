# Clean install on the target device: BLOCKED

## What was run

```
adb version
Android Debug Bridge version 1.0.41
Version 36.0.0-13206524
Installed as C:\Program Files\Unity\Hub\Editor\6000.6.0f1\Editor\Data\PlaybackEngines\AndroidPlayer\SDK\platform-tools\adb.exe

adb devices
List of devices attached

```

`adb` is the Android SDK shipped with this Unity installation. The device list is empty: there is no
handset, tablet or emulator attached to this machine, so the module's install-and-run checkpoint is
**BLOCKED**, not passed.

## What stands in for each device check

| Device check | What is recorded instead | Strength |
|---|---|---|
| The package installs | The build report says `Succeeded`; the archive is inspected for `AndroidManifest.xml` and `classes.dex` | build-verified, not install-verified |
| The game launches | The same scene runs in Unity play mode from the same source | editor evidence |
| The title screen shows the version | `E1_title_release.png` | editor evidence |
| Touch controls work | The rules suite drives the same input entry points the pointer uses | simulated input, not a thumb |
| Frame rate on a low-end phone | Nothing measured; the scene is deliberately small (one ball, ten jacks, one canvas, no shadows, no post-processing) | argument, not measurement |

## How a reviewer can close the gap in about two minutes

```
adb install -r "docs/MAURICIO_Shandy_23-10039_Jackstone/Week_17/J1_Jackstone_1.0.0-rc1.apk"
adb shell am start -n com.mauricio.jackstone/com.unity3d.player.UnityPlayerActivity
```

Expected: the title screen reading `v1.0.0-rc1` at the bottom, then HOW TO PLAY, CREDITS, a run with a
scatter throw, an ending, PAUSE, and EXIT.
