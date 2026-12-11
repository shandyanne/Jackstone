# Jackstone (Jacks)

An individual thematic mobile game for **MOBILE DEV 002 Advanced Mobile Application Development, Module 5**.

| | |
|---|---|
| Student | Shandy Mauricio (23-10039) |
| Game title | Jackstone, displayed in game as **JACKS** |
| Theme | Philippine Games and Sports |
| Platform | Android (portrait), also runs in the Unity editor and on Windows |
| Engine | Unity 6000.6.0f1, Universal Render Pipeline 17.6.0, Input System 1.20.0, uGUI 2.6.0 |
| Build | 1.0.0 (Android version code 8), IL2CPP, ARMv7 + ARM64, minimum SDK 26 |
| Application id | `com.mauricio.jackstone` |
| Repository | https://github.com/shandyanne/Jackstone |
| Branch and tag | `main`, tag `v1.0.0` (final submission). Earlier builds: `v1.0.0-rc1`, `v0.5` (usability and accessibility), `v0.4.1`, `v0.4`, `v0.3` (Week 13), `v0.2`, `v0.1` |

## What the game is

Jackstone is the Filipino street game played with a small ball and ten jacks. A run opens with one
scatter: the player lobs the ball into the pile, and the jacks spread the way a real throw would
spread them. Those spots stay for the whole run; the player then tosses the ball, picks up jacks from
the ground with one hand and catches the ball after one bounce. The game runs Ones, Twos, Threes and
so on to Tens: round 1 asks for one jack, round 10 for all ten.

## What it looks like

All six from the 1.0.0 build, captured at 1080 x 1920 in portrait.

| Title screen | How to play |
|---|---|
| <img src="docs/MAURICIO_Shandy_23-10039_Jackstone/Week_18/Evidence/S1_title.png" width="300" alt="Title screen showing JACKS and v1.0.0"> | <img src="docs/MAURICIO_Shandy_23-10039_Jackstone/Week_18/Evidence/S2_how_to_play.png" width="300" alt="How to play screen"> |
| PLAY, PROFILE, HOW TO PLAY, CREDITS, EXIT, and the version line. | Every rule on one screen. |

| Credits | A round in progress |
|---|---|
| <img src="docs/MAURICIO_Shandy_23-10039_Jackstone/Week_18/Evidence/S3_credits.png" width="300" alt="Credits screen"> | <img src="docs/MAURICIO_Shandy_23-10039_Jackstone/Week_18/Evidence/S4_round.png" width="300" alt="A round in progress on stage ONES"> |
| Author, course and theme. | Stage ONES: the ball is up, the count and the score are live. |

| Round clear | Pause |
|---|---|
| <img src="docs/MAURICIO_Shandy_23-10039_Jackstone/Week_18/Evidence/S5_round_clear.png" width="300" alt="Round clear screen"> | <img src="docs/MAURICIO_Shandy_23-10039_Jackstone/Week_18/Evidence/S6_pause.png" width="300" alt="Pause panel"> |
| The round is bagged and the next stage unlocks. | RESUME, RESTART RUN, QUIT TO TITLE. |

## How to install and run

**In the editor:** open the project in Unity 6000.6.0f1, open `Assets/Scenes/Jackstone.unity`
and press Play. The UI is built at runtime, so no scene setup is needed.

**On Android:** File > Build Settings > Android > Build (or Build And Run) with the device
connected. The project already carries the Android player settings above; Android Build Support
with the SDK, NDK and OpenJDK modules must be installed with the editor.

There is no APK in this repository: build artefacts are ignored by `.gitignore` because they can be
rebuilt from the tracked source. The 1.0.0 pair sits untracked on the build machine inside
`docs/MAURICIO_Shandy_23-10039_Jackstone/Week_18/` — APK 44,172,304 bytes, md5 `950bda15…`, and bundle
44,082,885 bytes, md5 `d840be74…` — beside the build record that documents them.

## Controls

| Action | Input |
|---|---|
| Scatter the pile | Drag toward the pile and release; the aim line and power meter show the flick |
| Toss the ball | Swipe up, or tap anywhere on the ground |
| Pick up jacks | Tap a jack, or drag across several jacks |
| Catch the ball | Tap anywhere once the required jacks are in the hand |
| Profile | **PROFILE** on the title screen |

## Rules

- One scatter per run, at the start. Each round after it: toss, grab that number, catch - on the
  spots the jacks landed on. A retry keeps the same spots; start a new run to throw again.
- Ten rounds: Ones (1 jack) up to Tens (10 jacks).
- The scatter is rated Mahina (weak), Ayos (good) or Mahusay! (great) from how widely the jacks land.
  A wide, even spread is easier to play; a tight clump is not.
