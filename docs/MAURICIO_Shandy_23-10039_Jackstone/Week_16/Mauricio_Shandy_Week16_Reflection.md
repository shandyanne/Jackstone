# Week 16 Reflection

| | |
|---|---|
| Name | Shandy Anne Mauricio, 23-10039 |
| Game | JACKS, a Jackstone game |
| Theme | Philippine Games and Sports |
| Week | 16 - performance, optimisation and packaging |
| Release | 1.0.0-rc1, Android version code 7 |

## What I set out to do

The plan for this week was one line long: make it faster and put it in the store format. I expected to
find something slow. I found that the game was already fast and the packaging was the work, and the
useful part of the week turned out to be learning how to tell the difference.

## The measurement that was measuring the wrong thing

My first capture looked like a disaster. The main thread reported 16.65 ms a frame, which is exactly
the 60 fps cap I had set for the game, and exactly what a game using all of its budget looks like. It
was the cap. The game was sitting there waiting for the next frame and I had recorded the waiting as
work.

Turning the cap off for the capture changed everything: 1.69 ms a frame, with the 95th percentile at
2.24 ms. Against a 16.67 ms budget that is about a tenth of what a frame is allowed to cost.

The lesson is not "the game is fast". It is that a number is only evidence if I know what produced
it, and for a while I did not.

## The control run

The second thing I got wrong was the memory. The capture showed about 9.7 KB allocated every frame,
which sounds like a game that would stutter every few seconds on a cheap phone. Before changing
anything I added a control run: ten seconds on the title screen with nothing happening.

The control allocates 9.53 KB a frame. Playing adds 0.16 KB. So almost all of that is the editor's
own frame loop, and the game itself allocates about ten bytes a frame - nothing. If I had trusted the
first number I would have spent a week optimising the editor.

## The change I did not ship

The one real waste in the code is that all ten jacks rewrite their shadow every frame, even when they
have not moved for ten seconds. I built the gate, and it works: shadow writes went from 600 a second
to zero while a round is still.

The frame time did not move. Not by a tenth of a millisecond, beyond the noise of the machine - and I
know it is noise, because the control run moved by more than the change did.

So I took it out. The release candidate is frozen and the freeze allows defect corrections; a change
with no measurable effect is not a correction, and shipping it would mean the file on the phone no
longer matched the tag it came from. It is measured and written down for the submission build
instead.

## The packaging

The store takes an `.aab`, so I built one alongside the `.apk`: 42.04 MB against 42.70 MB, 424 entries
against 415, with `BundleConfig.pb` and the dex under `base/` where a bundle puts it. Both are the
same version, the same code, and the same settings, and both were built with 0 errors.

That is the part of this week that a player will actually receive.

## What I am not happy with

Everything here was measured on a desktop. The frame is probably GPU-bound on a phone because of fill
rate - a full-screen sky and eleven transparent shadow quads at 1080 x 1920 - and I have no way to
measure that in the editor. So I have a strong CPU result, a memory result, and a GPU risk I can only
describe.

There is still no phone attached. `adb devices` returns an empty list, which is why neither artefact
has ever been installed by anyone.

## What I will do next

Week 18 is the last week: put both artefacts on a real handset, watch three to five people play,
and submit. If the phone does turn out to be fill-rate bound, the fix is already on the list - the
shadow gate and a lower render scale - and both are cheap.

## Signature

![Shandy Anne Mauricio](Evidence/signature.png)

**Shandy Anne Mauricio**
Signature over Printed Name
