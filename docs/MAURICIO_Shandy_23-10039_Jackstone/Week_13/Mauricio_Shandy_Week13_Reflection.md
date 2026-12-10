# Week 13 Reflection - Secure Player Data and Responsible Development

| | |
|---|---|
| Game | Jackstone (JACKS) |
| Theme | Philippine Games and Sports |
| Week | 13 |
| Build | 0.3.0 |
| Repository | https://github.com/shandyanne/Jackstone, branch `main`, tag `v0.3` |
| Commit | recorded in `Evidence/repo_state.txt` |
| Component | `Assets/Scripts/Core/PlayerProfile.cs`, `Assets/Scripts/UI/UIManager.cs` (`Panel_Profile`) |

## What I implemented this week

Before this week the game had one piece of memory: the best score, kept in `PlayerPrefs` under
`Jacks.BestScore`, unprotected. What I added is a real profile: a typed name, runs finished, runs
cleared, misses, and a board of the five best runs. It is one JSON file in the app's private folder,
`Jacks/profile.json`, and the only code that touches it is `PlayerProfile.cs`; the UI calls
`SetName` and `ResetProfile` and reads properties, and never opens the file itself.

The part I spent the most time on is the signature. Every save writes a SHA-256 hash over the
payload using a 16-byte salt generated on the phone at first save and kept in `PlayerPrefs`. On load,
the game re-serialises the payload it just parsed and recomputes the hash; if the two differ, the
file is not trusted, it is moved to `profile.json.bad`, and the game starts fresh instead of
crashing or quietly accepting an edited score.

## Evidence from the week

- `Evidence/week13_checks.log` is the output of `Assets/EditorTools/Week13Checks.cs`. Fifteen checks,
  15 passed, 0 failed. They run in a scratch folder so my own save is never touched.
- `Evidence/E1_profile_empty.png` through `E5_menu_profile_button.png` are the panel as the player
  sees it, captured from the running game at 1080x1920 by `Week13Screenshots.cs`.
- `Evidence/data_flow.svg` is the diagram I used to decide what belongs in the profile and what does
  not: name and run history into the file, salt into `PlayerPrefs`, and nothing at all over the
  network.

## The difficulty, and what I did about it

The hard part was not writing JSON. It was deciding how much protection this game actually deserves.
An account system would have been the textbook answer, and it would have been wrong here: this is an
offline children's game with a nickname and a score, and a login screen would collect an e-mail
address to protect nothing. I settled on a local profile after working through the module's
proportionality wording, and then I had to be honest about what a local signature can and cannot do.
It stops a player editing their score in a file manager and it stops a copied save working on another
phone, because the salt is not in the file. It does not stop root access, and it does not encrypt
anything. Both of those limits are written into PT5 section 5 rather than left out.

The second difficulty was the one the evidence caught. My first screenshot pass looked wrong: the
panel's backdrop was 96% opaque, and in linear colour blending that still let the coloured jacks and
the purple ground show clearly through the text. The same screen also said "Type a name, then SAVE"
twice, once as the panel hint and once as the status line. I only noticed because I opened the PNG
instead of trusting that the capture had worked. I made the backdrop fully opaque and split the two
lines into a hint ("Your profile stays on this phone") and a prompt ("Type a name, then SAVE"), then
captured the screenshots again.

## A decision that changed because of a test

The first time I ran the checks, two of them failed (L11 and L14). Neither failure was in the game.
L11 changed the salt and then tried to restore it, but by then the store had already quarantined the
file, correctly, so the restore had nothing to load. L14 searched the source for the word
"Firebase" and matched the scanner's own list of words. I fixed both checks rather than loosening
the game code, because the failures were in the way I was proving things, not in the thing being
proven. That run is described in PT5 section 6 with its real numbers, and the log that ships is the
passing one.

## Self-assessment

What is solid: the store is a single file with one owner, the panel is a screen a player can use, and
fifteen checks and five screenshots reproduce with two menu commands. The 0.2 best score is migrated
rather than lost, which I checked explicitly (L12). What is weak: a run is banked only when all ten
rounds are cleared, because there is no pause or quit action, so a player who leaves halfway is not
counted; the profile is one per install, not one per player; and no real person has played this yet.

## Next action

Week 14 is usability and accessibility, so the first thing I will do is measure the two things this
week's design assumed: that a toss is readable, and that a jack is big enough to tap on a small
screen. I will add a pause/quit action first, because without it the profile cannot record an
abandoned run, and the usability session would undercount exactly the players who gave up. That is
the priority because it is the one gap where the data I am now collecting could mislead me.

## Declaration

I confirm that this reflection describes my own development experience and that all assistance,
including AI assistance, has been disclosed. In this week's work, AI assistance was used for code
scaffolding, test harness structure and document editing; I compiled, ran and reviewed every change,
found the two harness failures and the panel contrast problem myself, and I can explain each file
and check named above.
