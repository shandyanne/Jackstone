# Jackstone (Jacks)

An individual thematic mobile game for **MOBILE DEV 002 Advanced Mobile Application Development, Module 5**.

| | |
|---|---|
| Student | Shandy Mauricio (23-10039) |
| Game title | Jackstone, displayed in game as **JACKS** |
| Theme | Philippine Games and Sports |
| Platform | Android (portrait), also runs in the Unity editor and on Windows |
| Engine | Unity 6000.6.0f1, Universal Render Pipeline 17.6.0, Input System 1.20.0, uGUI 2.6.0 |
| Build | 0.3.0 (Android version code 3), IL2CPP, ARMv7 + ARM64, minimum SDK 26 |
| Application id | `com.mauricio.jackstone` |
| Repository | https://github.com/shandyanne/Jackstone |
| Branch and tag | `main`, tag `v0.3` (Week 13). Previous accepted build: `e9ca45c`, tag `v0.2` |

## What the game is

Jackstone is the Filipino street game played with a small ball and ten jacks. The player tosses
the ball, picks up jacks from the ground with one hand and catches the ball after it bounces.
The game runs Ones, Twos, Threes and so on to Tens: round 1 asks for one jack, round 10 for all ten.

## How to install and run

**In the editor:** open the project in Unity 6000.6.0f1, open `Assets/Scenes/Jackstone.unity`
and press Play. The UI is built at runtime, so no scene setup is needed.

**On Android:** File > Build Settings > Android > Build (or Build And Run) with the device
connected. The project already carries the Android player settings above; Android Build Support
with the SDK, NDK and OpenJDK modules must be installed with the editor.

There is no APK in this repository: build artefacts are ignored by `.gitignore` because they can be
rebuilt from the tracked source. This is listed again under known limitations.

## Controls

| Action | Input |
|---|---|
| Toss the ball | Swipe up, or tap anywhere on the ground |
| Pick up jacks | Tap a jack, or drag across several jacks |
| Catch the ball | Tap anywhere once the required jacks are in the hand |
| Profile | **PROFILE** on the title screen |

## Rules

- Ten rounds: Ones (1 jack) up to Tens (10 jacks). Each round: toss, grab that number, catch.
- Catching before the required number is in the hand fails the round.
- Letting the ball touch the ground, or losing it, fails the round.
- A clear is worth 100 points plus a speed bonus of up to 90; a miss costs 25.
- The best score, the number of runs and the five best runs are kept in the on-device profile.

## Where the player data lives

The profile is a signed JSON file inside the app's own sandbox:

- Android: `/data/user/0/com.mauricio.jackstone/files/Jacks/profile.json`
- Windows editor: `%USERPROFILE%/AppData/LocalLow/Shandy Mauricio/Jackstone/Jacks/profile.json`

It is read and written only by `Assets/Scripts/Core/PlayerProfile.cs`. Nothing is uploaded: the game
has no account, no network calls and no analytics. **RESET** in the profile panel erases the file.

## Known limitations

- No Android APK is committed; the build settings are recorded and the build can be produced from the source.
- No pause or settings screen yet (planned with the Week 14 usability work).
- The profile signature proves the save was written by this install; it is integrity, not encryption.
- Tested in the editor at 1080x1920 and on desktop; on-device testing on a low-end phone is still open.
- The sky is a flat camera colour rather than a skybox, and shadows are off for mobile cost.

## Credits

All code, scene setup, materials and audio in this project are original work for this course, except
where noted in `docs/MAURICIO_Shandy_23-10039_Jackstone/Week_13/Mauricio_Shandy_PT5.md` (responsible
development record). The rules follow the traditional jackstone rules described in the course reading
and in the Britannica entry on jacks.
