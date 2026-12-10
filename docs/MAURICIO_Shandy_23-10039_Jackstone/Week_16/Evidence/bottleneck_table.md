# Bottleneck table - JACKS 1.0.0-rc1

Measured with `Assets/Editor/Week16Profiler.cs` in Unity play mode, uncapped
(`Application.targetFrameRate = -1`, `vSyncCount = 0`), 1080x1920 requested, three 20 s runs of
scripted play (scatter, toss, grab, catch, next round) and one 10 s idle control run.

Machine: AMD Ryzen 5 5600G, NVIDIA GTX 1070, Windows 10, Unity 6000.6.0f1, editor play mode.

## The numbers

| Phase | Frames | Avg frame | p95 frame | Avg main thread | GC allocated | Managed heap |
|---|---|---|---|---|---|---|
| Control - title/menu, nothing happening | 5860 | 1.71 ms | 2.35 ms | 1.70 ms | 9.53 KB/frame | 79.4 MB |
| Run 1 - scatter + rounds | 11814 | 1.69 ms | 2.24 ms | 1.69 ms | 9.70 KB/frame | 81.6 MB |
| Run 2 | 11961 | 1.68 ms | 2.19 ms | 1.67 ms | 9.69 KB/frame | 81.0 MB |
| Run 3 | 11867 | 1.69 ms | 2.24 ms | 1.68 ms | 9.69 KB/frame | 83.2 MB |
| Budget at 60 fps | - | **16.67 ms** | - | - | - | - |

## What the numbers say

| Finding | Evidence | Consequence |
|---|---|---|
| The game costs effectively nothing on the CPU | gameplay 1.68-1.69 ms against a 1.71 ms idle control - a delta of **-0.02 to +0.01 ms**, inside the noise of the machine | no CPU optimisation is worth doing |
| The 9.5 KB per frame is the editor, not the game | the control run, which drives no gameplay at all, allocates 9.53 KB/frame; playing adds **0.16 KB/frame** (about 10 bytes per frame at 60 fps) | no GC pressure in the play loop; a collection is not what a player would ever feel |
| Headroom | 1.69 ms average, 2.24 ms at p95, against 16.67 ms | the frame at 60 fps uses about **10-13 % of the budget** on this machine |
| What is not measured | GPU time is not available in editor play mode | the real risk on a 2 GB phone is fill rate, not CPU |

## What the data did and did not justify

The only per-frame waste the code showed under scrutiny was the shadow pass: every one of the ten
jacks rewrote its shadow's transform **every frame**, including the ten seconds of a round when
nothing moves.

| Version | Shadow transform writes per second | Frame time |
|---|---|---|
| shipped code | 600 (10 jacks x 60 fps) | 1.68-1.69 ms |
| with a "only when it moved" gate | **0 at rest**, 145-156 during play | 1.81-2.00 ms avg (the control run also moved from 1.71 to 2.03 ms in the same session, so the difference is machine noise) |

The gate removed 600 transform writes a second and changed the frame time by nothing measurable. It
was **not shipped**: the release candidate is frozen, the freeze allows only defect corrections, and
a change whose effect cannot be measured is not a defect correction. It is recorded here, measured,
for the Week 18 submission build, where it is free to take.

## Where the remaining time would go on a phone

| Candidate | Why it is the next thing | Status |
|---|---|---|
| Fill rate: 1080 x 1920 with a full-screen sky, 11 transparent shadow quads and a ground plane | Android GPUs at 2 GB are bandwidth-limited; this is the only cost that scales with the device | not measurable here, no GPU counter in editor play mode |
| Physics: 11 rigidbodies, 50 Hz fixed step | only the ball and, during a scatter, the jacks are awake; the jacks are frozen the moment they settle | already minimised |
| Draw calls: about 24 renderers, four shared materials | well under the 30-draw-call target in the Week 1 plan | no action |
| Audio: five synthesised clips, no files | nothing on disk to decode | no action |
