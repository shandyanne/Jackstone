# Week 14 - Usability and Accessibility

| | |
|---|---|
| Student | Shandy Anne Mauricio, 23-10039 |
| Game | Jackstone (shown in the game as JACKS) |
| Theme | Philippine Games and Sports |
| Week | 14 - Usability and Accessibility |
| Build | 0.5.0 (Android version code 6) |
| Repository | https://github.com/shandyanne/Jackstone, branch `main`, tag `v0.5` |
| Previous build | 0.4.1, tag `v0.4.1` |

## 1. What this week is for

Week 13 built the profile and proved the data side. This week asks a different question: can a
person who has never seen the game actually play it? Three things decide that for a one-handed phone
game - whether the player can tell what to do next, whether they can hit what they aim at, and
whether they can read it on a small screen in daylight.

This document is the analysis. The measurements, the test table and the screenshots are in PT6.

## 2. The build under test

The build for this week is **0.5.0**. It carries the scatter phase from 0.4, plus the changes the
usability work asked for:

| Change | Why |
|---|---|
| One scatter per run | The jacks are now thrown once at the start, and every round after that is played on the spots they landed on. Re-scattering every round was a rule that does not exist in the street game, and it hid the cost of a bad throw |
| Jack shadows follow the jack | The shadows were drawn once where each jack spawned, so after a scatter they sat on empty floor next to nothing. They are now pinned under their jack and sized to it |
| A dark band behind the HUD text | The white HUD text sat directly on the sky at 2.3-2.8:1 contrast, below the WCAG AA minimum of 4.5:1 |
| A tap on a jack is a catch | Carried from 0.4.1: a tap that landed on a jack was swallowed as a grab attempt, so a correct round still lost |

## 3. The three questions

1. **Is the toss readable?** The player has to know the ball is in the air and when it is coming
   down. If the ball is hard to follow, every later decision is guesswork.
2. **Is a jack big enough to tap?** The game is played by touching small objects on the floor. The
   target has to be reachable with a thumb, not a stylus.
3. **Can the HUD be read against the scene?** The sky is blue and the text is white; that pairing
   is a contrast question before it is an art question.

## 4. Method

- **Heuristic evaluation** against the rules a mobile game is normally held to: 48 dp minimum touch
  targets, WCAG 2.1 AA contrast of 4.5:1 for body text, never colour alone, no flashing above 3 Hz,
  and every action reachable with one hand.
- **Measurement in the built UI**, in play mode at the design resolution 1080x1920, by a script
  that projects each jack's collider into pixels and computes contrast from the colours the game
  actually uses (`Assets/EditorTools/Week14Audit.cs`). The output is
  `Evidence/week14_audit.log`.
- **Play-mode behaviour checks** for the rules that usability depends on - that the catch fires, that
  the jacks stay where they landed, that a retry does not re-scatter. That record is in PT6.
- **Not done:** no external player has played this build. Every number here was measured by me in
  the editor. Section 10 says what that leaves out.

## 5. Tap targets - pass

| Measure | Value | Standard | Result |
|---|---|---|---|
| Jack target on screen | 210 to 255 px on the long side | 48 dp, about 144 px at this density | 1.46x the minimum |
| Physical size on a 440 dpi phone | 12.1 mm to 14.7 mm | about 7-9 mm is the comfortable minimum | pass |
| Jacks measured | 10 of 10 | all | pass |

The jacks are the only small targets in the game, and their collider is deliberately larger than the
model: a 0.19 m sphere around a jack that is about 0.3 m across. A finger that lands slightly beside
a jack still picks it up.

## 6. Text and contrast - one real failure, fixed

This is the finding of the week. Before this build the HUD was white text drawn straight over the
blue sky:

| Text | Before | After | Standard |
|---|---|---|---|
| Stage ("1 · ONES") | 2.84:1 | 9.06:1 | 4.5:1 |
| Count ("Jacks 0/1") | 2.29:1 | 7.32:1 | 4.5:1 |
| Hint ("Flick the ball into the pile") | 2.80:1 | 8.33:1 | 4.5:1 |
| Score / Best | 2.84:1 | 9.06:1 | 4.5:1 |

The menu was never the problem: the panel backdrop is a near-black navy and every line measures
10.8:1 or better.

The fix is a translucent navy band behind the top HUD block and behind the score line, at
`rgb(0.03, 0.07, 0.16)` and 62% opacity. Over the sky that composites to about `rgb(0.17, 0.30,
0.50)`, which is what the "after" column measures. The bands are drawn before the text, they are not
raycast targets, and they do not change the play area - the ball and the jacks are still drawn
against blue.

I chose a band over recolouring the text because the scene's colour is the point of the game. Dark
text on a light blue sky would have passed the number and lost the look.

## 7. Colour is never the only signal

The game uses four jack colours. None of them carries a rule:

- The number of jacks to pick up is written in the count (`Jacks 0/1`) and is the same for everyone.
- The touch fault is positional (two jacks within 0.34 m), not a colour.
- The scatter rating is written in words (Mahina, Ayos, Mahusay) and coloured as a second cue.

The only colour-coded cue is the rating text, and the words carry it on their own.

## 8. Motion and flashing

- The camera is fixed; the scene does not move under the player.
- Nothing flashes or strobes. The rating appears and fades; the result panel fades in.
- One object moves at a time: the ball during the scatter and the toss, and the jacks during the
  second and a half of the scatter.
- The scatter can be read at a glance: the ball leaves the hand, lobs about a metre, and comes down
  on the pile.

## 9. One-handed play

Every gameplay action is a full-screen gesture - drag toward the pile, swipe up to toss, tap to pick
up or catch - so no action depends on reaching a corner with a thumb. The only buttons are on the
title screen and the panels:

| Button | Size | Label |
|---|---|---|
| PLAY | 440 x 150 px | PLAY |
| PROFILE | 400 x 110 px | PROFILE |
| RETRY / NEXT | 460 x 140 px | RETRY / NEXT |

Both are centred and well above the bottom edge, which leaves the thumb free for the gestures.

## 10. What this audit cannot show

- **No external players.** Every number was measured by me, in the editor. A heuristic review finds
  the failures that a rule can find; it does not find the ones a person brings.
- **No phone.** The editor runs at 1080x1920 but at desktop speed. Frame rate on a 2 GB Android
  phone, and the heat and battery cost of a session, are still unmeasured.
- **No daylight.** Contrast is computed on the sRGB values the UI uses; it does not know what
  sunlight does to a phone screen.
- **Physical reach** is argued from the layout, not measured in a hand.

## 11. Next actions, in order

1. Build an `.aab` and run the same audit on a real 2 GB phone, with the Profiler attached for one
   full run.
2. Put the build in front of three to five people who played jackstone as children, and record where
   they fail, not just whether they like it.
3. Add pause and quit, so a run that is abandoned can be recorded instead of vanishing.
4. If the playtest shows the toss is missed, the next lever is the toss apex and the grab window,
   not more text.

## 12. References

- W3C, *Web Content Accessibility Guidelines 2.1* (contrast minimums, flashing thresholds).
- Material Design, *Accessibility - touch targets* (48 dp).
- Unity Technologies, *Designing for mobile* and *Profiler* manual pages.
- Britannica, *Jacks* (the game this build follows).
