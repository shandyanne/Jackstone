# Jackstone Lite v0.3 — Week 13: Secure Player Profile (SA5 + PT5)

## Objective
Deliver the Week 13 submission — an offline, signed player profile with a best-runs board wired into Jackstone — plus SA5/PT5 analyses, evidence and reflection, and release it as tag `v0.3`, without committing the 461 MB reference folder.

## Changes
- `.gitignore` - exclude `/docs/reference document/` and the module `.docx`; keep the Week 13 package tracked.
- `Assets/Scripts/Core/PlayerProfile.cs` - (create) signed JSON store: load/save, name sanitisation, clamping, best-runs board, two-press reset, legacy migration.
- `Assets/Scripts/Core/GameState.cs` - add `Profile` to the state enum.
- `Assets/Scripts/Core/GameManager.cs` - load the profile at start, expose `ShowProfile()`/`CloseProfile()`, bank a finished run, migrate the v0.2 `Jacks.BestScore`.
- `Assets/Scripts/UI/UIManager.cs` - build the `Panel_Profile` (name field, record, best-runs list, SAVE/RESET/BACK, status line) and a `PROFILE` button on the menu.
- `Assets/Scripts/UI/Strings.cs` - profile, reset-confirm and status strings.
- `Assets/EditorTools/Week13Checks.cs` - (create) 15 data checks writing `Evidence/week13_checks.log`, plus a play-mode sequence capturing E1-E5.
- `README.md` - (create) name, title, theme, platform, engine, install, controls, repo, tag, commit, limitations.
- `docs/MAURICIO_Shandy_23-10039_Jackstone/Week_13/` - (create) `Mauricio_Shandy_SA5`, `Mauricio_Shandy_PT5`, `Mauricio_Shandy_Week13_Reflection` as `.md`, `.html`, `.pdf`, and `Evidence/`.

## Relevant Assets and Quirks
- The whole UI is built at runtime in `UIManager.Build()` with legacy UGUI `Text` on a 1080x1920 `CanvasScaler`; there are no prefabs, so the profile panel must be built in C# with the existing `NewText`/`NewButton`/`Place` helpers, not in the scene.
- Scene `Assets/Scenes/Jackstone.unity` root `Game` carries `GameManager`, `UIManager`, `AudioManager`, `PointerInput`, `RuntimeBootstrap`; no scene edit is needed because `UIManager.Awake` builds the canvas.
- Best score lives in `PlayerPrefs.GetInt("Jacks.BestScore")`, read in `GameManager.Start`, written in `WinRound`; the profile must adopt it once so v0.2 scores survive.
- `GameManager.Advance()` reaches `GameComplete` only after round ten; `ui.ShowComplete(Score, BestScore)` is the single place a finished run can be banked.
- Save path `Application.persistentDataPath/Jacks/profile.json`, one envelope `{schema, sig, payload}`; `sig` is SHA-256 over the canonical payload plus a 16-byte salt generated on first save into `PlayerPrefs "Jacks.ProfileSalt"` (base64) — no constant key exists in source or in the save.
- Unpushed commit `16d47f9` holds the 461 MB `docs/` reference material; it must be dropped, not reverted, so the history never carries it.
- Tag convention already used: annotated `v0.1` and `v0.2` on `3550374` and `e9ca45c`; `v0.3` points at the Week 13 commit.
- Submission identity: Mauricio, Shandy, student number 23-10039, so the folder is `MAURICIO_Shandy_23-10039_Jackstone` and files are `Mauricio_Shandy_<CODE>`.
- PDFs are exported with headless Edge, available at `C:\Program Files (x86)\Microsoft\Edge\Application\msedge.exe`; the reference package (`docs/reference document/Week_13`) shows the expected shape but describes a different game and must not be copied.
- The reflection must be the student's own account: I draft it only from events actually recorded in this project, and it stays marked for revision and AI disclosure.

## Steps
- [x] 1. Drop `16d47f9` with `git reset --mixed e9ca45c`, add the reference-docs ignore rules, and confirm `git status` lists only project files [depends: none]
- [x] 2. Create `PlayerProfile.cs` with `Load/Save/SetName/RecordRun/ResetProfile/BestRuns()` and `GameState.Profile` [depends: 1]
- [x] 3. Wire `GameManager` (load, bank run, `ShowProfile`/`CloseProfile`) and build `Panel_Profile` plus the menu `PROFILE` button in `UIManager` [depends: 2]
- [x] 4. Write `Assets/EditorTools/Week13Checks.cs` covering the 15 data cases and the E1-E5 screenshot sequence [depends: 3]
- [ ] 5. Run the checks, fix what they report, and capture E1-E5 into `Evidence/` at 1080x1920 [depends: 4]
- [ ] 6. Write `README.md`, SA5, PT5, the reflection draft, the data-flow SVG, secret-scan and rerun records, and export the three PDFs with headless Edge [depends: 5]
- [ ] 7. Commit, tag `v0.3`, then `git push origin main v0.3` [depends: 6]

## Verify
- Compile: the console reports no errors after `PlayerProfile`, `UIManager` and `GameManager` change.
- Fresh install: with no `profile.json`, opening PROFILE shows name `PLAYER`, `0` runs, `0` clears and an empty board, and the menu still shows the migrated best score.
- Sanitisation: `PlayerProfile.SetName("  Zed  rich\u0001  ")` saves `Zed rich`, and a 20-character name is stored as exactly 16 characters.
- Persistence: save a name, stop and restart play mode, open PROFILE; the name survives and `sig` validates without `LastError`.
- Tamper: hand-edit `runs` in `profile.json` and reload; the load is refused, the file is quarantined as `.bad`, the panel falls back to defaults and `LastError` names the signature mismatch.
- Corruption: truncate `profile.json` to half its bytes and reload; the game opens with defaults and no exception in the console.
- Board: bank seven runs; `BestRuns()` returns five, ordered by score descending then by faster time.
- Reset: the first RESET press only arms the button and states what is lost; a second press within 4 s wipes the file and restores `PLAYER`, while a press after 5 s does nothing.
- Run banking: start a run, win round ten via `GameManager.JumpToStage(9)` then `TryCatch`, and confirm the profile shows one more clear and the new best score.
- Legacy migration: set `PlayerPrefs "Jacks.BestScore"` to `1234` with no save file, start play, and confirm the profile reports best `1234` once.
- Secrets: scanning `Assets/Scripts`, `Assets/EditorTools`, `Packages/manifest.json` and `ProjectSettings` finds no key, token, password or cloud-backend name.
- Layout: a 1080x1920 screenshot shows the profile name, record, board and all three buttons inside the frame with no overlap.
