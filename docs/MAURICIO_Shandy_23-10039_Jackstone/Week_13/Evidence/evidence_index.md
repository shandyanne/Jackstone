# Week 13 Evidence Index

Every item states what was examined, the result, and why it matters.

| File | What it shows | Result | Why it matters |
|---|---|---|---|
| `E1_profile_empty.png` | The profile panel on a fresh install, captured from the running game at 1080x1920 | Name `PLAYER`, 0 runs, 0 clears, 0 misses, best 0, empty board | Proves the component starts clean and the panel is readable with no data |
| `E2_profile_record.png` | The same panel after three banked runs, with a saved name | `Shandy Mauricio`, 3 runs, 2 clears, 1 miss record, best 1180 | Proves a name round-trips through the signed file and runs are counted |
| `E3_best_runs.png` | The panel after ten runs | 10 runs, 9 clears, 25 misses, best 1420, five best runs listed 1420 / 1310 / 1240 / 1180 / 1120 with times | Proves the board is capped at five and sorted by score, then by time |
| `E4_after_reset.png` | The panel after the two-press RESET | Back to `PLAYER`, 0 runs, empty board | Proves reset erases the record, not only the screen |
| `E5_menu_profile_button.png` | The title screen | `JACKS`, the best score, PLAY and the new PROFILE button, no overlap | Proves the entry point to the component exists in the shipped UI |
| `G1_gameplay_toss.png` | Round 1 in play, the ball at its apex | `1 - ONES`, `Jacks 0/1`, the grab hint, the ten jacks and the ball in the air | Shows the game the profile is attached to, and the theme in the objects |
| `G2_clean_result.png` | The result after a cleared round | `CLEAN!`, score 148, best 439, NEXT | Shows the scoring the profile records |
| `signature.png` | The student's signature, supplied by the student | - | Signs the Week 13 reflection |
| `week13_checks.log` | The fifteen data checks, with real values | `TOTAL: 15 passed, 0 failed` | The primary technical evidence; reproducible with one menu command |
| `data_flow.svg` | Where every data item is created, stored, read and deleted | One writer, no network node | SA5 section 7; shows the proportionate design |
| `secret_scan.txt` | The credential scan, the cloud-package check and the ignore rules | No credential in the game code; reference documents excluded | Proves the "no secrets in source" requirement and keeps 460 MB out of the repository |
| `HOW_TO_RERUN.txt` | Exact steps for every check and screenshot | Two menu commands, about six seconds | Lets the instructor reproduce the results without a device |
| `repo_state.txt` | Branch, tag, commit identifier, and the state of the working tree | `main`, `v0.3` | Ties this evidence to one exact revision |

## Screenshot conditions

- Unity 6000.6.0f1, URP 17.6.0, Game view 1080x1920 (portrait), Windows editor, play mode.
- Scene `Assets/Scenes/Jackstone.unity`, no edits to the scene for the captures: the panel and its
  strings are built by `UIManager` at runtime.
- The name shown is a test name entered by the screenshot sequence, not a real person's data.
