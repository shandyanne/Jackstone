# Jackstone Lite — Playable Gray-box Build

## Objective
Build one portrait, touch-first URP scene with the complete Jackstone loop — swipe toss, tap grabs, one-bounce catch, ten stages, fail/retry, best score — in gray-box art, then commit and push it to GitHub.

## Changes
- `Assets/Scripts/Core/GameManager.cs` - (create) state machine (Menu, Toss, Pickup, Catch, Result), stage progression, score from speed plus misses, `PlayerPrefs` best score, test hooks.
- `Assets/Scripts/Ball/BallController.cs` - (create) `Rigidbody` ball, toss velocity from swipe strength, bounce counting, auto-catch on first bounce, fail on second, ball returns to the hand anchor between rounds.
- `Assets/Scripts/Input/PointerInput.cs` - (create) swipe-up and tap handling through `Pointer.current` (touch and mouse alike), the only input path in the game.
- `Assets/Scripts/Stones/StoneSelector.cs` - (create) camera raycast with `QueryTriggerInteraction.Collide`, component check (no layers), grab count, reject taps beyond the required count.
- `Assets/Scripts/Stones/StoneView.cs` - (create) squash pop, highlight tint while held, blob-shadow quad following the stone.
- `Assets/Scripts/Data/StageData.cs` / `StageCatalog.cs` - (create) ScriptableObject per stage (number, Filipino and English name, `requiredStones`, `tossSpeed`, `bounceHeight`) and the catalog that indexes them.
- `Assets/ScriptableObjects/Stages/*.asset` - (create) ten stage assets, Isahan (1) to Sampuan (10), toss speed easing from 7 to 4.8 and bounce height from 0.75 to 0.5.
- `Assets/Scripts/UI/UIManager.cs` / `Strings.cs` - (create) UGUI HUD, menu, fail/clear panels built in C#, plus Filipino/English string tables and the language toggle.
- `Assets/Scripts/Audio/AudioManager.cs` / `SfxSynth.cs` - (create) procedurally synthesized mono clips (toss, grab, bounce, win, fail) and a single cached `AudioSource`; no audio assets shipped.
- `Assets/Scripts/Editor/JackstoneSceneBuilder.cs` - (create) editor-only setup that builds the scene, materials, stage assets and build settings.
- `Assets/Scenes/Jackstone.unity` - (create) ground, angled camera, shadowless light, ball, ten stones, blob shadows, managers.
- `Assets/Settings/Mobile_RPAsset.asset` - main-light shadows off, HDR off.
- `ProjectSettings/ProjectSettings.asset` - portrait orientation, `Mobile` quality level, IL2CPP, ARMv7 and ARM64.
- `.gitignore` - (create) standard Unity ignore list.

## Relevant Assets and Quirks
- Editor is Unity `6000.6.0f1`, not 2022.3; URP `17.6.0` with `Mobile_RPAsset` and `Mobile_Renderer` is the pipeline, so the plan stays on URP as you chose.
- `Assets/Scenes/SampleScene.unity` currently holds only Main Camera, Directional Light and a Global Volume — there are no scripts, prefabs, materials or tags yet.
- `Assets/Settings/DefaultVolumeProfile.asset` has Bloom active and the scene's Global Volume applies it; removing the volume from the scene is enough, the profile asset can stay.
- Quality levels are `Mobile` (index 0) and `PC` (index 1) with `PC` current; `Mobile_RPAsset` has a 1024 main-light shadow map, MSAA 1, render scale 0.8.
- Input System `1.20.0` with `activeInputHandler: 1`, so legacy `Input.GetKey` is unavailable; `Assets/InputSystem_Actions.inputactions` is the template's Player map and is not used by this game.
- `ProjectSettings` has `defaultScreenOrientation: 4` (LandscapeRight) with every autorotate flag on, `AndroidTargetArchitectures: 2` (ARM64 only), min SDK 26 and no scripting backend set (Mono).
- No custom layers or tags exist, so stone taps are identified by the `StoneView` component on the hit collider rather than a layer mask.
- The Unity editor plugin is not currently reachable from this session, so scene work is planned through `execute_script` once the editor answers.
- GitHub: no repository or `.gitignore` here; git identity is already `Shandy <shandyanne07@gmail.com>` and Git Credential Manager is installed, so the first push may open a browser sign-in for that account.

## Steps
- [ ] 1. Create the folder layout, `.gitignore`, `git init` with a baseline commit, and set portrait orientation, `Mobile` quality, IL2CPP with ARMv7+ARM64 (PowerShell and project settings) [depends: none]
- [ ] 2. Write the data layer and generate the ten stage assets with `JackstoneSceneBuilder` running through `execute_script` (Unity tools) [depends: none]
- [ ] 3. Write `GameState`, `GameManager`, `BallController`, `PointerInput`, `StoneView` and `StoneSelector` with `Debug.Log` on every state change and bounce [depends: 2]
- [ ] 4. Write `UIManager`, `Strings`, `AudioManager` and `SfxSynth`; HUD shows stage name, target count, grabs, score and hint [depends: 3]
- [ ] 5. Build `Jackstone.unity` with the builder script — ground, 45–60° camera, shadowless light, ball at hand anchor, ten scattered stones with enlarged trigger colliders, blob shadows, manager wiring — remove the Global Volume, turn off main-light shadows in `Mobile_RPAsset`, save and add to build settings [depends: 1,2,3,4]
- [ ] 6. Play-mode verification, fix what fails, then commit the feature and push to `https://github.com/shandyanne/Jackstone.git` on `main` [depends: 5]

## Verify
- Compile: `check_compile_errors` reports no errors after the scripts and builder are in place.
- Toss: in play mode, `run_play_mode_sequence` calls `BallController.Toss(1f)`; within 0.6 s the ball's Y exceeds 2, the log reads `Toss`, and the HUD hint changes to the tap prompt.
- Grab: during that flight, `StoneSelector.TryGrabAt` on a stone's screen centre makes the stone inactive, the counter shows `1/1`, and `Grabbed 1` is logged; a second tap on a stone past the target is rejected.
- Clear: with grabs equal to the target, the first bounce logs `Catch` and switches to `StageClear`, the HUD title becomes `Dalawahan`, and the score rises.
- Fail and retry: toss without grabbing and wait for the second bounce; the log shows `Bounce 2` then `RoundFail`, the retry panel is visible, and pressing retry restores ten stones, `0` grabs and the same stage.
- Wrong count: at `Tatluhan`, grab one stone and let the ball reach its first bounce; the round fails with a wrong-count reason.
- Best score and language: after clearing Isahan, `PlayerPrefs.GetInt("Jackstone.BestScore")` is above zero, and pressing the language toggle swaps every HUD and menu string between Filipino and English.
- Layout: a 1080x1920 screenshot shows the ball, all ten stones and the target count inside the frame with no UI overlap.
