# JACKS - Technical Documentation

| | |
|---|---|
| Game | JACKS, a Jackstone game |
| Author | Shandy Anne Mauricio, 23-10039 |
| Course | MOBILE DEV 002 - Advanced Mobile Application Development, Module 5 |
| Theme | Philippine Games and Sports |
| Release candidate | 1.0.0-rc1, Android version code 7 |
| Engine | Unity 6000.6.0f1, Universal Render Pipeline 17.6.0, Input System 1.20.0, uGUI 2.6.0 |
| Target | Android, portrait, IL2CPP, ARMv7 + ARM64, minimum SDK 26 |

## 1. Concept and theme

Jackstone is a Filipino street game played with ten small stones or jacks and one ball. The ball is
tossed, the player picks a set number of jacks off the ground before the ball comes down, and the
count rises from one to ten. JACKS keeps that loop and nothing else: one scene, ten jacks, one ball,
and the count climbing from ONES to TENS.

The three things the theme requires, and where they live in the code:

| Theme rule | Why it matters | Where it is implemented |
|---|---|---|
| You throw the jacks once and live with where they land | The real game is decided by a scatter you do not get to redo | `GameManager.BeginScatterPhase`, `StoneSelector.CaptureLayout` / `RestoreLayout` |
| The count climbs one, two, three, up to all ten | The escalation is the game | `Assets/Resources/` stage assets, `GameManager.RequiredJacks` |
| You catch the ball after one bounce, with the jacks in your hand | The timing and the count are one action | `BallController.Toss` / `OnCollisionEnter`, `GameManager.TryCatch` |

## 2. Architecture

One scene, `Assets/Scenes/Jackstone.unity`, built by the editor tool `JackstoneSceneBuilder`. The
scene holds the camera, the directional light, the ground, ten jacks, the ball and a single `Game`
object. Everything else is created at runtime.

```
Game (GameObject)
 |-- GameManager        the only rules authority; owns the state machine and the score
 |-- UIManager          builds the whole canvas in Awake(): HUD, title, result, profile, how-to, credits, pause
 |-- AudioManager       five synthesised cues, no audio files
 |-- PointerInput       Input System pointer -> toss, flick, grab, catch
 `-- RuntimeBootstrap   target frame rate 60, vsync off, screen never sleeps

Ball (Rigidbody + SphereCollider)      -> BallController, BlobShadow
Jacks (10 x StoneView)                 -> StoneSelector on the parent
Main Camera (fixed, 45-60 degrees)     -> one angle for the whole game
```

There is no scene switching, no prefab instancing during play and no addressables. The ten jacks are
created once and reused for the whole session.

### State machine

`GameState` is the contract between the rules and the input:

```
Menu -> Scatter -> ScatterFlight -> Ready -> Toss -> Pickup -> Catch -> Result -> Ready (next round)
  ^        |                          |         |
  |        +--------------------------+---------+--> Paused (freeze, resume to the state it left)
  |                                      |
  +--------------------------------------+-----------------------------------> GameComplete
