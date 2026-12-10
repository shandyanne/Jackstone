# Jackstone 0.4 - the Scatter Phase

| | |
|---|---|
| Student | Shandy Anne Mauricio, 23-10039 |
| Game | Jackstone (shown in the game as JACKS) |
| Theme | Philippine Games and Sports |
| Build | 0.4.1 (Android version code 5) |
| Repository | https://github.com/shandyanne/Jackstone, branch `main`, tag `v0.4.1` |
| Previous builds | 0.4.0, tag `v0.4`; 0.3.0, tag `v0.3` |

> **This note describes build 0.4.1.** From 0.5.0 the scatter happens once at the start of a run and
> the jacks stay on the spots they landed on for all ten rounds; the Week 14 package documents that
> rule and the accessibility work.

## 1. What this build adds

Up to 0.3 every round started with the ten jacks already lying apart on the floor. That is not how
the game is played. In real jackstone the jacks are thrown down first, and the throw is part of the
round: a wide, even throw is easy to play, a tight pile is not.

Build 0.4 adds that throw as a **scatter phase** at the start of every round.

1. The ten jacks start in a pile in the middle of the play area.
2. The player flicks the ball into the pile.
3. The jacks fly apart and settle.
4. The ball comes back to the hand, and the ordinary toss-and-pick-up phase begins.

### Fixed in 0.4.1

- **A tap on a jack was swallowed.** With the required number already in the hand, a tap that hit a
  jack was treated as a grab attempt and never reached the catch, so a player who did everything
  right still lost the round to a bounce. A tap on a jack now falls through to the catch.
- **The scatter ball did not leave the ground.** It was aimed straight at the pile and travelled in
  a flat line into the jacks. It is now a real lob: it rises about a metre above the hand, comes
  down on the pile, and only then scatters the jacks.
- **A tap during the scatter did nothing.** The player had to drag; a tap now throws a gentle flick
  at the pile, so the phase can never stall.
- **Warnings are gone.** The console no longer reports velocities written to kinematic jacks, and
  the dust puff no longer changes a playing particle system.

## 2. A round now

| Step | What happens | What the player does |
|---|---|---|
| 1. Scatter | Ten jacks wait in a pile of about 0.6 m radius | Drag toward the pile and release |
| 2. Rating | The spread is rated Mahina, Ayos or Mahusay | Nothing - it lasts about a second |
| 3. Toss | The ball is back in the hand, the round counter is set | Swipe up, or tap the ground |
| 4. Pick up | The ball is in the air | Tap the jacks, or drag across several |
| 5. Catch | The required number is in the hand | Tap anywhere |

The stage rules have not changed. One round asks for one jack (Ones), the last asks for all ten
(Tens). Clearing all ten rounds still wins the game, and the profile still banks the run.

**The ball may bounce once.** It touches the floor, comes back up, and the player can still catch it
after that bounce. The second touch ends the round, and so does catching with too few jacks in the
hand, or losing the ball to the six-second timeout. This is the rule the classic game is played by:
the jack has to be in the hand before the ball comes down for the second time.

## 3. How the scatter is calculated

The pile is placed by `StoneSelector.PlacePile`: one jack in the middle, three on a 0.42 m ring and
six on a 0.80 m ring, each at a slightly different tilt.

The flick gives the ball a direction and a speed:

- **Direction** comes from the drag. The aim line is drawn from the ball to the point under the
  finger, clamped to the play area, and the drag distance sets the power.
- **Speed** is `Lerp(flickSpeed * 0.22, flickSpeed * 1.0, power) * pushStrength`, so a slow drag
  nudges the pile and a fast one drives the ball through it.
- **Spread** comes from an impulse added to every jack at the moment of impact, pushed away from the
  pile centre and falling off with distance, so the near jacks move further than the far ones.

After the impulse the jacks settle for up to 2.4 s. As soon as they are still (0.35 m/s or slower
after 0.8 s) the phase ends: each jack is clamped inside the 1.45 m play area, set kinematic and put
to sleep, and the ball is returned to the hand.

## 4. The rating

The rating is the average distance of the ten jacks from the middle of the pile.

| Average spread | Rating | Text |
|---|---|---|
| 1.05 m or more | 3 | Mahusay! |
| 0.85 m to 1.05 m | 2 | Ayos |
| below 0.85 m | 1 | Mahina |

The rating is not only a message: a clear is worth 100 points, plus a speed bonus of up to 90, plus
the rating times 10. A great scatter is worth 30 points and an even field to pick from.

![V1 - the start of every round: the ten jacks in a pile, the blue ball in the hand, and the prompt to flick.](Evidence/V1_scatter_pile.png)

![V2 - dragging toward the pile: the aim line points where the ball will go and the power meter fills along the bottom.](Evidence/V2_aim_line_power.png)

![V2b - the throw leaves the hand: the ball lobs about a metre above the pile before it comes down on the jacks.](Evidence/V2b_scatter_arc.png)

## 5. Touching jacks

A tight scatter is harder because of the touch fault. When a jack is picked up and another jack is
within 0.34 m of it, the round fails with "Touch fault - two jacks were touching". That is the rule
that punishes a weak flick: the jacks that stayed in a clump cannot be picked up one at a time.

![V3 - a full-power flick: the pile is spread, the rating says Mahusay!, and the jacks are far enough apart to pick up.](Evidence/V3_scatter_rating.png)

## 6. Ball stats

