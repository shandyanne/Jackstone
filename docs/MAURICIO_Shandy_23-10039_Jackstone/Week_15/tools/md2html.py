"""Convert the Week 13 markdown deliverables to printable HTML.

Usage (from the project root):
    python docs/MAURICIO_Shandy_23-10039_Jackstone/Week_13/tools/md2html.py

The HTML uses A4 print rules so Microsoft Edge can turn it into the submitted PDF:
    msedge --headless=new --disable-gpu --no-pdf-header-footer \
           --user-data-dir=<tmp> --print-to-pdf="<out>.pdf" "file:///<out>.html"
"""
import base64
import html
import pathlib
import re

WEEK = pathlib.Path(__file__).resolve().parents[1]

STYLE = """
@page { size: A4; margin: 18mm 16mm 16mm 16mm; }
body { font-family: "Segoe UI", Arial, sans-serif; font-size: 9.6pt; line-height: 1.38;
       color: #1b2430; margin: 0; }
h1 { font-size: 20pt; margin: 0 0 2mm 0; color: #12233d; }
h2 { font-size: 13pt; margin: 5mm 0 1.5mm 0; color: #12233d; border-bottom: 1px solid #c9d4e3;
     padding-bottom: 1mm; page-break-after: avoid; }
h3 { font-size: 11.5pt; margin: 5mm 0 1mm 0; color: #1f3a63; page-break-after: avoid; }
p { margin: 0 0 2mm 0; }
table { border-collapse: collapse; width: 100%; margin: 2mm 0 4mm 0; font-size: 9.5pt;
        page-break-inside: auto; }
th, td { border: 1px solid #b9c6d8; padding: 1.4mm 2mm; vertical-align: top; text-align: left; }
th { background: #eef3fa; }
tr { page-break-inside: avoid; }
code { font-family: Consolas, "Courier New", monospace; font-size: 9pt;
       background: #f2f4f7; padding: 0 1mm; border-radius: 2px; }
pre { background: #f6f7f9; border: 1px solid #dde3ea; padding: 2.5mm; font-size: 8.5pt;
      white-space: pre-wrap; page-break-inside: avoid; }
pre code { background: none; padding: 0; }
ul, ol { margin: 0 0 3mm 0; padding-left: 6mm; }
li { margin-bottom: 1mm; }
blockquote { border-left: 3px solid #c9d4e3; margin: 0 0 3mm 0; padding-left: 4mm;
             color: #3a4a63; }
hr { border: none; border-top: 1px solid #d5dde8; margin: 5mm 0; }
figure { margin: 3mm 0 4mm 0; text-align: center; page-break-inside: avoid; }
figure img { max-width: 100%; max-height: 118mm; border: 1px solid #c3cedd; }
figcaption { font-size: 8.5pt; color: #56627a; margin-top: 1.5mm; line-height: 1.3; }
.signature-block { margin: 6mm 0 1mm 0; page-break-inside: avoid; }
.sig-crop { display: block; width: 40mm; height: 15mm; overflow: hidden; }
.sig-crop img { display: block; width: 75.6mm; max-width: none; border: none;
                margin: -3.9mm 0 0 -9.5mm; }
"""

MIME = {".png": "image/png", ".jpg": "image/jpeg", ".jpeg": "image/jpeg",
        ".gif": "image/gif", ".svg": "image/svg+xml"}
IMAGE_RE = re.compile(r"^!\[([^\]]*)\]\(([^)]+)\)$")


def image_tag(alt: str, relative: str, base: pathlib.Path) -> str:
    path = (base / relative).resolve()
    if not path.is_file():
        raise SystemExit(f"missing image: {path}")
    payload = base64.b64encode(path.read_bytes()).decode("ascii")
    mime = MIME.get(path.suffix.lower(), "application/octet-stream")
    css = ' class="signature"' if "signature" in path.name.lower() else ""
    return f'<img src="data:{mime};base64,{payload}" alt="{html.escape(alt)}"{css}/>'


def inline(text: str) -> str:
    text = html.escape(text, quote=False)
    text = re.sub(r"`([^`]+)`", r"<code>\1</code>", text)
    text = re.sub(r"\*\*([^*]+)\*\*", r"<strong>\1</strong>", text)
    text = re.sub(r"(?<![\w*])\*([^*\n]+)\*(?![\w*])", r"<em>\1</em>", text)
    return text


