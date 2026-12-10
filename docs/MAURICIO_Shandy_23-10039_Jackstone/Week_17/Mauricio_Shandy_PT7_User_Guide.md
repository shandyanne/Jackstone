# JACKS - User Guide

| | |
|---|---|
| Game | JACKS, a Jackstone game |
| Author | Shandy Anne Mauricio, 23-10039 |
| Release candidate | 1.0.0-rc1, Android version code 7 |
| Package | `com.mauricio.jackstone` |
| Android | 8.0 (API 26) or newer, portrait |

![E1 - the title screen of the release candidate. The version line at the bottom of the screen reads v1.0.0-rc1, which is the same string the credits panel prints.](Evidence/E1_title_release.png)

## 1. Install

The release candidate is an `.apk`, so it installs directly:

1. Copy `J1_Jackstone_1.0.0-rc1.apk` to the phone, or run
   `adb install -r J1_Jackstone_1.0.0-rc1.apk` with the phone connected.
2. If Android asks, allow installing from this source for the app you opened the file with.
3. Open **JACKS**. The title screen appears in portrait, with **v1.0.0-rc1** at the bottom.

There is no account, no sign-in and no network permission request. The game works with the phone in
airplane mode.

## 2. The title screen

| Button | What it does |
|---|---|
| **PLAY** | Starts a run at the first round, ONES. |
| **PROFILE** | Your name, your record, your five best runs, and SAVE / RESET. |
| **HOW TO PLAY** | The seven rules of the game, on one screen. |
| **CREDITS** | Author, course, theme, engine and the build string. |
| **EXIT** | Closes the game. |

![E2 - HOW TO PLAY: the seven rules, in the order a round happens.](Evidence/E2_how_to_play.png)

## 3. How a round works

1. **Scatter.** The ten jacks start in a pile. Drag back from the ball and release, or tap, to flick
   it into the pile. The ball is lobbed, hits the jacks and knocks them apart. The spread is rated
   **Mahina** (weak), **Ayos** (good) or **Mahusay!** (great). Those spots are now the ground for the
   whole run, so a weak flick is a hard run.
2. **Toss.** Swipe up, or tap, to throw the ball in the air.
3. **Pick up.** While the ball is up, tap a jack or drag across several. ONES asks for one, TWOS for
   two, and TENS for all ten in one grab.
4. **Catch.** Tap anywhere to catch the ball after one bounce. The round is yours.

A round fails if the ball bounces a second time, if you grab a different number from the one the
round asks for, if the ball never comes back, or if two jacks were touching when you grabbed one
(the **touch fault**).

## 4. Controls

| Action | Gesture |
|---|---|
| Scatter the jacks | Drag back from the ball and release, or tap the screen |
| Toss the ball | Swipe up, or tap |
| Pick up | Tap a jack, or drag across several |
| Catch | Tap anywhere, including on a jack |
| Pause | **PAUSE**, top-left of the play area |
| Resume / restart / quit | The three buttons on the pause panel |

Every gameplay action is a full-screen gesture, so the game plays with one thumb anywhere on the
screen. The only buttons that need aiming are the title, panel and pause buttons, and each of those
is at least 110 px tall on a 1080 x 1920 screen (about 6 mm on a 440 dpi phone).

## 5. Pausing and leaving

![E6 - the pause panel. RESUME carries on, RESTART RUN records the run being abandoned and scatters again, QUIT TO TITLE records the run and goes back to the title.](Evidence/E6_pause_panel.png)

- **PAUSE** freezes the ball where it is and holds the round clock.
- **RESUME** carries on from exactly that point.
- **RESTART RUN** records the run you are leaving as unfinished, then starts a new one with a fresh
  scatter.
- **QUIT TO TITLE** does the same and returns to the title screen.

An abandoned run is counted in your profile as a run, with the score and rounds you reached. It is
never counted as a clear.

## 6. The profile

- The name is optional and stored on the phone only.
- The profile keeps runs, clears, misses, the best score and the five best runs, ordered by score and
  then by the faster run.
- **RESET** asks twice. The first press arms the button for four seconds; the second press erases the
  name, the record and the board.
- The save file is signed, so a file edited by hand is refused and moved aside as `profile.json.bad`
  instead of being trusted.

## 7. If something goes wrong

| Symptom | What to do |
|---|---|
| The ball will not toss | The game is waiting for the scatter throw. Flick the ball into the pile first. |
| A jack refuses to be picked up | It is touching another jack - the touch fault. Pick a different one. |
| The round ends immediately | The ball bounced twice, or the catch came before the right number of jacks. |
| The screen is stuck on PAUSED | Press **RESUME**. The clock does not move while paused. |
| The profile says "Could not save" | The app has no write access to its data folder. Close and reopen the game, then SAVE again. |
| The score looks lower than expected | A miss costs 25 points. The scatter bonus is only given in the first round. |

## 8. Removing the game

Uninstalling removes the profile folder with it. The game writes nothing outside
`Android/data/com.mauricio.jackstone`, and nothing is uploaded anywhere.
