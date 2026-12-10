# PT5 - Local Player Profile with a Signed Save and a Best-Runs Board

| | |
|---|---|
| Game | Jackstone (displayed as **JACKS**) |
| Student | Shandy Anne Mauricio, 23-10039 |
| Course | MOBILE DEV 002 Advanced Mobile Application Development, Module 5 |
| Theme | Philippine Games and Sports |
| Week | 13 - Secure Player Data and Responsible Development |
| Build | 0.3.0, Android version code 3, IL2CPP, ARMv7 + ARM64, `com.mauricio.jackstone` |
| Engine | Unity 6000.6.0f1, URP 17.6.0, Input System 1.20.0 |
| Component under test | `Assets/Scripts/Core/PlayerProfile.cs`, `Assets/Scripts/UI/UIManager.cs`, `Assets/Scripts/Core/GameManager.cs` |
| Repository | https://github.com/shandyanne/Jackstone, branch `main`, tag `v0.3` |
| Previous accepted build | `e9ca45c`, tag `v0.2` |

## 1. What was built

The game now remembers the player. A **PROFILE** button on the title screen opens a panel holding a
display name, a record of runs, clears and misses, the best score, and a board of the five best runs.
The record is stored as a signed JSON file in the app's own sandbox and survives closing the app.
RESET erases it, and it takes two presses to do so.

| Piece | File | Responsibility |
|---|---|---|
| Profile store | `Assets/Scripts/Core/PlayerProfile.cs` | The only code that reads, signs, writes, clamps, quarantines or deletes the save. Static, so it survives a scene reload |
| Panel | `Assets/Scripts/UI/UIManager.cs` (`Panel_Profile`) | Builds and drives the panel: name field, record, board, SAVE / RESET / BACK, status line. Never touches the file and never parses JSON |
| State machine | `Assets/Scripts/Core/GameManager.cs` | `GameState.Profile`, `ShowProfile()` / `CloseProfile()`, banking one run when the tenth round is cleared, best-score writes |
| State enum | `Assets/Scripts/Core/GameState.cs` | The new `Profile` state |
| Text | `Assets/Scripts/UI/Strings.cs` | Every panel string, kept with the rest of the game's text |
| Data checks | `Assets/EditorTools/Week13Checks.cs` | The fifteen checks in section 6, writing `Evidence/week13_checks.log` |
| Screenshot run | `Assets/EditorTools/Week13Screenshots.cs` | The five captioned screenshots in section 2 |

### Public surface of `PlayerProfile`

| Member | Purpose |
|---|---|
| `PlayerName`, `Runs`, `Clears`, `BestScore`, `TotalMisses`, `LastPlayedUtc` | The record as the panel reads it |
| `BestRuns` | The board: up to five runs, score descending then faster first |
| `Load()`, `Save()`, `SetName(string)`, `SetBestScore(int)`, `RecordRun(...)`, `ResetProfile()` | The state changes; each is wrapped and returns a bool instead of throwing |
| `SanitizeName(string)`, `ComputeSignature(string)`, `DeviceSalt()` | The pure parts the checks prove directly |
| `SetDataDirectory(string)`, `WriteRawForTests(string)`, `WritePayloadForTests(...)` | Test seams, so failure cases can be proven without touching the player's real save |
| `DataDirectory`, `SavePath`, `HasSaveFile`, `LastError`, `IsLoaded` | Inspection, for the panel's status line and for a bug report |

## 2. Where the player meets it

1. The title screen gains a **PROFILE** button under **PLAY** (`Evidence/E5_menu_profile_button.png`).
2. Pressing it puts `GameManager` into `GameState.Profile` and shows `Panel_Profile`, which hides the
   menu, the HUD and the result panel. The panel is a full-screen opaque navy surface so the 3D scene
   never competes with the text (`Evidence/E1_profile_empty.png`).
3. The player types a name (the field refuses past 16 characters), presses **SAVE**, and the status
   line confirms. **BACK** returns to the title.
4. Finishing all ten rounds banks one run: cleared, score, rounds, duration and misses
   (`Evidence/E2_profile_record.png`, `Evidence/E3_best_runs.png`).
5. Reopening PROFILE shows the updated record and the new line on the best-runs board.
6. **RESET** is two presses within four seconds; the first press says exactly what will be lost
   (`Evidence/E4_after_reset.png` shows the state after the second press).

Caption for each evidence file is in `Evidence/evidence_index.md`.

![E5 - the title screen: JACKS, the best score, PLAY, and the new PROFILE button underneath it.](Evidence/E5_menu_profile_button.png)

![E1 - the profile panel with no save file: name PLAYER, 0 runs, 0 clears, 0 misses, an empty board, and the SAVE / RESET / BACK buttons inside the frame.](Evidence/E1_profile_empty.png)

![E2 - after the name was saved and three runs were banked: Shandy Mauricio, 3 runs, 2 clears, best 1180.](Evidence/E2_profile_record.png)

![E3 - ten runs later: 10 runs, 9 clears, 25 misses, best 1420, and the five best runs sorted by score with their times.](Evidence/E3_best_runs.png)

