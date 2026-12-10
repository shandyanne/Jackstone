# Jackstone — Week 15 AS3 Milestone Package

## Objective
Finish the Week 15 submission folder (`docs/MAURICIO_Shandy_23-10039_Jackstone/Week_15/`) so the AS3 milestone and its reflection are complete, illustrated with the captured screenshots, exported to PDF, pointed to from the README, and committed under the existing `v0.5` tag with no new tag.

## Changes
- `docs/MAURICIO_Shandy_23-10039_Jackstone/Week_15/Mauricio_Shandy_Week15_Reflection.md` - (create) first-person reflection in Shandy's voice, closing with the signature image and "Signature over Printed Name".
- `docs/MAURICIO_Shandy_23-10039_Jackstone/Week_15/*.html` - (generated) printable HTML for `Mauricio_Shandy_AS3_Milestone.md` and the reflection, images base64-embedded.
- `docs/MAURICIO_Shandy_23-10039_Jackstone/Week_15/*.pdf` - (generated) the two submitted PDFs, printed from that HTML.
- `README.md` - add the Week 15 bullet under `## Documentation`, after the Week 14 entry.

## Relevant Assets and Quirks
- Week 15 folder already holds `Mauricio_Shandy_AS3_Milestone.md` (10 sections, figures M3, M2, M4, M6) and `tools/md2html.py` (`WEEK = parents[1]`, converts every `*.md` in the folder, embeds PNGs, adds `class="signature"` for `signature.png`).
- `Evidence/` is complete: `M1_title_screen.png` … `M6_profile.png`, `signature.png`, `checks_scatter.log` (59 passed), `checks_profile.log` (15 passed), `audit_usability.log` (15 measures), `repo_state.txt` (`v0.5`, `4170dce`).
- Write-up facts already established: one scatter per run, jacks keep their spots, blue scene with spiky six-prong jacks, English UI with Filipino rating words, build `0.5.0` / version code 6, `com.mauricio.jackstone`, Unity 6000.6.0f1 + URP 17.6.0, portrait IL2CPP ARMv7+ARM64, min SDK 26.
- Author is only ever `Shandy Anne Mauricio` (23-10039): no `Zed`, `Zedrich` or `Abrera` anywhere in text, file names or PDFs, and no machine paths other than the anonymised `%USERPROFILE%` form already used in `repo_state.txt`.
- No Android device and no external playtest were available; both stay stated as open items rather than claimed.
- Week 15 changes no game code, so the version stays `0.5.0` and the tags stay `v0.1` … `v0.5` (the user ruled that doc updates do not get their own tag).
- `.git` is read-only in this sandbox, so `git add/commit/push` need escalated commands; `git push` reports to stderr.

## Steps
- [x] 1. Write `Mauricio_Shandy_Week15_Reflection.md` mirroring the Week 14 reflection layout (header table, what I did, the decision I made, what the numbers say, what I am not happy with, what I will do next, signature block with `![Shandy Anne Mauricio](Evidence/signature.png)` then `**Shandy Anne Mauricio**` / `Signature over Printed Name`), citing M1/M5 and the three check logs [depends: none]
- [x] 2. Run `python docs\MAURICIO_Shandy_23-10039_Jackstone\Week_15\tools\md2html.py` to regenerate the HTML for both markdown files [depends: 1]
- [x] 3. Print `Mauricio_Shandy_AS3_Milestone.pdf` and `Mauricio_Shandy_Week15_Reflection.pdf` with `msedge --headless=new --disable-gpu --no-pdf-header-footer --user-data-dir=<tmp> --print-to-pdf=<abs>.pdf file:///<abs>.html` and confirm the page counts [depends: 2]
- [ ] 4. Add the Week 15 bullet to `README.md` `## Documentation` naming the AS3 milestone, the reflection and the six screenshots [depends: none]
- [ ] 5. Commit the Week 15 folder and the README change (`docs: Week 15 AS3 milestone package`), then `git push origin main`, leaving the tag list unchanged [depends: 3,4]

## Verify
- Build: `Mauricio_Shandy_AS3_Milestone.pdf` is at least 5 pages and `Mauricio_Shandy_Week15_Reflection.pdf` is at least 2 pages by `/Type /Page` count, and both open with the header table on page 1.
- Images: each HTML contains a `data:image/png;base64` payload for every figure it references (four in the milestone, signature in the reflection) and the PDFs are each well above 1 MB, proving the screenshots are inside them.
- Signature: the reflection PDF's last page shows the signature image directly above the printed name `Shandy Anne Mauricio` and the line `Signature over Printed Name`.
- Authorship: a project-wide search of `Week_15` for `Zed`, `Zedrich`, `Abrera` and `C:\Users` returns no matches; `Shandy Anne Mauricio` appears in the header table of both documents.
- Evidence consistency: the reflection's quoted results match `checks_scatter.log` (59 passed, 0 failed), `checks_profile.log` (15 passed), `audit_usability.log` (15 measures) and `repo_state.txt` (`v0.5`, `4170dce`).
- Navigation: `README.md` lists the Week 15 folder with all four paths resolving to existing files.
- Versioning: `git ls-remote --tags origin` still reports exactly `v0.1` … `v0.5`, and `git status` is clean after the push.
