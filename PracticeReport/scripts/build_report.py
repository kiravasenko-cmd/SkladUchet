#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Сборка отчёта .docx: титул, содержание, разделы, приложения."""
import sys, os, json
sys.path.insert(0, "/home/user/SkladUchet/PracticeReport/scripts")
from docx.shared import Pt, Cm, RGBColor
from docx.enum.text import WD_ALIGN_PARAGRAPH
from docx.oxml.ns import qn
from docx.oxml import OxmlElement
import report_lib as R
from report_lib import (setup_doc, add_para, add_bullet, h1, h2, hcenter, fig,
                        table_caption, make_table, set_run_font, para_fmt,
                        TEXT_W_PT, TEXT_H_PT, para_height, fig_height,
                        table_height, wrap_lines, FONT, CODE_FONT)
import content_a, content_b, content_c

OUT_DOCX = "/home/user/SkladUchet/PracticeReport/Отчет_по_практике_Васенко_КП.docx"
IMAGES = "/home/user/SkladUchet/PracticeReport/"


# ============================== модель страниц ==============================
LINE = 14 * 1.15          # строка TNR 14
LINE12 = 12 * 1.15
LINE_CODE = 9.5 * 1.15


def build_blocks():
    B = []
    content_a.add(B)
    content_b.add(B)
    content_c.add(B)
    return B


def unit_height(b):
    """Высота блока в пунктах (для модели расчёта страниц)."""
    k = b[0]
    if k == "p":
        return para_height(b[1]) + 0.0
    if k == "bullet":
        return para_height("– " + b[1], first_indent_cm=0) + 0.0
    if k == "num":
        return para_height(b[1]) + 0.0
    if k == "src":
        return para_height(b[1]) + 0.0
    if k == "h1":
        return LINE + 6
    if k == "h2":
        return LINE + 12 + 6
    if k in ("hcenter",):
        return LINE + 6
    if k in ("hcenter_sub", "sub", "sub2"):
        return LINE + 6 + 6
    if k == "fig":
        path = os.path.join(IMAGES, b[1])
        return fig_height(path, b[2])
    if k == "tcap":
        return LINE12 + 6 + 2
    if k == "table":
        headers, rows, widths = b[1], b[2], b[3]
        fs = 12
        for extra in b[4:]:
            if isinstance(extra, (int, float)) and not isinstance(extra, bool):
                fs = extra
        return table_height(headers, rows, widths, fs) + 6
    if k == "code":
        n = sum(wrap_lines(ln, font=CODE_FONT, size=9.5) for ln in b[1].split("\n"))
        return n * LINE_CODE
    if k == "code_file":
        with open(b[2], encoding="utf-8-sig") as f:
            code = f.read()
        n = sum(wrap_lines(ln, font=CODE_FONT, size=9.5) for ln in code.split("\n"))
        return LINE + 6 + n * LINE_CODE + 6
    if k == "signblock":
        return 12 * LINE
    return 0.0


def is_break(k):
    return k in ("h1", "hcenter")


def keep_next(b, nxt):
    """Заголовок/подпись держим со следующим блоком."""
    k = b[0]
    if k in ("h1", "h2", "hcenter", "hcenter_sub", "sub", "sub2", "tcap"):
        return True
    return False


def consume(page, cur, h, flow=True):
    """Потребить высоту h: вернуть (страница, остаток)."""
    import math
    if h <= cur:
        return page, cur - h
    if not (flow and cur >= 2 * LINE):
        page += 1
        cur = TEXT_H_PT
    if h <= cur:
        return page, cur - h
    h2 = h - cur
    full = math.floor(h2 / TEXT_H_PT)
    page += 1 + full
    used_last = h2 - full * TEXT_H_PT
    return page, TEXT_H_PT - used_last


FLOW = {"p", "bullet", "num", "src", "code", "code_file", "signblock", "table"}


def measure_pages(blocks):
    """Расчёт номеров страниц заголовков. Титул = 1, содержание = 2."""
    toc_entries = [b for b in blocks if b[0] in ("h1", "h2", "hcenter")]
    toc_h = LINE + 6 + len(toc_entries) * (LINE + 3)
    toc_pages = 1 if toc_h <= TEXT_H_PT else 2
    page = 2 + toc_pages
    cur = TEXT_H_PT
    pages = {}
    hs = [unit_height(b) for b in blocks]
    for i, b in enumerate(blocks):
        k = b[0]
        if is_break(k):
            if cur < TEXT_H_PT:          # на странице уже что-то есть
                page += 1
                cur = TEXT_H_PT
        else:
            # keep_with_next: заголовок + следующий блок не разделяем
            if keep_next(b, None) and i + 1 < len(blocks):
                pair = hs[i] + hs[i + 1]
                if pair > cur and pair <= TEXT_H_PT:
                    page += 1
                    cur = TEXT_H_PT
        page, cur = consume(page, cur, hs[i], flow=(k in FLOW))
        if k in ("h1", "h2", "hcenter"):
            pages[i] = page
    return pages, toc_entries, toc_pages


