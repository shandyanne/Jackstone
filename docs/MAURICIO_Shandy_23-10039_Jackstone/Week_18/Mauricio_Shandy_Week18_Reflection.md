# Week 18 Reflection

| | |
|---|---|
| Name | Shandy Anne Mauricio, 23-10039 |
| Game | JACKS, a Jackstone game |
| Theme | Philippine Games and Sports |
| Week | 18 — final build, store package, and the end of the project |
| Release | 1.0.0, Android version code 8, tag `v1.0.0` |
| Repository | https://github.com/shandyanne/Jackstone, branch `main` |

## What this week was

The last one. Week 17 proved the game could become an installable file; this week it had to become a
package somebody else could read, run and evaluate, with every claim in it traceable to a file in the
folder. Finishing turned out to be less about the game and more about the things around it that had
never been looked at because the game always worked.

## Six screenshots that were the wrong shape

The screenshot tool from Week 17 worked perfectly and produced six images that were useless. The game is
portrait, the canvas is 1080 x 1920, and the captures came back 1304 x 731 — landscape. On the title
screen the buttons ran into the version line and the CREDITS button sat on top of it. Nothing was broken
in the game; the window it was being photographed through was the wrong shape.

Unity does not let a script resize the Game view. I tried the obvious routes and they all failed in
different ways: `Screen.SetResolution` is ignored in the editor, `GameViewSizes` has no accessible
`instance`, `SetPlayModeViewSize` does not resolve. The one that worked was the least obvious —
`GameViewSizes` is a `ScriptableSingleton`, so it is reachable through `ScriptableSingleton<T>.instance`,
and from there `currentGroup` exposes the resolution list. The default list already contained 1080 x 1920
at index 5; nothing had to be added, only selected.

The lesson is not the reflection trick, which is ugly and fragile. It is that my evidence pipeline had a
silent failure mode: it ran, it produced files, and the files were wrong in a way only a human looking at
them would catch. A tool that reports success and a tool that is correct are not the same tool.

## A permission I did not know was there

Reading the finished APK's manifest — something I had never done in seventeen weeks — turned up
`android.permission.INTERNET`. The game has no account, no analytics, no score upload and no server. It
does not open a socket. The permission is Unity's automatic Android setting, which requests it unless
told otherwise.

I found it because the store listing needs a permission list and I refused to write "none" without
checking. There are two honest endings: remove it with a manifest override and rebuild, or declare it
plainly and explain why it is there. This build declares it, in the listing and in the record, and names
the override as an open item. Either answer is defensible. Silently leaving it off the page would not be.

## Deciding what finishing actually means

Some things could not be done from this machine, and pretending otherwise would have made the package
worse than an honest one:

- **There is still no phone.** `adb devices` returns nothing. Every runtime claim in these documents is
  an editor claim, and both the reflection and the AS3 record say so in the same words.
- **The artefacts are debug-signed.** They install and they run, and they cannot be published. A release
  keystore has to be created outside Unity, and no build on this machine can substitute for it.
- **The icon is Unity's default.** A store page needs a 512 x 512 icon and a feature graphic; neither
  exists yet, and both are listed as missing rather than shipped as placeholders and forgotten.

What I would not do is let any of that slip into the documents as an unmarked pass. A submission that
says "blocked, here is why, here is what closes it" is worth more than one that is quietly incomplete.

## The cleaning

The repository had been accumulating the same kind of debris for weeks: sixteen HTML mirrors of documents
that already existed as `.md` and `.pdf`, eight per-frame performance CSVs that regenerate in two minutes,
and four diagnostic probes left in the release entry point from an afternoon of reflection experiments.

All of it is generated, and none of it is the only copy. The rule I settled on is narrow: delete what can
be regenerated from a file that is kept, and keep every number by keeping the summary the number came
from. The PDFs stayed because they are the deliverable. The spreadsheets of raw frames went because the
summaries beside them are what the documents actually quote.

## What is proven, and what is not

Proven on this machine, on the source that produced the shipped files: 59 of 59 rules checks, the
usability audit with no failures and every HUD text between 5.03:1 and 9.06:1 against a 4.5:1 floor, tap
targets at 210 to 255 px on a 1080 x 1920 canvas, six portrait screenshots of the six screens the module
asks for, and an APK plus a bundle both built with zero errors and zero warnings.

Not proven: that it runs on a phone, that the bundle is accepted by the store, and that anybody other than
me enjoys playing it. Those three are the whole distance between a finished project and a finished game.

## What I carry out of this

That the editor is the worst place to find out whether a build is real, and the second worst is a test
that reports green without a human looking at the artefact. Both of my worst mistakes this project —
`EditorTools` compiling only inside the editor, and six landscape screenshots in a portrait game — passed
every automated check I had.

## Signature

![Shandy Anne Mauricio](Evidence/signature.png)

**Shandy Anne Mauricio**
Signature over Printed Name