![E4 - after the two-press RESET: the record and the board are gone and the name is back to PLAYER, which is the same panel as E1.](Evidence/E4_after_reset.png)

## 3. The save file

### Location

| Platform | Path |
|---|---|
| Android | `/data/user/0/com.mauricio.jackstone/files/Jacks/profile.json` |
| Windows editor | `%USERPROFILE%/AppData/LocalLow/Shandy Mauricio/Jackstone/Jacks/profile.json` |

That folder is the app's private sandbox: other apps cannot read it, and uninstalling the game
deletes it. The game writes nowhere else except `PlayerPrefs`, which lives in the same sandbox.

### Format

One UTF-8 JSON envelope: an `int schema`, a lowercase hex `sig`, and the `payload` the signature
covers.

```json
{
    "schema": 1,
    "sig": "6b1f0d5a91c7e4a2b8d3f6071c2e9a4b5d6c7e8f90a1b2c3d4e5f60718293a4b",
    "payload": {
        "schema": 1,
        "playerName": "Shandy Mauricio",
        "runs": 10,
        "clears": 9,
        "bestScore": 1420,
        "totalMisses": 25,
        "lastPlayedUtc": "2026-12-10T08:54:09Z",
        "topRuns": [
            { "score": 1420, "rounds": 10, "millis": 33200, "misses": 0, "whenUtc": "2026-12-10T08:54:09Z" }
        ]
    }
}
```

| Field | Type | Rule enforced by `PlayerProfile` |
|---|---|---|
| `schema` (envelope and payload) | int | A schema newer than this build's `SchemaVersion` (1) is refused, never guessed at |
| `sig` | string | Lowercase hex SHA-256, compared with `StringComparison.Ordinal` |
| `playerName` | string | Control characters stripped, whitespace runs collapsed, trimmed, capped at 16, blank becomes `PLAYER` |
| `runs`, `clears`, `totalMisses` | int | Floored at 0 after the signature passes; `clears` cannot exceed `runs` |
| `bestScore` | int | Floored at 0, and raised to the best of the stored runs |
| `lastPlayedUtc` | string | Free text, written by `RecordRun` |
| `topRuns[]` | objects | Each value clamped: score 0 or more, rounds 0-10, duration 0-600000 ms, misses 0 or more; sorted and trimmed to five |

`millis` is stored as an integer on purpose. A float would have to round-trip through the JSON
serialiser, and the signature is computed over the serialised text, so an integer removes the whole
question of formatting drift.

## 4. How the signature works

```
salt   = 16 bytes from RandomNumberGenerator, base64, PlayerPrefs "Jacks.ProfileSalt", created once
canon  = JsonUtility.ToJson(payload)
sig    = lowercase hex of SHA256(canon + "|" + salt)
```

- The salt is generated on the device on the first save. It is never in the source, never in the
  APK as a constant, and never in the save file.
- `Load` re-serialises the payload it just parsed and recomputes the signature, so any change to any
  value, or any reformatting that changes the parsed document, fails the comparison.
- A failed `Load` moves the file to `profile.json.bad` and starts from defaults. The player keeps a
  copy of what was there, and the game keeps running.
- `ComputeSignature` and `DeviceSalt` are public so the checks can prove the salt dependency
  (check L11) without touching the player's file.

## 5. The trust boundary, stated honestly

| Attack | Result |
|---|---|
| Edit `runs` in a file manager | Refused, quarantined (check L4) |
| Truncate the file, or write random bytes | Refused, quarantined (check L5) |
| Write a file with a newer schema | Refused (check L6) |
| Write a validly signed file with absurd values | Clamped (check L7) |
| Copy the file to another device | Refused, because that device's salt differs (check L11 proves the dependency) |
| Read `PlayerPrefs` with root and re-sign | **Succeeds.** The salt is on the same device as the file |
| Read the file with root | **Succeeds.** The JSON is not encrypted |

Integrity, not confidentiality. Nothing in this design claims otherwise, and the panel says so on
screen: *"Your profile stays on this phone. Nothing is uploaded."*

## 6. Test cases and results

All fifteen checks ran in the editor with one menu command (`Tools > Week 13 > Run Data Checks`).
Full log: `Evidence/week13_checks.log`. They use a scratch folder,
`<persistentDataPath>/Jacks_week13_scratch`, and the player's real save is never opened; the folder
is deleted at the end.

