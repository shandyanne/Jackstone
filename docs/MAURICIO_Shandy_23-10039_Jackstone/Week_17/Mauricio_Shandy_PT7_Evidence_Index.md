# Evidence Index - Weeks 13 to 17

Every claim in the PT7 package, and the file that backs it. Paths are relative to
`docs/MAURICIO_Shandy_23-10039_Jackstone/`.

| # | Claim | File | What the file shows |
|---|---|---|---|
| 1 | The game rules are implemented and hold | `Week_17/Evidence/readiness_scatter.log` | 59 checks, 0 failed: scatter, rating, one-scatter-per-run, toss, bounce, grab, catch, counts |
| 2 | The save is signed and tamper-evident | `Week_17/Evidence/readiness_profile.log` | 15 checks, 0 failed: quarantine on a hand edit, corrupt JSON, schema, board order, reset, migration |
| 3 | Every screen is readable and every target is big enough | `Week_17/Evidence/readiness_usability.log` | tap targets, HUD and title contrast, button sizes, motion, colour use, one-handed reach |
| 4 | The release screens exist and look as described | `Week_17/Evidence/E1_title_release.png` ... `E6_pause_panel.png` | title with the version line, how-to, credits, a round in play, a clean result, the pause panel |
| 5 | The APK exists and is identified | `Week_17/Evidence/build_and_commit.txt` | build result, size, md5, version, version code, application id, source commit |
| 6 | The game is a player build, not an editor build | `Week_17/Evidence/build_and_commit.txt` | `BuildOptions.None`, `classes.dex` and `AndroidManifest.xml` at the archive root |
| 7 | No credential is versioned | `Week_17/Evidence/secret_scan.md` | the two matches found, both prose, and the keystore and network checks |
| 8 | The feature freeze is honest | `Week_17/Evidence/feature_freeze_checklist.md` | the frozen commit, the three allowed categories, and every change made after the freeze |
| 9 | Every defect found after the freeze is accounted for | `Week_17/Evidence/issue_disposition.md` | seven defects and two environment items, each with a disposition |
| 10 | The device checkpoint is blocked, not passed | `Week_17/Evidence/clean_install.md` | the `adb devices` output and what stands in for each device check |
| 11 | The package is reproducible from the tag | `Week_17/Evidence/build_and_commit.txt` | the commit the release was built from |
| 12 | Week 13 work: signed profile and its checks | `Week_13/` | SA5, PT5, the reflection, and `Evidence/week13_checks.log` |
| 13 | Week 14 work: usability and accessibility | `Week_14/` | SA6, PT6, the reflection, the audit log and four screenshots |
| 14 | Week 15 work: the AS3 milestone | `Week_15/` | the milestone record, the reflection, six screenshots, three logs |
| 15 | The scatter phase design and its measurements | `Release_0.4/` | six screenshots and the 59-check scatter log |

## Reading the two suites as one story

`readiness_scatter.log` is the rules: it drives the real `GameManager`, `BallController` and
`StoneSelector` and asserts on state, score and object identity. `readiness_profile.log` is the data:
it writes files by hand, edits them, truncates them, and checks the game refuses what it should
refuse. `readiness_usability.log` is the screen: it projects the jacks into pixels and computes the
contrast of every visible line.

None of the three says anything about how the game feels in a hand. That is what
`clean_install.md` and the Week 18 playtest are for.