# ============================== отрисовка ==============================
def render_title(doc):
    def line(text, bold=False, align="center", size=14, indent=0):
        p = doc.add_paragraph()
        r = p.add_run(text)
        set_run_font(r, FONT, size, bold=bold)
        para_fmt(p, align=align, first_indent_cm=indent if indent else 0,
                 before=0, after=0, line=1.0)
        return p

    line("Министерство образования Республики Беларусь")
    line("Главное управление образования Гомельского областного исполнительного комитета")
    line("Учреждение образования «Гомельский государственный аграрно-экономический колледж»")
    line("", align="center")
    line("", align="center")
    line("ОТЧЕТ", bold=True)
    line("по производственной технологической практике")
    line("обучающегося (щейся) 4 курса группы ПО-41")
    line("по специальности 5-04-0612-02")
    line("«Разработка и сопровождение программного обеспечения")
    line("информационных систем»")
    line("", align="center")
    line("", align="center")
    line("Васенко Киры Павловны")
    line("_" * 62, align="center")
    p = doc.add_paragraph()
    r = p.add_run("(фамилия, имя, отчество)")
    set_run_font(r, FONT, 12)
    para_fmt(p, align="center", first_indent_cm=0, before=0, after=6)
    line("ОАО «Гомсельмаш», г. Гомель")
    line("_" * 62, align="center")
    p = doc.add_paragraph()
    r = p.add_run("(место прохождения практики)")
    set_run_font(r, FONT, 12)
    para_fmt(p, align="center", first_indent_cm=0, before=0, after=6)
    line("за период с 07 декабря 2026 г.")
    line("по 25 декабря 2026 г.")
    line("", align="center")
    # блок подписей — без видимых границ
    t = doc.add_table(rows=4, cols=2)
    t.autofit = False
    R.set_table_borders(t, none=True)
    data = [
        ("Руководитель практики", "___________________________"),
        ("от организации", "(должность)"),
        ("", "___________________________"),
        ("", "(фамилия, имя, отчество)"),
    ]
    for ri, (a, btxt) in enumerate(data):
        for ci, val in enumerate((a, btxt)):
            c = t.rows[ri].cells[ci]
            c.text = ""
            p = c.paragraphs[0]
            r = p.add_run(val)
            set_run_font(r, FONT, 14)
            para_fmt(p, align="left", first_indent_cm=0, before=0, after=0, line=1.0)
            c.width = Cm(6.5 if ci == 0 else 9.5)
    line("", align="center")
    t2 = doc.add_table(rows=4, cols=2)
    t2.autofit = False
    R.set_table_borders(t2, none=True)
    data2 = [
        ("Руководитель практики", "___________________________"),
        ("от учреждения образования", "(должность)"),
        ("", "___________________________"),
        ("", "(фамилия, имя, отчество)"),
    ]
    for ri, (a, btxt) in enumerate(data2):
        for ci, val in enumerate((a, btxt)):
            c = t2.rows[ri].cells[ci]
            c.text = ""
            p = c.paragraphs[0]
            r = p.add_run(val)
            set_run_font(r, FONT, 14)
            para_fmt(p, align="left", first_indent_cm=0, before=0, after=0, line=1.0)
            c.width = Cm(6.5 if ci == 0 else 9.5)
    line("", align="center")
    line("Дата сдачи отчета _________________________", align="left")
    line("Дата защиты         _________________________", align="left")
    line("Отметка                _________________________", align="left")
    line("", align="center")
    line("", align="center")
    line("2026/2027 учебный год")


def render_toc(doc, toc_entries, pages, blocks):
    hcenter(doc, "СОДЕРЖАНИЕ")
    idx_of = {}
    j = 0
    for i, b in enumerate(blocks):
        if b[0] in ("h1", "h2", "hcenter"):
            idx_of[j] = i
            j += 1
    t = doc.add_table(rows=len(toc_entries), cols=2)
    t.autofit = False
    R.set_table_borders(t, none=True)
    for n, b in enumerate(toc_entries):
        text = b[1] if b[0] != "hcenter" else b[1]
        pnum = pages.get(idx_of[n], 0)
        c1, c2 = t.rows[n].cells
        for c, val, al in ((c1, text, "left"), (c2, str(pnum), "right")):
            c.text = ""
            p = c.paragraphs[0]
            r = p.add_run(val)
            set_run_font(r, FONT, 14)
            para_fmt(p, align=al, first_indent_cm=0, before=0, after=0, line=1.0)
            p.paragraph_format.line_spacing = 1.15
        c1.width = Cm(14.8)
        c2.width = Cm(1.7)