```

- **Scatter / ScatterFlight** - one flick per run; the ball is lobbed, hits the pile and pushes the
  jacks. When they settle the layout is captured and physics is switched off.
- **Ready** - the ball is in the hand, the round is armed.
- **Toss / Pickup** - the ball is in the air; `Pickup` starts at the apex so the grab window is the
  descent, not the climb.
- **Result** - the round is over; `Advance()` either retries the same ground or moves to the next
  stage.
- **Paused** - `Time.timeScale = 0`; the state it came from is remembered and restored.

`PointerInput` refuses every gesture outside the states that own it, so a tap during `Result` cannot
toss the ball, and a tap during `Paused` is consumed by the pause panel.

## 3. Scripts

| Script | Responsibility | Notable members |
|---|---|---|
| `GameManager` | Rules, score, stages, pause and exit, profile writes | `BeginToss`, `TryCatch`, `FailRound`, `Advance`, `Retry`, `PauseGame`, `ResumeGame`, `RestartRun`, `QuitToTitle`, `QuitApplication` |
| `BallController` | Toss physics, bounce counting, apex and ground events, the scatter lob | `Toss(power)`, `Flick(direction, power)`, `CatchToHand`, `ResetToHand`, `BounceCount` |
| `StoneSelector` | Scatter impulse, grab by raycast, touch fault, layout capture and restore | `TryGrabAt`, `TryGrabIndex`, `ApplyScatterImpulse`, `CaptureLayout`, `RestoreLayout`, `ClampAndFreeze` |
| `StoneView` | One jack: its shadow, its pop animation, its position | `SyncShadow`, `Halt` |
| `UIManager` | The whole canvas, built in code | `ShowMenu`, `ShowHud`, `ShowResult`, `ShowProfile`, `ShowHowTo`, `ShowCredits`, `ShowPause` |
| `PlayerProfile` | Signed local save, best-run board, name rules | `Load`, `Save`, `SetName`, `RecordRun`, `ResetProfile`, `ComputeSignature` |
| `PointerInput` | Translates pointer frames into the four gestures | `Begin`, `Track`, `Release` |
| `AudioManager` / `SfxSynth` | Five cues generated at startup | `Play(Sfx)` |
| `Strings` | Every user-facing string, in one table | `Get(key)` |

No script calls `Find` or `GetComponent` in `Update`; references are resolved in `Awake` and `Start`,
and the UI is built once.

## 4. Data

| Asset | Fields | Why it is data |
|---|---|---|
| `StageData` (10 assets in `Assets/Resources/`) | `stageNumber`, `stageName`, `requiredJacks`, `gravityScale`, `tossApex` | Difficulty tuning without touching code |
| `BallData` (light, medium, heavy) | `mass`, `bounciness`, `pushStrength`, `flickSpeed` | The scatter grows with the ball; a ball picker is the next feature |
| `BallCatalog`, `StageCatalog` | ordered lists loaded from `Resources` | One lookup at startup, no scene references to keep in sync |

## 5. Game rules as implemented

| Rule | Implementation |
|---|---|
| Ten rounds, ONES to TENS | `StageCatalog` with `requiredJacks` 1..10 |
| One scatter per run | `GameManager.StartGame` calls `BeginScatterPhase`; `Advance` and `Retry` call `ResumeRound`, which restores the captured layout |
| A weak flick is a hard run | `StoneSelector.ApplyScatterImpulse(impact, power, pushStrength)`; the spread is rated Mahina / Ayos / Mahusay |
| One bounce allowed, the second fails | `BallController.OnCollisionEnter` counts bounces; the second raises `Grounded` and `FailRound` |
| Wrong count fails | `TryCatch` compares `GrabCount` with `RequiredJacks`; a catch before the count is `FailRound("early")` |
| Touch fault | `StoneSelector.TryGrabAt` rejects a jack within `GameManager.TouchDistance` (0.34 m) of another |
| Score | 100 per clear, speed bonus up to 90, scatter bonus 10-30 in round one, -25 per miss |
| Abandoned runs are recorded | `RecordAbandonedRun` calls `PlayerProfile.RecordRun(false, ...)` from pause and quit |

## 6. Save data

The profile is a JSON document in `Application.persistentDataPath`:

```
{ schema, name, runs, clears, misses, best, lastUtc, board[], sig }
```

- `sig` is a SHA-256 over the payload with a 16-byte salt stored in `PlayerPrefs` for this install.
- A mismatch, a JSON parse failure or a schema newer than the build is refused: the file is moved to
  `profile.json.bad` and the game continues with defaults.
- The name is sanitised (control characters and repeated spaces removed) and capped at 16 characters.
- The five best runs are ordered by score, then by the faster time.
- A pre-profile build's `PlayerPrefs` best score is migrated once.

The save is tamper-evident, not encrypted: a determined player can still edit it, because the salt
lives on the same phone. Nothing is uploaded and no permission is requested.

## 7. Controls

| Gesture | Handled by | Guarded by |
|---|---|---|
| Drag back / release, or tap, to flick the ball | `PointerInput.ReleaseFlick` | `State == Scatter` |
| Swipe up, or tap, to toss | `PointerInput.Release` / `Toss` | `State == Ready` |
| Tap or drag across jacks | `PointerInput.Begin` / `Track` -> `StoneSelector.TryGrabAt` | `GameManager.CanGrab` |
| Tap anywhere to catch | `PointerInput.Begin` once the count is met | `State == Toss or Pickup` |
| PAUSE, RESUME, RESTART RUN, QUIT TO TITLE | uGUI buttons | `GameManager.CanPause` |

## 8. Setup, run and build

1. Open the project with Unity 6000.6.0f1. The scene is `Assets/Scenes/Jackstone.unity`.
2. Press Play. The canvas builds itself; no scene wiring is needed.
3. Editor menu items used for the evidence:
   - `Tools > Jackstone > Run Scatter Checks` (play mode) - the 59 rules checks.
   - `Tools > Week 13 > Run Data Checks` (edit mode) - the 15 save checks.
   - `Tools > Week 14 > Run Usability Audit` (play mode) - the accessibility measurements.
   - `Tools > Week 17 > Capture Release Screenshots` (play mode) - E1 to E6.
   - `Tools > Week 17 > Apply Release Candidate Settings` and `Build Release Candidate APK`.
4. The Android build writes `Builds/J1_Jackstone_1.0.0-rc1.apk` and records its size and md5 in
   `Evidence/build_status.txt`.

The editor tools live in `Assets/Editor/`, so Unity excludes them from the player build. They used
to sit in `Assets/EditorTools/`, which Unity does not treat as an editor folder; the first Android
build of this release failed with 25 compiler errors because of it (DEF-17-01).

## 9. Testing

| Suite | What it covers | Result |
|---|---|---|
| 59 play-mode rules checks | scatter, rating, layout, toss, bounce, grab, catch, counts, pause-free rules | 59 passed, 0 failed |
| 15 save checks | fresh load, sanitisation, signature, tamper, corrupt JSON, schema, board order, reset, migration | 15 passed, 0 failed |
| Usability audit | tap targets, text contrast, button sizes, motion, colour use, one-handed reach | every measured item passes |
| Six release screenshots | title, how-to, credits, a round, a result, the pause panel | `Evidence/E1`-`E6` |

The checks drive the real game objects and assert on state, score and object identity, so they fail
when the rules change rather than when the wording changes.

## 10. Performance

| Choice | Effect |
|---|---|
| One scene, one canvas, no realtime shadows, no post-processing | draw calls stay in the tens |
| Physics only on the ball and, during the scatter, the jacks | the simulation is idle for most of a round |
| Jacks are frozen (kinematic) once the scatter settles | no solver cost while the player aims |
| UI built once at runtime, no layout groups | no per-frame rebuilds |
| Audio synthesised into clips at startup, no files | small build, no decode cost |
| Target frame rate 60, vsync off | consistent pacing on a phone |

## 11. Limitations

- Nothing here was measured on a phone. Every runtime figure comes from Unity play mode on a Windows
  machine at 1080 x 1920.
- One save per install, tamper-evident but not encrypted.
- No ball picker: the light and heavy balls exist as data and are never offered.
- No leaderboard, no daily challenge, no accounts.

## 12. Credits and licences

- Design, code and art: Shandy Anne Mauricio.
- Engine: Unity 6000.6.0f1 with the Universal Render Pipeline, under the Unity Personal licence.
- UI: uGUI 2.6.0 and the Input System 1.20.0, both Unity packages.
- Audio: synthesised at runtime by `SfxSynth`; no third-party clips.
- Meshes, materials and the blob shadows are generated in the project; no external art or fonts.