The ball is a data asset now, so more balls can be added without touching code. The catalogue lives
in `Assets/Resources/BallCatalog.asset` and is loaded when the game starts.

| Asset | Mass | Bounciness | Push strength | Flick speed |
|---|---|---|---|---|
| `Ball_Light.asset` | 0.14 | 0.65 | 0.75 | 8.5 |
| `Ball_Medium.asset` (default) | 0.20 | 0.55 | 1.00 | 7.5 |
| `Ball_Heavy.asset` | 0.32 | 0.42 | 1.35 | 6.6 |

To add a ball, use **Create > Jackstone > Ball Data**, set the values, and add it to the catalogue.
Every value is clamped when it is read, so a mistyped asset cannot break the game.

## 7. Controls on the phone

| Action | Input |
|---|---|
| Scatter the pile | Drag toward the pile and release (the aim line and power meter show the flick) |
| Toss the ball | Swipe up, or tap the ground |
| Pick up jacks | Tap a jack, or drag across several |
| Catch the ball | Tap anywhere once the required number is in the hand |

## 8. Verification

The scatter phase is covered by a play-mode check driver that runs inside the editor and writes its
own log: **Tools > Jackstone > Run Scatter Checks (press Play first)**.

![V4 - after the scatter, the ordinary toss phase: the jacks stay where they landed.](Evidence/V4_toss_after_scatter.png)

- `Evidence/scatter_checks.log` - 55 checks, 55 passed, 0 failed.
- The checks cover the pile at the start of a round, a weak flick (0.78 m, Mahina), a full flick
  (1.30 m, Mahusay!), the play-area clamp, the frozen jacks, a real toss that leaves the hand, a
  clear that pays the scatter bonus, the touch fault, the wrong count at Threes, a retry that reuses
  the same ten jacks, the bounce rule (the round survives the first bounce and fails on the second
  with "The ball bounced twice"), the height of the scatter lob, and a catch made by tapping
  directly on a jack.
- The five screenshots in this document are captured by **Tools > Jackstone > Capture Scatter
  Screenshots (press Play first)** at 1080x1920, the same aspect as the phone build.
- The Week 13 data checks were re-run after this build and still pass 15 of 15.

![V5 - the end of a cleared round: the score includes the speed bonus and the scatter bonus.](Evidence/V5_clean_result.png)

## 9. What went wrong while I built it

**The ball never left the hand.** `BallController.Toss` opened the round itself by calling
`GameManager.BeginToss`, so when a script (or a future pause screen) opened the round first, the toss
aborted and the ball stayed in the hand. The round still looked alive until the ball failed a
timeout. `Toss` now skips that call when the round is already open.

**A full-power flick was not always great.** The first measurement of a clean full flick was 1.03 m
of spread, just under the 1.05 m limit, so the best flick earned only Ayos. I raised the maximum
scatter impulse from 0.090 to 0.128 and measured again: 1.30 m and Mahusay!, with the weak flick
still at 0.78 m and Mahina.

**The console filled with warnings.** The jacks were marked kinematic before their velocity was
cleared, which Unity reports as "Setting linear velocity of a kinematic body is not supported". The
order is now velocity first, kinematic second, in every place a jack is moved or grabbed.

**The floor was still pink.** The 0.2 build changed the sky to blue but left the ground a mauve
pink, which reads as a pink background on a phone. The floor is now a light blue and the scene
matches the blue ball, so the jacks in yellow, red, green and blue are the only strong colours.

**The first bounce ended the round.** The 0.3 build stopped the round the moment the ball touched
the floor, which is stricter than jackstone is played: the player is allowed one bounce and has to
have the jacks in the hand before the ball comes down again. The ball now counts its ground contacts
(contacts with a jack are ignored), the first one is reported in the log and on the HUD, and only the
second one fails the round.

**Two input bugs made a correct round look like a miss.** The player could pick up the right number
of jacks and still lose, because a tap that landed on a jack was consumed as a grab attempt and the
catch never ran - and the jacks cover most of the floor. The input now checks the target first: once
the count is reached, any tap is a catch. In the same pass I found the scatter throw was aimed at the
jacks, so it slid along the floor instead of being thrown; it is a lob now, and the check driver
asserts that the ball peaks above 1.05 m so the bug cannot come back unnoticed.

## 10. Cost on a cheap phone

- Only the ball and the ten jacks are dynamic during the scatter; everything is kinematic again
  before the round continues.
- No object is created during play. The same ten jacks are placed, scattered and reset.
- One small particle burst (eight particles) is the only effect.
- No new draw calls: the jacks reuse the four existing materials.

## 11. Known limitations

- The scatter uses physics, so a flick at the same power can land a few centimetres apart between
  runs. The rating is deliberately coarse (three levels) so that small differences do not change it.
- The ball catalogue only exposes the medium ball in play. Light and heavy exist as data and are
  ready to be unlocked later, but there is no ball-selection screen yet.
- The pile position is fixed in the middle of the play area; a player cannot choose where to throw.
- Still untested on a real low-end phone; every measurement here is from the editor.

## 12. Next

The next build takes the player data work into Week 14: a pause and quit action so an abandoned run
can be recorded, then the usability test the plan already names - whether the toss is readable, and
whether a jack is big enough to tap on a small screen.

## Signature

![Shandy Anne Mauricio](Evidence/signature.png)

**Shandy Anne Mauricio**
Signature over Printed Name
