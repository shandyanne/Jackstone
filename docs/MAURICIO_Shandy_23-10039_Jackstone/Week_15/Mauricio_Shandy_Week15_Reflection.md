# Week 15 Reflection

| | |
|---|---|
| Name | Shandy Anne Mauricio, 23-10039 |
| Game | Jackstone (shown in the game as JACKS) |
| Theme | Philippine Games and Sports |
| Week | 15 - AS3 Milestone |
| Milestone build | 0.5.0, Android version code 6, tag `v0.5` |
| Repository | https://github.com/shandyanne/Jackstone, branch `main`, commit `4170dce` |

## What I did this week

This was the week I stopped adding and started proving. For fourteen weeks I could say "the scatter
phase works" or "the profile panel works" because I had tried each of them in the editor once, by
hand, with me driving. What I could not say was that one player, starting at the title screen, could
reach the tenth round without me reaching into the editor to rescue it.

So I froze the feature list, tagged the build `v0.5`, and spent the week three ways: writing checks
that fail loudly, letting those checks find the bugs I had been walking past, and writing the state
of the build down honestly enough that someone else could rebuild it from the tag alone.

![M1 - the title screen of the milestone build, at the design resolution 1080x1920: JACKS, the tag line, the best score and the two buttons.](Evidence/M1_title_screen.png)

## What a check is for

A check is not a test I run to make myself feel better. It is a sentence about the rules, written so
that a machine can disagree with me. "A cleared round must not scatter the jacks again." "A tap that
lands on a jack must still catch the ball." "The ball must go up at the start of a throw, not slide
along the floor at the pile."

Those three sentences are in the driver because I had all three wrong at some point. The ball peak
now measures 2.09 m on the scatter throw and 3.12 m on the toss, which is what finally convinced me
the lob was real and not a flat line I had described to myself as a lob. After a cleared round the
jacks move 0.000 m, which is the rule the whole milestone stands on: you throw once, and then you
live with the ground you were given for ten rounds.

The driver runs 59 checks over a full session and the profile code runs another 15. I put the numbers
in the milestone document rather than in my head, because a number I remember is a number I will
round up.

## The bug that mattered most

The catch was being swallowed. Once I had the right number of jacks in my hand, a tap that landed on
a jack was read as "you cannot grab that one" and never reached the catch, and the jacks cover most
of the floor. I was doing everything right and losing, and it took a check that taps a jack on
purpose to show me why. The fix is one line of ordering in the input - the count is decided first,
and past the target every tap is the catch - but I would not have found it by playing, because by
then I was aiming my taps away from the jacks without noticing I had learned to.

Two smaller ones came out of the same pass. Velocities were being written to jacks that were already
kinematic, and the dust puff was being reconfigured while it was playing. Both filled the console
with warnings that I had trained myself to scroll past. The console is clean now, and it stays part
of the evidence rather than something I mention.

## Making the rules of the real game fit

The reference description of jacks is blunt about the shape of a turn: the counters are strewn, the
ball is tossed, you pick up one, then two, then three, and at the end you take all of them before you
catch. Failing hands the turn on. The picking gets harder because the first ones you take are gone
and the rest are where they fell.

That last part is the one I had wrong in the shippable version. My first build scattered the ten
jacks at the start of every round, which looked tidy and played fair, and was a different game: every
round reset the difficulty and a bad throw cost nothing. Now there is exactly one scatter per run.
The settled spots are captured, and every round after that puts the ten jacks back on those exact
spots - including a retry, which keeps the same ground. If my flick was weak and left a tight pile,
I play ten rounds in that tight pile and the touch fault becomes a real risk rather than a decoration.

The other rule I kept from the description is the count itself: one, two, three, up to all ten in one
grab, with the jacks I have already taken staying taken until the round clears. Ones to Tens is not a
score multiplier I invented, it is the sequence the game has always had.

![M5 - the round result: the clear, the speed bonus and the scatter bonus are shown as separate lines, so the score can be argued with.](Evidence/M5_result_panel.png)

## What the numbers say now

- Rules: 59 of 59 play-mode checks pass, including one scatter per run, the touch fault, the second
  bounce, the wrong count and the tap-through catch.
- Save file: 15 of 15 checks pass. A hand-edited save is refused and quarantined as `.bad`, corrupt
  JSON and a newer schema are refused, the best-run board keeps five entries and breaks ties by
  time, and nothing in the game contacts a network.
- Speed: the scatter spread runs from 0.74 m for a weak flick to 1.29 m for a full one, and the
  widest jack sits at 1.37 m inside the 1.45 m play half-extent, so the pile can never be thrown out
  of reach.
- Readability: HUD text 7.32:1 to 9.06:1 against the sky, menu text 10.82:1 to 18.63:1.
- Tap targets: 210 to 255 px, about 12.1 to 14.7 mm on a 440 dpi phone, 1.46 times the 48 dp minimum.
- Buttons: PLAY 440x150, PROFILE 400x110.

## What I am not happy with

The build has never run on a phone. Every number above was measured in the editor at 1080x1920 on a
desktop. The scene is small on purpose - one ball, ten jacks, one canvas, no realtime shadows, no
post-processing - so I have an argument for 30 FPS on a cheap Android phone, and an argument is not a
measurement.

Nobody else has played it either. I can measure contrast and tap size; I cannot measure whether a
child follows the ball with their eyes, or whether a tight scatter reads as hard or as unfair. The
honest position is that the rules are verified and the experience is assumed.

There is also no pause and no quit. A run that is abandoned is not recorded, which means the profile
quietly rewards people who finish and forgets the ones who walked away.

## What I will do next

Build the `.aab`, run one full session with the Profiler on a 2 GB phone, and put the build in front
of three to five people who played jackstone as children - watching where they fail rather than
asking whether they liked it. Then pause and quit, so an abandoned run can be recorded, and a screen
to choose between the light, medium and heavy balls that already exist as data but are never shown.

## Signature

![Shandy Anne Mauricio](Evidence/signature.png)

**Shandy Anne Mauricio**
Signature over Printed Name
