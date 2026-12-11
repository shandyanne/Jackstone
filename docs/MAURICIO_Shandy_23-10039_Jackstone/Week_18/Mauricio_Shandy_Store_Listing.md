# Store Listing — JACKS 1.0.0

Everything a store page needs, written as the text that would actually be pasted into the listing.
Screenshots are the six in `Evidence/`, captured at 1080 x 1920 on the final build.

## 1. Identity

| Field | Value |
|---|---|
| App name | JACKS |
| Package | `com.mauricio.jackstone` |
| Version | 1.0.0 (code 8) |
| Category | Games / Casual |
| Tags | jackstone, Filipino street game, timing, reflex, single player, offline |
| Price | Free |
| In-app purchases | None |
| Ads | None |
| Network required | No |

## 2. Short description (79 characters)

```
Toss the ball, grab the stones, catch it. A Filipino street game in one hand.
```

## 3. Full description

```
JACKS is the Filipino street game of jackstone, in your hand.

A small ball goes up. Before it comes down you pick stones off the ground, then
catch the ball after one bounce. That is the whole game — and it gets harder
every round.

Ten stages, ONES to TENS: stage one asks for one stone per toss, stage ten asks
for all ten. The stage name and the count are on screen the whole time. Clear all
ten and the run is yours.

One thumb is enough. Swipe up to toss, tap the stones to grab, catch the ball
before it bounces twice. The count in the corner always tells you how many the
stage wants, so you never have to remember.

- Ten stages, one to ten stones
- Best score, runs and clears kept between sessions, with the five best runs listed
- Built for cheap phones: about 42 MB, no downloads after install, no network needed
- Plays in portrait, in two to five minute sessions, with no account and no network

No ads. No purchases. Nothing collected, nothing sent.
```

## 4. Content rating and permissions

| Question | Answer |
|---|---|
| Violence, blood, gore | None |
| Fear, horror | None |
| Sex, nudity | None |
| Drugs, alcohol, gambling | None |
| Simulated gambling | No — the game is a physical-skill game, with no wagering of any kind |
| User-generated content | None |
| Location, contacts, camera, microphone | The app declares none of them |
| Declared permission | `android.permission.INTERNET` |

The one permission needs explaining, because a player will see it on the page. Unity adds INTERNET
automatically when the Android player setting **Internet Access** is left on Auto. The game makes no
network calls at all: there is no account, no analytics, no score upload and no asset download. The
permission is inherited from the engine, not used by the game.

Two ways to deal with that, both honest:

1. Leave it and say so here, which is what this build does.
2. Add a manifest override that removes it, then rebuild — about seven minutes of build time and one
   more pair of artefacts to re-verify.

It is listed as an open item rather than quietly ignored.

## 5. Screenshots and captions

| File | Caption for the listing |
|---|---|
| `Evidence/S1_title.png` | JACKS, built on the Filipino street game of jackstone |
| `Evidence/S2_how_to_play.png` | Toss, grab, catch — the whole rule set on one screen |
| `Evidence/S3_credits.png` | Made by Shandy Anne Mauricio, for the Philippine Games and Sports theme |
| `Evidence/S4_round.png` | One stone, one toss: stage ONES |
| `Evidence/S5_round_clear.png` | The round is bagged and the next stage unlocks |
| `Evidence/S6_pause.png` | Pause at any time; the run is kept if you leave |

![S1 — the title screen of the final build, showing v1.0.0.](Evidence/S1_title.png)

![S4 — a round in progress: the ball is up, the jacks are on the ground, the count and the score are live.](Evidence/S4_round.png)

All six are exactly 1080 x 1920, captured from the shipped source, and the version line on the title
reads `v1.0.0` so the screenshots cannot drift away from the binary.

## 6. Graphics the listing still needs

| Asset | State |
|---|---|
| App icon, 512 x 512 | Still Unity's default icon. It has to be drawn before an upload. |
| Feature graphic, 1024 x 500 | Not made yet. |
| Screenshots | Done — the six above. |

## 7. Privacy statement

```
JACKS collects nothing. It has no account, no analytics, no advertising and no
server. The only data it writes is your best score, your runs and clears, and the
five best runs, stored on the phone itself, and uninstalling the app removes it.
```

## 8. Before this page goes live

1. Draw the icon and the feature graphic.
2. Create a release keystore and sign the `.aab` with it — the artefacts here are debug-signed.
3. Upload the bundle, add the six screenshots and paste the copy above.
4. Decide whether to keep or remove the INTERNET permission (section 4).
