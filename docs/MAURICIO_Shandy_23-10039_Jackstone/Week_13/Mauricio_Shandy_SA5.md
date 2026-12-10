# SA5 - Theme, Player, and Advanced Game-Integration Analysis

| | |
|---|---|
| Game | Jackstone (displayed as **JACKS**) |
| Student | Shandy Anne Mauricio, 23-10039 |
| Course | MOBILE DEV 002 Advanced Mobile Application Development, Module 5 |
| Theme | Philippine Games and Sports |
| Week | 13 - Secure Player Data and Responsible Development |
| Build | 0.3.0, Unity 6000.6.0f1, URP 17.6.0, Input System 1.20.0 |
| Target | Android portrait, IL2CPP, ARMv7 and ARM64, minimum SDK 26, `com.mauricio.jackstone` |
| Repository | https://github.com/shandyanne/Jackstone, branch `main`, tag `v0.3` |
| Previous accepted build | `e9ca45c`, tag `v0.2` |

## 1. The game in one paragraph

Jackstone is the Filipino street game played with a small ball and ten jacks. A turn is one toss:
the ball goes up, the player takes jacks off the ground with the free hand, and the ball is caught
after it bounces. The count escalates. Round 1 (Ones) asks for one jack, round 2 (Twos) for two,
and so on to round 10 (Tens) which asks for all ten at once. Missing the ball, catching too early,
or letting the ball reach the ground ends the round and the player tries the same round again.
A clear is worth 100 points plus a speed bonus of up to 90, a miss costs 25, and the best score
is kept between sessions.

![Figure 1 - a round of Ones in the running game: the ball at its apex, ten six-pronged jacks on the ground, the grab hint on screen, and the score and best score in the HUD. Captured at 1080x1920 from the built scene.](Evidence/G1_gameplay_toss.png)

## 2. Theme-to-Mechanics Justification

The theme is Philippine Games and Sports, and the game is one specific traditional game rather than
a themed skin. Every mechanic is the street game's own rule:

| Element of the tradition | Mechanic in this build | Where it lives in the code |
|---|---|---|
| A ball is thrown up and must be caught before it lands | A physical toss whose apex and fall are read by the player; catching is a tap | `BallController`, `GameManager.TryCatch` |
| Jacks are taken from the ground with one hand while the ball is in the air | Drag or tap jacks during the flight; the count is checked at the catch | `StoneSelector`, `GameManager.RegisterGrab` |
| The count escalates one step per turn up to ten "in one" | Ten `StageData` rounds, Ones to Tens, `requiredJacks` 1 to 10 | `Assets/ScriptableObjects/Stages/Ones..Tens.asset` |
| The game gets harder as the count grows | Gravity scale falls from 1.0 to 0.3 across the rounds, so the ball hangs longer but the count to collect grows faster than the time | `StageData.gravityScale` |
| A missed ball or a wrong grab forfeits the turn, not the game | Fail the round, retry it; score is docked, progress is kept | `GameManager.FailRound`, `GameManager.Retry` |
| The set is the game: ten small objects on the ground | Ten six-pronged jacks scattered on a soft lavender ground, plus the blue ball | `Assets/Meshes/JackMesh.asset`, `JackstoneSceneBuilder` |

What this rules out is worth saying too. There is no timer boss, no power-up and no currency, because
none of those exist in the street game. The only "meta" layer is the profile, and it records the
same things a child would keep track of: how many games were finished, how many were cleared, and
the best runs.

## 3. Target player

**Primary player.** A Filipino player aged roughly 8 to 14 who has played jackstone, or who has seen
it played, on a low-end Android phone (2 GB RAM class) in short breaks. The player holds the phone
in one hand and plays with the other thumb, standing up or sitting in a jeepney queue.

**Secondary player.** An adult who played the game as a child and wants two minutes of nostalgia.
This player does not need a tutorial for the rules, but does need the throw to look right.

What that player needs, translated into requirements:

| Player need | Requirement it produced | Status in build 0.3.0 |
|---|---|---|
| The toss must be readable | Ball apex height fixed per round, blob shadow under the ball so its height and landing point are visible without a real shadow | Done (`tossApex` 2.35, `BlobShadow`) |
| The grab window must feel fair | The round is lost on the ball touching the ground, not on a hidden timer; catching is a deliberate tap, not automatic | Done |
| Small objects must be tappable | Jacks are 0.195 m across with generous colliders, and a drag sweeps several at once | Done, sizes still to be tested with real players in Week 14 |
| Progress must survive a closed app | Best score and run history in a saved profile | Done in this week |
| No account, no sign-up, no upload | Local profile with no network code | Done in this week |
| Short sessions | Ten rounds of roughly 6 to 12 seconds each, plus retries | Done |