def render_signblock(doc):
    add_para(doc, "", first_indent_cm=0)
    add_para(doc, "Обучающийся гр. ПО-41          ____________          Васенко К. П.",
             align="left", first_indent_cm=0)
    add_para(doc, "                                                 (подпись)                    (ФИО)",
             align="left", first_indent_cm=0, size=12)
    add_para(doc, "", first_indent_cm=0)
    add_para(doc, "Руководитель практики", align="left", first_indent_cm=0)
    add_para(doc, "от предприятия                        ____________          _______________________",
             align="left", first_indent_cm=0)
    add_para(doc, "                                                 (подпись)                    (ФИО)",
             align="left", first_indent_cm=0, size=12)
    add_para(doc, "", first_indent_cm=0)
    add_para(doc, "                                                                          М.П.", align="left", first_indent_cm=0)


def render_blocks(doc, blocks, pages, toc_entries, toc_pages):
    render_title(doc)
    render_toc(doc, toc_entries, pages, blocks)

    for b in blocks:
        k = b[0]
        if k == "h1":
            h1(doc, b[1])
        elif k == "h2":
            h2(doc, b[1])
        elif k == "hcenter":
            hcenter(doc, b[1])
        elif k == "hcenter_sub":
            p = doc.add_paragraph()
            r = p.add_run(b[1])
            set_run_font(r, FONT, 14, bold=True)
            para_fmt(p, align="center", first_indent_cm=0, before=0, after=6, keep_next=True)
        elif k == "sub":
            p = doc.add_paragraph()
            r = p.add_run(b[1])
            set_run_font(r, FONT, 14, bold=True)
            para_fmt(p, align="center", first_indent_cm=0, before=6, after=6, keep_next=True)
        elif k == "sub2":
            p = doc.add_paragraph()
            r = p.add_run(b[1])
            set_run_font(r, FONT, 14, bold=True)
            para_fmt(p, align="left", first_indent_cm=0, before=12, after=6, keep_next=True)
        elif k == "p":
            add_para(doc, b[1])
        elif k == "bullet":
            add_bullet(doc, b[1])
        elif k == "num":
            add_para(doc, b[1])
        elif k == "src":
            add_para(doc, b[1])
        elif k == "fig":
            fig(doc, os.path.join(IMAGES, b[1]), b[2], b[3])
        elif k == "tcap":
            table_caption(doc, b[1])
        elif k == "table":
            headers, rows, widths = b[1], b[2], b[3]
            fs = 12
            align = None
            borderless = False
            for extra in b[4:]:
                if isinstance(extra, bool):
                    borderless = extra
                elif isinstance(extra, dict):
                    align = extra
                elif isinstance(extra, (int, float)):
                    fs = extra
            make_table(doc, headers, rows, widths, font_size=fs, align=align,
                       borderless=borderless)
        elif k == "code":
            p = doc.add_paragraph()
            for i, ln in enumerate(b[1].split("\n")):
                r = p.add_run(ln)
                set_run_font(r, CODE_FONT, 9.5)
                if i < len(b[1].split("\n")) - 1:
                    r.add_break()
            para_fmt(p, align="left", first_indent_cm=0, before=0, after=0, line=1.0)
        elif k == "code_file":
            rel, path = b[1], b[2]
            p = doc.add_paragraph()
            r = p.add_run("Файл «" + rel + "»")
            set_run_font(r, FONT, 14, bold=True)
            para_fmt(p, align="left", first_indent_cm=0, before=12, after=3, keep_next=True)
            with open(path, encoding="utf-8-sig") as f:
                lines = f.read().split("\n")
            CHUNK = 250
            for start in range(0, len(lines), CHUNK):
                chunk = lines[start:start + CHUNK]
                p = doc.add_paragraph()
                for i, ln in enumerate(chunk):
                    r = p.add_run(ln if ln.strip() else " ")
                    set_run_font(r, CODE_FONT, 9.5)
                    if i < len(chunk) - 1:
                        r.add_break()
                para_fmt(p, align="left", first_indent_cm=0, before=0, after=0, line=1.0)
        elif k == "signblock":
            render_signblock(doc)


def main():
    blocks = build_blocks()
    pages, toc_entries, toc_pages = measure_pages(blocks)
    doc = setup_doc()
    render_blocks(doc, blocks, pages, toc_entries, toc_pages)
    doc.save(OUT_DOCX)
    # сохраняем модель для verify
    meta = {"pages": {str(k): v for k, v in pages.items()},
            "toc_entries": [b[1] for b in toc_entries],
            "n_blocks": len(blocks)}
    with open("/home/user/SkladUchet/PracticeReport/scripts/last_meta.json", "w") as f:
        json.dump(meta, f, ensure_ascii=False)
    print("saved:", OUT_DOCX)
    print("headings:", len(pages), "toc pages:", toc_pages)
    for i, b in enumerate(blocks):
        if b[0] in ("h1", "h2", "hcenter"):
            print(f"  p.{pages.get(i, '?')}: {b[1][:60]}")


if __name__ == "__main__":
    main()
