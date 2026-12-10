# Week 17 Reflection

| | |
|---|---|
| Name | Shandy Anne Mauricio, 23-10039 |
| Game | JACKS, a Jackstone game |
| Theme | Philippine Games and Sports |
| Week | 17 - final refinement and release candidate |
| Release candidate | 1.0.0-rc1, Android version code 7 |
| Repository | https://github.com/shandyanne/Jackstone, branch `main` |

## What this week was

For sixteen weeks the game only had to work in front of me. This week it had to be a thing I could
hand to somebody: an installable file with a version number, a screen that explains itself, a way to
pause, a way out, and a record of what was checked and what was not.

That is a different job from adding a feature, and it found different kinds of bugs - not "the ball
behaves strangely" but "the build does not exist yet".

## The build that would not build

The first Android build failed in ninety-one seconds with twenty-five compiler errors. Every one of
them was the same sentence: `The type or namespace name 'MenuItem' could not be found`. My whole
evidence toolkit - the check driver, the screenshot capture, the usability audit - sat in a folder
called `EditorTools`, and Unity only treats a folder called exactly `Editor` as editor-only. Inside
the editor those scripts compiled fine, because the editor has `UnityEditor` available. Inside a
player build it does not, so every menu item in them was an error.

Sixteen weeks of green ticks from the editor had told me nothing about this. The editor was the one
place the mistake could not show up.

The fix is a folder rename: `Assets/EditorTools` became `Assets/Editor`, which is the same convention
the project already used for the scene builder. The rebuild then got as far as IL2CPP, which is the
first point where I could believe the package was real.

## The number I had been measuring wrongly

My usability audit measured every visible text against the background behind it. For a menu button,
the background I used was the menu panel, not the button painted on top of it. White text on the blue
button is not white on navy, and the honest ratio is about 4.1:1 - under the 4.5:1 the audit itself
calls a pass.

I fixed the audit first, so it composites a button's own colour, and then fixed the button: the blue
is slightly deeper, and every label now measures 5.03:1. That is the order that matters. If I had
tuned the colour against the wrong background I would have "passed" with a number that meant nothing.

## The gaps I closed

The release candidate adds exactly what the module's checklist asks for and what the earlier builds
did not have:

- **HOW TO PLAY**, seven rules in the order a round happens, because the game had never explained
  itself to anyone who had not played jackstone.
- **CREDITS**: author, course, theme, engine versions, and the build string, filled from
  `Application.version` so it can never disagree with the binary it is inside.
- **EXIT** on the title, and a version line at the bottom of the title screen.
- **PAUSE** with RESUME, RESTART RUN and QUIT TO TITLE. The round clock stops with the ball, and an
  abandoned run is recorded as a run - with the score and rounds reached - instead of being lost.

The pause panel is also the first thing in the game that ever recorded a run the player did not
finish, which was on the "remaining work" list from Week 15.

## The release identity

The build had been shipping with Unity's template application id,
`com.Unity-Technologies.com.unity.template.urp-blank`. Nobody would have noticed until the package was
on a phone and every install shared an identity with every other Unity template project. The release
candidate is `com.mauricio.jackstone`, version `1.0.0-rc1`, version code 7, installed as its own app.

I only found it because I printed every player setting next to the build instead of trusting the plan
document that said it was already set.

## What is proven, and what is not

Proven, on this machine: 59 of 59 rules checks, 15 of 15 save checks, every text and tap target in the
audit passing, six screenshots of the six screens the module asks for, and an APK built from the
tagged source.

Not proven: that it runs on a phone. `adb devices` returns an empty list - there is no handset
attached - so the install-and-run checkpoint is recorded as blocked, not passed. And nobody else has
played it, so the first real feedback is still ahead of me.

## What I will do next

Week 18 is the last one: put the build on a real phone, watch three to five people play it without
help, and fix what they actually trip over rather than what I assume they will. Then the store
listing, the screenshots for it, and the submission build.

## Signature

![Shandy Anne Mauricio](Evidence/signature.png)

**Shandy Anne Mauricio**
Signature over Printed Name