**Stakeholders beyond the player.** The instructor needs evidence that the component works and
that the student can explain it; the app store needs a truthful data-safety statement; and the
player's parent needs to know that a child's typed name is not collected. All three point to the
same design decision in section 6.

## 4. Data inventory

This is the complete list of data the game creates, stores or transmits. It was produced by reading
every script in `Assets/Scripts` and `Assets/EditorTools` and by searching the project for
networking and cloud-backend references (the search is recorded in
`Evidence/secret_scan.txt`).

| Data item | Origin | Stored where | Who can read it | Deleted when |
|---|---|---|---|---|
| Display name (1-16 characters, typed by the player) | Profile panel text field | `profile.json`, payload `playerName` | The game only, inside the app sandbox | RESET, or uninstall |
| Runs started and finished | `GameManager.Advance` calling `PlayerProfile.RecordRun` | `profile.json`, `runs` | The game only | RESET, or uninstall |
| Runs cleared (all ten rounds) | Same call, `cleared` flag | `profile.json`, `clears` | The game only | RESET, or uninstall |
| Best score | `GameManager.WinRound` and `RecordRun` | `profile.json`, `bestScore` | The game only | RESET, or uninstall |
| Total misses | `RecordRun` | `profile.json`, `totalMisses` | The game only | RESET, or uninstall |
| Last played time (UTC, second precision) | `RecordRun` | `profile.json`, `lastPlayedUtc` | The game only | RESET, or uninstall |
| Five best runs: score, rounds reached, duration in ms, misses, UTC timestamp | `RecordRun` | `profile.json`, `topRuns` | The game only | RESET, or uninstall |
| Device salt: 16 random bytes, base64 | Generated on this device the first time a save is written | `PlayerPrefs` key `Jacks.ProfileSalt` | The game only | Never erased by RESET; erased on uninstall |
| Legacy best score from build 0.2 | `PlayerPrefs` key `Jacks.BestScore` | `PlayerPrefs`, read once | The game only | Never written again after the migration |
| Target frame rate, screen sleep policy | `RuntimeBootstrap` | Memory only | Nobody | Process end |

**Not collected, on purpose:** no account, no e-mail, no phone number, no advertising id, no device
identifier, no location, no contacts, no camera, no microphone, no analytics events, no crash
reports, and no network traffic of any kind. There is no third-party SDK in
`Packages/manifest.json`.

## 5. Player records and authorisation

There is no server, so "authorisation" means two smaller things:

1. **Ownership on the device.** The save is inside the app's private storage
   (`/data/user/0/com.mauricio.jackstone/files/` on Android), which other apps cannot read without
   root. One install has exactly one profile, and the profile panel is the only path to it.
2. **Resistance to hand editing.** The JSON envelope carries a SHA-256 signature over the payload
   (section 9). A player who edits the file in a rooted file manager is refused and the file is
   moved aside, so an edited score never becomes a "best score".

There is no second player on the device, so there is no cross-player access to prevent in this
version. Hot-seat two-player play is a post-launch item and would need per-player files, which is
recorded as a limitation.

## 6. Identity model decision

The module allows a proportionate choice between no account, a local profile, anonymous
authentication, e-mail authentication, or another approved approach. **I chose a local profile with
no account.**

Reasons, in the order they mattered:

- **The game is offline by design.** Nothing in the rules needs another player or a server, and the
  target device is a cheap phone that may be offline for long stretches.
- **The smallest attack surface is the one that does not exist.** No Firebase project, no API key, no
  `google-services.json`, no network permission to justify. Section 9 records a scan that finds no
  credential because there is no service to hold one.
- **The data is trivia, not identity.** A 16-character nickname and a score do not justify an
  account, an e-mail address or a password reset flow.
- **The reviewer can check it on any machine, offline.** The component's tests run in the editor with
  no device and no network, which is what the module's verification section asks for.

The cost of this decision is stated plainly: the profile does not follow the player to a new phone.
That is listed under limitations, and cloud save is the natural Week 14+ extension once a service
is approved.

## 7. Data-flow diagram

![Figure 2 - the Week 13 data-flow diagram: touch input to GameManager, GameManager to the profile store, the signed file and the device salt, and no network node at all. The vector original is Evidence/data_flow.svg.](Evidence/data_flow.svg)

In words:

```
touch input ──► GameManager ──► PlayerProfile.RecordRun ──► profile.json (app sandbox)
                     │                    ▲                        │
                     │                    │                        │
                     └──► UIManager ──────┘              PlayerPrefs: device salt
                              │                                     │
                              └──► profile panel (name, record, top 5)

                                        [no network node exists]
```

Two properties of that picture matter for the analysis:

