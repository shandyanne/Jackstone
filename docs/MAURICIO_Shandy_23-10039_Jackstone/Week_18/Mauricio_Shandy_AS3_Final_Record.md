# AS3 — Final State of the Build

The performance work finished in Week 16; this is the record of what actually went into the shipped
build, what it costs, and what the numbers do not cover.

| | |
|---|---|
| Student | Shandy Anne Mauricio, 23-10039 |
| Game | JACKS, a Jackstone game |
| Theme | Philippine Games and Sports |
| Build | 1.0.0, version code 8, tag `v1.0.0` |
| Engine | Unity 6000.6.0f1, URP 17.6.0, IL2CPP, ARMv7 + ARM64 |

## 1. The one optimisation that shipped

`Assets/Scripts/Stones/StoneView.cs` no longer writes a jack's shadow transform every frame. It writes
only when the jack has actually moved:

```csharp
Vector3 position = transform.position;

if (!popping && Mathf.Abs(position.x - shadowAnchorX) < 0.0005f &&
    Mathf.Abs(position.z - shadowAnchorZ) < 0.0005f)
{
    return;
}
```

Ten jacks at 60 frames a second is 600 transform writes a second for objects that are, most of the time,
sitting perfectly still in the pile. The gate turns that into zero.

It was measured in Week 16 and held back from `v1.0.0-rc1` on purpose. The rule I set for the freeze was
that a change with no measurable effect on frame time is not a defect fix, so it has no business entering
a release candidate days before a deadline. It enters `1.0.0`, where there is room to verify it.

## 2. What the measurement said

Both captures are the same harness, the same scene, the same machine, three 20-second runs of scripted
play plus a control of the title screen doing nothing. Source files are in `Week_16/Evidence/`.

| | Baseline (no gate) | Gated |
|---|---|---|
| Control, average frame | 1.71 ms | 2.03 ms |
| Gameplay, average frame | 1.68 – 1.69 ms | 1.81 – 2.00 ms |
| Gameplay, 95th percentile | 2.19 – 2.24 ms | 2.53 – 2.92 ms |
| Shadow writes at rest | 600 / s | 0 / s |
| Shadow writes during play | 600 / s | 145 – 156 / s |
| Managed heap | 81.0 – 83.2 MB | 81.3 – 83.0 MB |
| Budget at 60 fps | 16.67 ms | 16.67 ms |

The writes are gone, and the frame time is not better. That is the honest reading, and it is the point of
the table: the control run drifted from 1.71 ms to 2.03 ms between the two captures without a single line
of gameplay code changing, so the difference between the columns is smaller than the noise between two
runs of the same build. The gate removes real work; it does not buy frames, because 600 transform writes
were never the bottleneck.

Against a 16.67 ms budget, the game uses about **1.7 ms** — roughly **10 %** of a 60 fps frame — with a
95th percentile under **3 ms**. On paper that is enormous headroom, and a large part of it is headroom
the editor gives me rather than the phone.

## 3. The allocation number, and what it is not

Both captures read about **9.7 KB allocated per frame**. Almost none of it is the game. The profiler runs
inside the editor, and the editor allocates for its own processing every frame whether I want it to or
not; the whole-point-something-megabyte spread in the managed heap comes from that. The game's own share
was isolated in Week 16 and comes to roughly **0.16 KB per frame**, which is a handful of short-lived
objects, not a leak and not a per-frame habit worth restructuring the code for.

I am stating it this way because the raw 9.7 KB figure, quoted alone, looks like a problem and is not one.

## 4. What the shipped build looks like

| | APK | AAB |
|---|---|---|
| Bytes | 44,172,304 | 44,082,885 |
| md5 | `950bda15c02104f8e8a006d13177b994` | `d840be74cf7bc6d1e5b67de932484e8c` |
| Build report | 0 errors, 0 warnings, 182 s | 0 errors, 0 warnings, 211 s |

Both under the 50 MB ceiling the brief set, on two architectures, with no downloaded content at runtime.

## 5. What this evidence cannot say

- **It is an editor measurement.** No phone has ever been attached — `adb devices` is still empty — so
  the 16.67 ms budget has never been tested against the 2 GB low-end handset the brief names. A desktop
  GTX 1070 running an uncapped scene is the easiest possible environment, and the numbers should be read
  as "the game's own CPU work is small", not as "this runs at 60 fps on cheap hardware".
- **The 2.19 ms and 2.92 ms percentiles are the same kind of measurement.** They are useful for spotting
  a spike, not for predicting a mid-range phone.
- **Nothing here measures GPU cost.** The build has no realtime shadows and no post-processing by design,
  which is the reason GPU time was never the question.

The one thing the numbers do establish firmly is that there is no hidden cost in the game loop: 1.7 ms of
main-thread time for ten jacks, a ball and a HUD is small enough that the 2 GB phone target is plausible
rather than hopeful.
