# Week 13 Reflection

| | |
|---|---|
| Name | Shandy Anne Mauricio, 23-10039 |
| Game | Jackstone (shown in the game as JACKS) |
| Theme | Philippine Games and Sports |
| Week | 13 - Secure Player Data and Responsible Development |
| Build | 0.3.0 |
| Repository | https://github.com/shandyanne/Jackstone, branch `main`, tag `v0.3` |
| Commit | `31cc5df`, also written in `Evidence/repo_state.txt` |

## What I did this week

Up to last week my game only remembered one thing: the best score, kept in `PlayerPrefs` with no
protection at all. This week I gave it a real player profile. The player types a name on a new
PROFILE screen, and from then on the game remembers their runs, clears, misses, best score and five
best runs.

Everything is in one file, `Jacks/profile.json`, inside the game's own folder. Only one script
touches it, `Assets/Scripts/Core/PlayerProfile.cs`; the panel calls `SetName`, `ResetProfile` and
reads values. I did it that way so that when the save goes wrong there is one place to look.

The file is signed: a SHA-256 hash of the data plus a 16-byte salt the game makes on the phone the
first time it saves. On load I compute the hash again; if it differs I rename the file to
`profile.json.bad` and start fresh, and the reason is shown on the panel from
`PlayerProfile.LastError`.

## What the game looks like now

The panel is in the PT5 document with all five screenshots (E1 to E5), and the SA5 document has a
shot of the round itself. `E3_best_runs.png` is my favourite, because it is the first time the game
showed me work from a previous session: ten runs, nine cleared, and my five best scores in order.

## The hard part

The hard part was not the JSON. It was deciding how much protection this game needs. The textbook
answer is an account, and my first thought was Firebase. But this is an offline game with a nickname
and a score on a cheap phone, and an account would collect an e-mail address to protect nothing. I
chose a local profile, and then had to be honest about it: the signature stops a score being edited
in a file manager and stops a copied save working on another phone, because the salt is not in the
file. It does not stop root access and it does not encrypt anything. Both limits are written into
PT5.

## What went wrong, and what I changed

**The panel was hard to read.** My first screenshots showed the jacks and the ground through the
text: the backdrop was 96% opaque, which in this renderer is not as solid as it sounds. The same
screen also said "Type a name, then SAVE" twice. I made the backdrop fully opaque, split the two
lines into a hint and an instruction, and took the screenshots again.

**Two of my checks were wrong, not the game.** On the first run of `Week13Checks`, L11 and L14
failed. L11 changed the salt and then tried to restore it, but the store had already moved the file
away, which is exactly what it is supposed to do. L14 searched my source for the word "Firebase" and
matched the scanner's own list of words. I fixed the two checks instead of loosening the game code.

**My gameplay screenshots were wrong twice.** The first captured the ball still in the hand, because
`BallController.Toss` starts the round itself and I had already started it ("Toss ignored in state
Toss"). The second captured the CLEAN screen after play mode had already stopped, so it had no UI at
all. I fixed the order and waited a frame after each capture; the gameplay picture in the SA5
document is the third try.

## What I can show for it

- `Evidence/week13_checks.log` - fifteen checks, 15 passed, 0 failed, run in a scratch folder so my
  real save is never touched.
- `Evidence/E1_profile_empty.png` to `E5_menu_profile_button.png` - the panel as the player sees it.
- `Evidence/G1_gameplay_toss.png` and `G2_clean_result.png` - the game around the panel.
- `Evidence/data_flow.svg` - where each piece of data goes.
- `Evidence/secret_scan.txt` - no keys, no cloud package, and the ignore rules that keep the
  reference documents out of this repository.
- `Evidence/HOW_TO_RERUN.txt` - the two menu commands that reproduce all of it.

## What I am not happy with

My run is only saved when I clear all ten rounds, because there is still no pause or quit button, so
a player who stops halfway is not counted. There is one profile per install, not one per player. And
nobody else has played this yet: every result came from the editor, not from a phone in someone's
hand.

## What I will do next week

Week 14 is usability and accessibility. First I will add pause and quit, because without it the
profile cannot record an abandoned run and a usability test would undercount exactly the players who
gave up. Then I will measure what this week assumed: whether the toss is readable, and whether a jack
is big enough to tap on a small screen.

## Declaration

I confirm that this reflection describes my own development experience and that all assistance,
including AI assistance, has been disclosed. AI help was used to scaffold the profile code and the
check scripts and to help with the wording of these documents. I compiled, ran and reviewed every
change, found the problems above by looking at the screenshots and the log, and can explain every
file and check named here.

![Shandy Anne Mauricio](Evidence/signature.png)

**Shandy Anne Mauricio**
Signature over Printed Name