- The only writer of `profile.json` is `PlayerProfile`. The UI never touches the file and never
  parses JSON; it reads the store's properties and calls `SetName`, `ResetProfile` and
  `RecordRun` through the panel's buttons.
- The salt is written once to `PlayerPrefs` and read on every save and load. It is never written to
  `profile.json`, so a copy of the file alone cannot be re-signed.

## 8. Integration plan

The profile had to join a game that already had a state machine, so it was integrated in four
places, each independently testable:

| Integration point | Change | Failure it could cause | Covered by |
|---|---|---|---|
| State machine | `GameState.Profile` added; `ShowProfile` only allowed from `Menu`, `CloseProfile` returns to `Menu` | A toss while the panel is open | Manual run; panel screenshots E1-E5 |
| Menu | `PROFILE` button under `PLAY` | Menu layout crowding | Screenshot E5 |
| End of a run | `GameManager.Advance` banks exactly one run when the tenth round is cleared | Double-counting a run | Check L13 |
| Best score | `WinRound` now writes through `PlayerProfile.SetBestScore`; the old `PlayerPrefs` value is migrated once | A player losing the 0.2 best score | Checks L1 and L12 |

What was deliberately **not** changed: the ball, the jacks, the input handling and the round rules.
Week 13 adds a record of play, it does not change play.

## 9. Security controls chosen

| Control | How it works in this build | What it stops | What it does not stop |
|---|---|---|---|
| Signed save | SHA-256 over `JsonUtility.ToJson(payload)` plus the device salt, compared with `StringComparison.Ordinal` | Editing `runs`, `bestScore` or the top-runs list in a file manager | Someone who can read `PlayerPrefs` and re-sign the file |
| Device-generated salt | 16 bytes from `RandomNumberGenerator`, base64, stored in `PlayerPrefs` on first save | A single key extracted from the APK being reused against every install | Root access to the device |
| Quarantine | A refused file is moved to `profile.json.bad` and the game starts on defaults | A corrupted or edited file crashing or silently loading | Loss of the player's own data if they hand-edit |
| Clamping after verification | Counts floored at 0, `clears` capped by `runs`, rounds capped at 10, durations capped at 10 minutes | An absurd record even if the signature somehow passes | Nothing else; clamping only narrows values |
| No secrets in source | No service exists, so no key exists; the salt is generated at runtime | Credential leakage | A future commit adding one (no pre-commit hook is configured) |
| Error surfacing | `PlayerProfile.LastError` is shown in the panel's status line and logged | Silent save failures | Disk-full behaviour beyond reporting the message |

## 10. Risks and mitigations

| Risk | Likelihood | Effect | Mitigation |
|---|---|---|---|
| Save file edited for an impossible score | Medium in a school project, low in the market | Leaderboard credibility | Signature plus quarantine |
| Save lost on update | Low | Player loses progress | Schema field, refuse-newer rule, quarantine instead of deleting a file that does not verify |
| Save write fails on a full device | Low | Silent loss | `Save()` returns false, `LastError` is surfaced in the panel |
| Wrong-count catch feeling unfair | Medium | Rage-quit | Round failure is explained in the result line and the round is retried, not reset |
| Small jacks hard to tap on a cheap phone | Medium | Frustration | Drag-to-sweep already exists; tap-target sizing is the first Week 14 task |
| Scope creep into accounts or cloud | Low | Nothing shipped | The identity model is fixed for this version and the extension is documented |

## 11. Limitations I am not hiding

- The signature is **integrity, not confidentiality**. The name and scores are readable by anyone who
  can read the app's private storage.
- The salt sits on the same device as the file it signs. A determined player with root access can
  forge a save; the design only raises the effort.
- There is one profile per install. There is no per-player separation yet.
- No APK is committed with this week's package; the component is demonstrated in the editor and the
  build settings are recorded.
- The profile records a run only when all ten rounds are cleared. A player who quits mid-run does not
  bank a run, because there is no "quit" action in the current UI. This is the next thing to fix
  when a pause screen exists.

## 12. Next step

Week 14 is the usability and accessibility evaluation. The analysis above already names the two
things to measure with real players: whether the toss is readable, and whether the jacks are big
enough to hit on a small screen. The profile gives that evaluation something to measure against
(runs, clears and misses per player), which is why it was built first.

## References

- Britannica, *Jacks* (game of great antiquity; six-pronged jacks and a ball; escalating counts).
- Unity Technologies, *JsonUtility* and *Application.persistentDataPath* scripting reference.
- Unity Technologies, *PlayerPrefs* scripting reference.
- OWASP Foundation, *OWASP Mobile Application Security* (local storage and integrity guidance).
- Google Play, *Prepare and roll out a release* (data-safety declaration for apps that collect nothing).