def convert(markdown: str, base: pathlib.Path) -> str:
    lines = markdown.splitlines()
    out, i = [], 0

    while i < len(lines):
        line = lines[i]

        image = IMAGE_RE.match(line.strip())
        if image:
            alt, rel = image.group(1), image.group(2)
            if "signature" in rel.lower():
                # A signature belongs over the printed name that follows it, not centred
                # in the column. The crop trims the transparent margin inside the PNG so
                # the ink starts on the same left edge as the name below it.
                out.append('<div class="signature-block"><span class="sig-crop">'
                           f'{image_tag(alt, rel, base)}</span></div>')
                i += 1
                continue
            out.append(f"<figure>{image_tag(alt, rel, base)}"
                       f"<figcaption>{inline(alt)}</figcaption></figure>")
            i += 1
            continue

        if line.startswith("```"):
            block, i = [], i + 1
            while i < len(lines) and not lines[i].startswith("```"):
                block.append(html.escape(lines[i]))
                i += 1
            i += 1
            out.append("<pre><code>" + "\n".join(block) + "</code></pre>")
            continue

        if line.startswith("|") and i + 1 < len(lines) and set(lines[i + 1].replace("|", "").strip()) <= set("-: "):
            header = [c.strip() for c in line.strip().strip("|").split("|")]
            i += 2
            rows = []
            while i < len(lines) and lines[i].startswith("|"):
                rows.append([c.strip() for c in lines[i].strip().strip("|").split("|")])
                i += 1
            out.append("<table><thead><tr>" + "".join(f"<th>{inline(c)}</th>" for c in header) +
                       "</tr></thead><tbody>" +
                       "".join("<tr>" + "".join(f"<td>{inline(c)}</td>" for c in row) + "</tr>" for row in rows) +
                       "</tbody></table>")
            continue

        match = re.match(r"^(#{1,6})\s+(.*)$", line)
        if match:
            level = len(match.group(1))
            out.append(f"<h{level}>{inline(match.group(2))}</h{level}>")
            i += 1
            continue

        if line.strip() == "---":
            out.append("<hr/>")
            i += 1
            continue

        if re.match(r"^[-*]\s+", line):
            items = []
            while i < len(lines) and re.match(r"^[-*]\s+", lines[i]):
                items.append(f"<li>{inline(lines[i][2:])}</li>")
                i += 1
                if i + 1 < len(lines) and lines[i].strip() == "" and re.match(r"^[-*]\s+", lines[i + 1]):
                    i += 1
            out.append("<ul>" + "".join(items) + "</ul>")
            continue

        if re.match(r"^\d+\.\s+", line):
            items = []
            while i < len(lines) and re.match(r"^\d+\.\s+", lines[i]):
                items.append(f"<li>{inline(re.sub(r'^\d+\.\s+', '', lines[i]))}</li>")
                i += 1
                if i + 1 < len(lines) and lines[i].strip() == "" and re.match(r"^\d+\.\s+", lines[i + 1]):
                    i += 1
            out.append("<ol>" + "".join(items) + "</ol>")
            continue

        if line.strip() == "":
            i += 1
            continue

        paragraph = []
        while i < len(lines) and lines[i].strip() != "" and not lines[i].startswith("|") \
                and not re.match(r"^(#{1,6}\s|```|[-*]\s|\d+\.\s)", lines[i]):
            paragraph.append(lines[i].strip())
            i += 1
        out.append("<p>" + "<br/>".join(inline(p) for p in paragraph) + "</p>")

    return "\n".join(out)


def main() -> None:
    for md in sorted(WEEK.glob("*.md")):
        body = convert(md.read_text(encoding="utf-8"), md.parent)
        page = ("<!doctype html><html lang=\"en\"><head><meta charset=\"utf-8\"/>"
                f"<title>{md.stem}</title><style>{STYLE}</style></head><body>{body}</body></html>")
        md.with_suffix(".html").write_text(page, encoding="utf-8")
        print(f"wrote {md.with_suffix('.html').name}")


if __name__ == "__main__":
    main()
