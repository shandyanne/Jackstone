# Week 14 Reflection

| | |
|---|---|
| Name | Shandy Anne Mauricio, 23-10039 |
| Game | Jackstone (shown in the game as JACKS) |
| Theme | Philippine Games and Sports |
| Week | 14 - Usability and Accessibility |
| Build | 0.5.0 |
| Repository | https://github.com/shandyanne/Jackstone, branch `main`, tag `v0.5` |

## What I did this week

Last week I built the scatter phase, and it worked in the editor when I drove it myself. This week I
stopped driving it myself and asked what a stranger would see. The answer was not flattering: a
correct round could still be lost, the ball slid along the floor at the jacks instead of being
thrown, the shadows sat next to the jacks instead of under them, and the white text on the blue sky
was below every contrast rule I could find.

So this week was less "add a feature" and more "look at the screen properly". I wrote a small audit
that measures the game while it plays: it projects each jack into pixels, reads every visible line of
text and computes its contrast, and lists the buttons with their sizes. The numbers are in PT6 and
they decided what I changed.

## The rule change I had to make

The scatter was happening at the start of every round. That is not jackstone. You throw the jacks
once, and then you play the whole set on the ground you were given. Re-scattering every round hid
the cost of a bad throw and made every round feel the same.

Now the run opens with one scatter, the settled positions are recorded, and every round after that
puts the ten jacks back on those exact spots. The check driver measures it: after a cleared round the
jacks move 0.000 m and the next round starts ready, with no second scatter. A retry keeps the same
ground too, which is the honest version of the rule - if my throw was bad, I live with it until I
start a new run.

## The thing I would have missed without measuring

I was sure the HUD was fine. It is white text on a blue sky; it looked fine to me on my monitor. The
audit said 2.29:1 for the count and 2.84:1 for the stage - below the 4.5:1 minimum, and the count is
the number the whole game is about.

I did not want to recolour the text, because the blue scene is the point of the game. I put a
translucent navy band behind the top block and behind the score line instead. White on that band
measures 7.3:1 to 9.1:1. The bands are not clickable, they do not eat the play area, and the ball and
the jacks are still drawn against blue.

## What I fixed in the game itself

**The catch was being swallowed.** Once I had the right number of jacks in the hand, a tap that
landed on a jack was treated as "grab rejected" and never reached the catch - and the jacks cover
most of the floor. The player did everything right and still lost. The input now checks the count
first, so any tap is the catch.

**The scatter throw was aimed at the jacks.** It travelled in a flat line from the hand into the
pile, so it looked like the ball was sliding on the floor rather than being thrown. It is a lob now:
it leaves the hand, rises about a metre, and comes down on the pile. The spread starts where the
ball actually lands.

**The shadows were in the wrong place.** Each jack's shadow was created once where the jack spawned
and never moved, so after a scatter there were ten shadows on an empty patch of floor. The shadow is
now pinned under its jack and sized to it, and the ball's shadow was brought down to the same scale.

**The console was noisy.** Velocities were being written to jacks that were already kinematic, and
the dust puff was changing a particle system while it was playing. Both are fixed; a full run of the
check driver now leaves the console with no warnings and no errors.

## What the numbers say now

- Tap targets: 210 to 255 px, about 12-15 mm on a phone, 1.46x the 48 dp minimum.
- HUD contrast: 7.3:1 to 9.1:1. Menu: 10.8:1 to 18.6:1.
- Buttons: PLAY 440x150, PROFILE 400x110, RETRY/NEXT 460x140.
- No camera movement, no flashing, nothing that depends on colour alone, nothing that needs a
  particular thumb position.
- 59 of 59 play-mode checks pass.

## What I am not happy with

Nobody else has played this build. Every number above was measured by me, in the editor, on a
desktop. A heuristic audit finds the failures a rule can find - it cannot tell me whether a
ten-year-old can follow the ball, or whether the pile is readable in the sun. The touch sizes and the
contrast are real and measured; the experience is still assumed.

## What I will do next

Build the `.aab`, run one full session with the Profiler on a 2 GB phone, and then put the build in
front of three to five people who played jackstone as children, watching where they fail rather than
asking whether they liked it. After that: pause and quit, so an abandoned run can be recorded.

## Signature

![Shandy Anne Mauricio](Evidence/signature.png)

**Shandy Anne Mauricio**
Signature over Printed Name