| # | What it proves | Expected | Actual | Status |
|---|---|---|---|---|
| L1 | A fresh install has no file and no record | `PLAYER`, 0 runs, empty board | file=False name=PLAYER runs=0 board=0 | PASS |
| L2 | Names are cleaned before they are stored | `Shandy Anne`, 16 characters, `PLAYER` for blanks | spaces='Shandy Anne' long='ABCDEFGHIJKLMNOP' length=16 blank='PLAYER' | PASS |
| L3 | Save then load round-trips and signs | name kept, no error, `sig` present | file=True sig=True name='Shandy Mauricio' error='' | PASS |
| L4 | A hand-edited save is refused and quarantined | refused, `.bad` written, defaults | refused=True quarantined=True error names the signature | PASS |
| L5 | A corrupted save is refused | refused, defaults, error set | refused=True error='the file is not valid JSON (...)' | PASS |
| L6 | A newer schema is refused | refused, error mentions the schema | refused=True error='the save uses schema 6, newer than this build's 1' | PASS |
| L7 | Values are clamped after the signature passes | negatives become 0, rounds capped | best=0 misses=0 clears=0 board=2 first=250 | PASS |
| L8 | The board is the top five, sorted | 600, 500, 400, 300, 250; ties by faster time | top5=True first=600 count=5 tie=True tieMillis=3000 | PASS |
| L9 | RESET erases the file and the record | no file, `PLAYER`, 0 runs | file=False name=PLAYER runs=0 board=0 | PASS |
| L10 | A write failure surfaces instead of crashing | save returns false, `LastError` set | saved=False error='could not write ...' | PASS |
| L11 | The signature depends on the device salt | other salt refused, real salt accepted | refusedOnOtherSalt=True restored=True | PASS |
| L12 | The 0.2 best score is migrated once | best score 1234, file created | best=1234 file=True | PASS |
| L13 | One run is banked once per call | 2 runs, 1 clear, 2 board lines after extra saves | runs=2 clears=1 board=2 | PASS |
| L14 | The game's code contains no networking or cloud SDK | 0 references | networkingOrServiceReferences=0 | PASS |
| L15 | The limitation is on the record | printed, not asserted | printed | RECORDED |

### Failure evidence kept, not hidden

The first run of the harness was **13 passed, 2 failed**, and both failures were in the harness, not
in the game:

- **L11** changed the salt, then reloaded. The store did what it is designed to do: it refused the
  file and quarantined it, so the later "restore the salt and reload" step found no file at all.
  The fix was to keep the original signed text and write it back before reloading, which now tests
  the property intended (a different salt cannot validate the same file).
- **L14** scanned the source for the words `UnityWebRequest`, `Firebase`, and so on, and matched the
  scanner's own list of those words. The fix was to exclude the scanner file itself from the scan.

That first log and the corrected one are summarised here rather than submitted as separate files,
because the deliverable is the passing run; the point being recorded is that a failing check is
treated as a defect first and as a nuisance never.

## 7. Secret scan and ignore rules

Recorded in `Evidence/secret_scan.txt`. The short version:

- No API key, token, password, bearer header or private key appears in `Assets/Scripts`,
  `Assets/EditorTools` or `ProjectSettings`. The only hits are the scanner's own pattern list and two
  empty Unity player-setting keys (`ps4NPTitleSecret`, `metroCertificatePassword`) whose values are
  blank.
- No cloud SDK is installed. `Packages/manifest.json` contains no Firebase, PlayFab or Unity Gaming
  Services package. It does list Unity's built-in `com.unity.modules.unitywebrequest*` modules, which
  the 3D template adds by default; no game code calls them.
- `ProjectSettings` does not force the INTERNET permission, and there is no custom
  `Assets/Plugins/Android/AndroidManifest.xml`.

## 8. How to reproduce every result and screenshot

Recorded in `Evidence/HOW_TO_RERUN.txt`, which is written so another person can repeat it from a
clean checkout in this editor version without a phone or a network connection.

## 9. Responsible development record

| Item | Detail |
|---|---|
| AI assistance | Aura (the AI assistant inside the Unity editor) was used to scaffold the profile store and the panel, to draft this document's structure, and to write the check harness. Every change was reviewed, compiled and run in the editor before it was kept; the failures in section 6 were found and fixed during that review |
| Third-party code | None. The profile uses only `UnityEngine`, `System.IO`, `System.Security.Cryptography` and `JsonUtility` from the .NET class library that ships with Unity |
| Third-party assets | None in this component. The jacks, ball and ground are generated by the project's own scene builder |
| Generated content | No AI-generated images, audio or models are used in the profile or in the game |
| Licences | No third-party licence is carried by this component |
| Data protection | No credentials, no network, no collection; the data inventory in SA5 section 4 is the complete list |
| What the student must be able to explain | `PlayerProfile.TryParse` and why the signature is computed over the re-serialised payload; why the salt lives in `PlayerPrefs` and not in the save; why a failed load quarantines instead of deleting; why the panel is opaque; why the run is banked in `Advance` and not in `WinRound` |

## 10. Limitations

- Integrity only. The file is readable and, with root, forgeable.
- One profile per install; no per-player files yet.
- A run is banked only when all ten rounds are cleared, because the game has no pause or quit action
  yet.
- The name is a label, not an identity: two players on one phone share one record.
- No APK is attached to this package; the component is demonstrated in the editor at 1080x1920 and
  the Android player settings are recorded in the repository.

## 11. Commit and tag

The Week 13 revision is tag **`v0.3`** on branch `main` of
https://github.com/shandyanne/Jackstone. The exact commit identifier is recorded in
`Evidence/repo_state.txt`, which is generated from `git rev-parse v0.3` after the tag is created.