- A tap on a jack counts as the catch once the required number is in the hand, so the jacks lying
  on the floor never block the catch.
- Two jacks within 0.34 m of each other are a touch fault: picking one up fails the round.
- Catching before the required number is in the hand fails the round.
- The ball may bounce once: catching it after that bounce is allowed. A second bounce, or losing
  the ball, fails the round.
- A clear is worth 100 points plus a speed bonus of up to 90 plus 10 to 30 for the scatter; a miss costs 25.
- The best score, the number of runs and the five best runs are kept in the on-device profile.

## Ball stats

The ball is a data asset (`Assets/Scripts/Data/BallData.cs`) held in
`Assets/Resources/BallCatalog.asset`. Three are defined - Light (0.14 mass, 0.75 push), Medium
(0.20 mass, 1.00 push, the default) and Heavy (0.32 mass, 1.35 push) - and the medium ball is the
one in play. Add a ball with **Create > Jackstone > Ball Data** and drop it into the catalogue.

## Where the player data lives

The profile is a signed JSON file inside the app's own sandbox:

- Android: `/data/user/0/com.mauricio.jackstone/files/Jacks/profile.json`
- Windows editor: `%USERPROFILE%/AppData/LocalLow/Shandy Mauricio/Jackstone/Jacks/profile.json`

It is read and written only by `Assets/Scripts/Core/PlayerProfile.cs`. Nothing is uploaded: the game
has no account, no network calls and no analytics. **RESET** in the profile panel erases the file.

## Known limitations

- No Android APK is committed; the 1.0.0 pair sits untracked in `Week_18/` and rebuilds from the source.
- Both 1.0.0 artefacts are debug-signed: they install and run, but they cannot be published until a
  release keystore exists. The app icon is still Unity's default.
- No settings or ball-selection screen: the light and heavy balls exist as data but cannot be chosen in play.
- The profile signature proves the save was written by this install; it is integrity, not encryption.
- Tested in the editor at 1080x1920 and on desktop. No phone has ever been attached, so running on a
  low-end handset is still open.
- The bundle declares `android.permission.INTERNET` although the game makes no network calls; it comes
  from Unity's automatic Android internet-access setting.
- Eight open items are tracked in
  `docs/MAURICIO_Shandy_23-10039_Jackstone/Week_18/Mauricio_Shandy_Open_Items.md`.
- The sky is a flat camera colour rather than a skybox, and shadows are off for mobile cost.
- The scatter uses real physics, so the same flick can land a few centimetres apart between runs.
- A bad scatter stays for the whole run, which is the rule of the game but also a hard start.

## Credits

All code, scene setup, materials and audio in this project are original work for this course, except
where noted in `docs/MAURICIO_Shandy_23-10039_Jackstone/Week_13/Mauricio_Shandy_PT5.md` (responsible
development record). The rules follow the traditional jackstone rules described in the course reading
and in the Britannica entry on jacks.

## Documentation

- `docs/MAURICIO_Shandy_23-10039_Jackstone/Week_13/` - Week 13 package (SA5, PT5, reflection) and
  its evidence, including the play-mode check log.
- `docs/MAURICIO_Shandy_23-10039_Jackstone/Release_0.4/` - what the scatter phase does, with six
  screenshots and the 59-check scatter log.
- `docs/MAURICIO_Shandy_23-10039_Jackstone/Week_14/` - the usability and accessibility package (SA6,
  PT6, reflection) with the measured audit log and four screenshots.
- `docs/MAURICIO_Shandy_23-10039_Jackstone/Week_15/` - the AS3 milestone package: the milestone
  record and the reflection (markdown and PDF) with six screenshots and the scatter, profile
  and usability logs behind every number it quotes.
- `docs/MAURICIO_Shandy_23-10039_Jackstone/Week_17/` - the release candidate: PT7, the technical
  documentation, the user guide, the evidence index, the signed reflection, and the build, freeze,
  readiness, issue and secret-scan evidence, with six release screenshots.
- `docs/MAURICIO_Shandy_23-10039_Jackstone/Week_16/` - the performance and packaging activity: the
  profiling harness, the uncapped capture and control run, the bottleneck table, the 59-check
  regression, and the `.aab` bundle built beside the APK.
- `docs/MAURICIO_Shandy_23-10039_Jackstone/Week_18/` - the final build: the build record, the store
  listing, the AS3 final performance record and the signed reflection, with the 1.0.0 APK and bundle,
  six portrait screenshots, and the regression and audit logs the documents quote.
