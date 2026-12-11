# Open Items — JACKS 1.0.0

| | |
|---|---|
| Student | Shandy Anne Mauricio, 23-10039 |
| Game | JACKS, a Jackstone game |
| Release | 1.0.0, version code 8, tag `v1.0.0` |
| Written | 11 December 2026, after the final build |

Eight things are still open. Seven of them sit between the finished build and a published game; the
eighth is a piece of dead code. Each is written the same way: what the state is, what closes it, and what
it blocks. Nothing here is an excuse — a submission that names its gaps is worth more than one that does
not.

## 1. App icon, 512 x 512

**State.** The build still uses Unity's default project icon. Nothing in the repository overrides it.

**What closes it.** Draw a 512 x 512 PNG, import it, and assign it as the Android icon in Player Settings.
Then rebuild: the icon is baked into the package, so both artefacts have to be produced again.

**What it blocks.** An upload. A store page cannot go live with the engine's placeholder icon, and a
reviewer would reject it on sight.

## 2. Feature graphic, 1024 x 500

**State.** Not made.

**What closes it.** A single image in any editor. No Unity work and no rebuild — it is uploaded to the
listing, not shipped inside the package.

**What it blocks.** Only the listing's presentation. The bundle itself is unaffected.

## 3. Release keystore

**State.** Both `J1_Jackstone_1.0.0.apk` and `.aab` are **debug-signed**. They install, they run, and the
Play Console will refuse them.

**What closes it.** Create a keystore once, keep it and its passwords somewhere outside the repository,
point Player Settings > Publishing Settings at it, and rebuild both artefacts. This is the one item that
cannot be done from inside Unity alone, and the one whose loss is unrecoverable: losing the keystore means
never updating the app under the same package name.

**What it blocks.** Publication of any kind.

## 4. No install on a phone, ever

**State.** `adb devices` has returned an empty list for the whole project. No build has ever run on
hardware.

**What closes it.** Attach an Android device with developer mode on, run
`adb install -r J1_Jackstone_1.0.0.apk`, and play one full run from ONES to wherever it ends.

**What it blocks.** Every runtime claim in the Week 18 package is an editor claim. The 2 GB low-end phone
target has never been touched, and the 1.7 ms frame figure describes a Ryzen desktop.

## 5. No human playtest

**State.** Nobody other than the author has played it. There is no feedback from a first-time player.

**What closes it.** Three to five people, no coaching, notes on what they trip over — particularly whether
the scatter-then-toss start is understood without reading HOW TO PLAY.

**What it blocks.** Any claim that the game is learnable or fun. Both are untested assertions.

## 6. The bundle has never been uploaded

**State.** `J1_Jackstone_1.0.0.aab` is structurally a bundle — `BundleConfig.pb`, no root dex, both ABIs —
which was checked. It has never been through the store's own validation.

**What closes it.** An upload to an internal-testing track. It either accepts the structure or explains,
in detail, what it does not like.

**What it blocks.** Confidence that the deliverable is a publishable artifact rather than a file that
merely resembles one.

## 7. `android.permission.INTERNET` is declared but unused

**State.** The built manifest requests INTERNET. The game opens no socket: no account, no analytics, no
upload, no download. It comes from Unity's automatic Android internet-access setting, not from the code.

**What closes it.** Add `Assets/Plugins/Android/AndroidManifest.xml` with
`<uses-permission android:name="android.permission.INTERNET" tools:node="remove"/>`, rebuild both
artefacts, and re-check the manifest. About seven minutes of build time plus re-verification.

**What it blocks.** Nothing functional. It is a trust question: a store page asking for network access on
an offline game invites the question "why". The listing declares it and explains it in the meantime.

## 8. `JackstoneSceneBuilder` still builds the old stage names

**State.** `Assets/Scripts/Editor/JackstoneSceneBuilder.cs` lists `"Isahan", "Dalawahan", … "Sampuan"`
and would create one stage asset per name. The assets the game actually loads are
`Assets/ScriptableObjects/Stages/{Ones … Tens}.asset`, and the HUD renders `1 · ONES`.

**What closes it.** Rename the array to Ones … Tens, or delete the builder if the stage assets are
maintained by hand.

**What it blocks.** Nothing at runtime — the builder is editor-only and nothing calls it during a build.
It is a trap for whoever runs it next: ten duplicate stages beside the real ones, and a game that shows
Filipino stage names that no document, screenshot or listing mentions.

## What is not open

For contrast, so the list above is not read as a general state of incompleteness: the game itself is
finished and live in `v1.0.0` — ten stages, profile, pause, how-to-play, credits, exit — with 59 of 59
rules checks passing, a clean usability audit, six portrait screenshots at 1080 x 1920, and both artefacts
built with zero errors and zero warnings.

**Shandy Anne Mauricio**
