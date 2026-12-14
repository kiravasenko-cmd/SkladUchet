#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
Библиотека сборки отчёта: строгий OOXML (Times New Roman 14, поля 30/15/20/20,
A4), построение блоков документа и модель расчёта страниц для «СОДЕРЖАНИЯ».
"""
from docx import Document
from docx.shared import Pt, Cm, Mm, RGBColor
from docx.enum.text import WD_ALIGN_PARAGRAPH, WD_LINE_SPACING
from docx.enum.table import WD_TABLE_ALIGNMENT
from docx.enum.section import WD_SECTION
from docx.oxml.ns import qn
from docx.oxml import OxmlElement
from PIL import Image
import os

FONT = "Times New Roman"
CODE_FONT = "Courier New"

# геометрия страницы
PAGE_W_MM, PAGE_H_MM = 210, 297
MARGIN_L, MARGIN_R, MARGIN_T, MARGIN_B = 30, 15, 20, 20
TEXT_W_PT = (PAGE_W_MM - MARGIN_L - MARGIN_R) * 72 / 25.4   # 467.72 pt
TEXT_H_PT = (PAGE_H_MM - MARGIN_T - MARGIN_B) * 72 / 25.4   # 728.5 pt

# метрики Times / Courier для модели расчёта переносов (reportlab)
from reportlab.pdfbase.pdfmetrics import stringWidth


# =============================== служебные ===============================
def set_run_font(run, name=FONT, size=14, bold=False, italic=False, color=None):
    run.font.name = name
    run.font.size = Pt(size)
    run.font.bold = bold
    run.font.italic = italic
    if color is not None:
        run.font.color.rgb = color
    rPr = run._element.get_or_add_rPr()
    rFonts = rPr.find(qn("w:rFonts"))
    if rFonts is None:
        rFonts = OxmlElement("w:rFonts")
        rPr.append(rFonts)
    for attr in ("w:ascii", "w:hAnsi", "w:cs", "w:eastAsia"):
        rFonts.set(qn(attr), name)


def para_fmt(p, align="justify", first_indent_cm=1.25, line=1.0,
             before=0, after=0, keep_next=False, left_indent_cm=None):
    pf = p.paragraph_format
    pf.alignment = {"justify": WD_ALIGN_PARAGRAPH.JUSTIFY,
                    "center": WD_ALIGN_PARAGRAPH.CENTER,
                    "left": WD_ALIGN_PARAGRAPH.LEFT,
                    "right": WD_ALIGN_PARAGRAPH.RIGHT}[align]
    pf.first_line_indent = Cm(first_indent_cm) if first_indent_cm is not None else None
    if left_indent_cm is not None:
        pf.left_indent = Cm(left_indent_cm)
    pf.space_before = Pt(before)
    pf.space_after = Pt(after)
    pf.line_spacing = line
    pf.line_spacing_rule = WD_LINE_SPACING.SINGLE
    pf.keep_with_next = keep_next
    pf.widow_control = True


def add_para(doc, text, **kw):
    """Абзац основного текста. text может содержать \n — внутри одного абзаца."""
    bold = kw.pop("bold", False)
    size = kw.pop("size", 14)
    font = kw.pop("font", FONT)
    align = kw.get("align", "justify")
    p = doc.add_paragraph()
    parts = text.split("\n")
    for i, part in enumerate(parts):
        r = p.add_run(part)
        set_run_font(r, font, size, bold)
        if i < len(parts) - 1:
            r.add_break()
    para_fmt(p, **kw)
    return p


def add_bullet(doc, text, size=14):
    p = doc.add_paragraph()
    r = p.add_run("– " + text)
    set_run_font(r, FONT, size)
    para_fmt(p, align="justify", first_indent_cm=0, left_indent_cm=1.25, line=1.0)
    return p


def h1(doc, text):
    """Заголовок раздела: прописные, с новой страницы."""
    p = doc.add_paragraph()
    r = p.add_run(text.upper())
    set_run_font(r, FONT, 14, bold=True)
    para_fmt(p, align="left", first_indent_cm=0, before=0, after=6, keep_next=True)
    p.paragraph_format.page_break_before = True
    return p


def h2(doc, text):
    p = doc.add_paragraph()
    r = p.add_run(text)
    set_run_font(r, FONT, 14, bold=True)
    para_fmt(p, align="left", first_indent_cm=0, before=12, after=6, keep_next=True)
    return p


def hcenter(doc, text, new_page=True, size=14):
    p = doc.add_paragraph()
    r = p.add_run(text)
    set_run_font(r, FONT, size, bold=True)
    para_fmt(p, align="center", first_indent_cm=0, before=0, after=6, keep_next=True)
    if new_page:
        p.paragraph_format.page_break_before = True
    return p


def fig(doc, path, width_cm, caption):
    p = doc.add_paragraph()
    p.alignment = WD_ALIGN_PARAGRAPH.CENTER
    para_fmt(p, align="center", first_indent_cm=0, before=6, after=0, keep_next=True)
    run = p.add_run()
    run.add_picture(path, width=Cm(width_cm))
    cap = doc.add_paragraph()
    r = cap.add_run(caption)
    set_run_font(r, FONT, 14)
    para_fmt(cap, align="center", first_indent_cm=0, before=2, after=6, keep_next=False)
    return p, cap


def table_caption(doc, text):
    p = doc.add_paragraph()
    r = p.add_run(text)
    set_run_font(r, FONT, 14)
    para_fmt(p, align="left", first_indent_cm=0, before=6, after=2, keep_next=True)
    return p


# =============================== таблицы ===============================
def set_cell_border(cell, sz=4, color="000000"):
    tcPr = cell._tc.get_or_add_tcPr()
    borders = OxmlElement("w:tcBorders")
    for edge in ("top", "left", "bottom", "right"):
        el = OxmlElement(f"w:{edge}")
        el.set(qn("w:val"), "single")
        el.set(qn("w:sz"), str(sz))
        el.set(qn("w:color"), color)
        borders.append(el)
    tcPr.append(borders)


def set_table_borders(table, sz=4, color="000000", none=False):
    tbl = table._tbl
    tblPr = tbl.tblPr
    borders = OxmlElement("w:tblBorders")
    for edge in ("top", "left", "bottom", "right", "insideH", "insideV"):
        el = OxmlElement(f"w:{edge}")
        el.set(qn("w:val"), "none" if none else "single")
        if not none:
            el.set(qn("w:sz"), str(sz))
            el.set(qn("w:color"), color)
        borders.append(el)
    old = tblPr.find(qn("w:tblBorders"))
    if old is not None:
        tblPr.remove(old)
    tblPr.append(borders)


def set_row_props(row, header=False, cant_split=True):
    trPr = row._tr.get_or_add_trPr()
    if header:
        el = OxmlElement("w:tblHeader")
        trPr.append(el)
    if cant_split:
        el = OxmlElement("w:cantSplit")
        trPr.append(el)


def make_table(doc, headers, rows, col_widths_cm=None, font_size=12,
               header_font_size=None, align=None, borderless=False):
    """
    headers: список заголовков; rows: списки ячеек.
    align: dict col->'c'/'l'/'r' для тела (шапка всегда по центру).
    """
    header_font_size = header_font_size or font_size
    n_cols = len(headers)
    table = doc.add_table(rows=1, cols=n_cols)
    table.alignment = WD_TABLE_ALIGNMENT.CENTER
    table.autofit = False
    set_table_borders(table, none=borderless)

    hdr = table.rows[0]
    set_row_props(hdr, header=True)
    for i, htext in enumerate(headers):
        c = hdr.cells[i]
        c.text = ""
        p = c.paragraphs[0]
        r = p.add_run(htext)
        set_run_font(r, FONT, header_font_size, bold=True)
        para_fmt(p, align="center", first_indent_cm=0, before=1, after=1, line=1.0)
        if not borderless:
            set_cell_border(c)

    for row_data in rows:
        cells = table.add_row()
        set_row_props(cells, header=False)
        for i, val in enumerate(row_data):
            c = cells.cells[i]
            c.text = ""
            p = c.paragraphs[0]
            r = p.add_run(str(val))
            set_run_font(r, FONT, font_size)
            a = "left"
            if align and align.get(i) == "c":
                a = "center"
            elif align and align.get(i) == "r":
                a = "right"
            para_fmt(p, align=a, first_indent_cm=0, before=1, after=1, line=1.0)
            if not borderless:
                set_cell_border(c)

    if col_widths_cm:
        for row in table.rows:
            for i, w in enumerate(col_widths_cm):
                row.cells[i].width = Cm(w)
    return table


# =============================== колонтитулы ===============================
def add_page_field(paragraph):
    run = paragraph.add_run()
    set_run_font(run, FONT, 12)
    fld1 = OxmlElement("w:fldChar"); fld1.set(qn("w:fldCharType"), "begin")
    instr = OxmlElement("w:instrText"); instr.set(qn("xml:space"), "preserve")
    instr.text = " PAGE "
    fld2 = OxmlElement("w:fldChar"); fld2.set(qn("w:fldCharType"), "end")
    run._r.append(fld1); run._r.append(instr); run._r.append(fld2)


def setup_doc():
    doc = Document()
    # стиль Normal
    st = doc.styles["Normal"]
    st.font.name = FONT
    st.font.size = Pt(14)
    st.font.color.rgb = RGBColor(0, 0, 0)
    rPr = st.element.get_or_add_rPr()
    rFonts = rPr.find(qn("w:rFonts"))
    if rFonts is None:
        rFonts = OxmlElement("w:rFonts"); rPr.append(rFonts)
    for attr in ("w:ascii", "w:hAnsi", "w:cs", "w:eastAsia"):
        rFonts.set(qn(attr), FONT)
    st.paragraph_format.space_before = Pt(0)
    st.paragraph_format.space_after = Pt(0)
    st.paragraph_format.line_spacing = 1.0

    # принудительно переводим ВСЕ стили шаблона на Times New Roman
    styles_el = st.element.getroottree().getroot()
    for rFonts in styles_el.iter(qn("w:rFonts")):
        for attr in ("asciiTheme", "hAnsiTheme", "eastAsiaTheme", "cstheme"):
            if rFonts.get(qn("w:" + attr)) is not None:
                del rFonts.attrib[qn("w:" + attr)]
        for attr in ("w:ascii", "w:hAnsi", "w:cs", "w:eastAsia"):
            rFonts.set(qn(attr), FONT)
    # docDefaults
    docDefaults = styles_el.find(qn("w:docDefaults"))
    if docDefaults is not None:
        rPrDefault = docDefaults.find(qn("w:rPrDefault"))
        if rPrDefault is not None:
            rPr = rPrDefault.find(qn("w:rPr"))
            if rPr is None:
                rPr = OxmlElement("w:rPr"); rPrDefault.append(rPr)
            rFonts = rPr.find(qn("w:rFonts"))
            if rFonts is None:
                rFonts = OxmlElement("w:rFonts"); rPr.append(rFonts)
            for attr in ("w:ascii", "w:hAnsi", "w:cs", "w:eastAsia"):
                rFonts.set(qn(attr), FONT)
            sz = rPr.find(qn("w:sz"))
            if sz is None:
                sz = OxmlElement("w:sz"); rPr.append(sz)
            sz.set(qn("w:val"), "28")

    sec = doc.sections[0]
    sec.page_width = Mm(PAGE_W_MM)
    sec.page_height = Mm(PAGE_H_MM)
    sec.left_margin = Mm(MARGIN_L)
    sec.right_margin = Mm(MARGIN_R)
    sec.top_margin = Mm(MARGIN_T)
    sec.bottom_margin = Mm(MARGIN_B)
    sec.different_first_page_header_footer = True

    # нижний колонтитул: номер страницы справа (кроме титульного листа)
    footer = sec.footer
    p = footer.paragraphs[0]
    p.alignment = WD_ALIGN_PARAGRAPH.RIGHT
    para_fmt(p, align="right", first_indent_cm=0, before=0, after=0)
    add_page_field(p)
    return doc


# =============================== модель страниц ===============================
LINE_K = 1.15          # одинарный интервал Word ≈ 1.15 кегля
CELL_PAD_PT = 4.0      # внутренние отступы ячейки
TABLE_ROW_PAD = 2.0


def text_width_pt(text, font=FONT, size=14):
    fam = "Times-Roman" if font == FONT else "Courier"
    try:
        return stringWidth(text, fam, size)
    except Exception:
        return len(text) * size * 0.5


def wrap_lines(text, first_indent_pt=0.0, width_pt=TEXT_W_PT, font=FONT, size=14):
    """Сколько строк займёт абзац при переносе по ширине."""
    total = 0
    for explicit in text.split("\n"):
        words = explicit.split(" ")
        if not words:
            total += 1
            continue
        line_w = first_indent_pt
        lines = 1
        for w in words:
            ww = text_width_pt(w + " ", font, size)
            if line_w + ww > width_pt and line_w > 0:
                lines += 1
                line_w = ww
            else:
                line_w += ww
        total += lines
    return total


def para_height(text, size=14, first_indent_cm=1.25, font=FONT):
    ind = first_indent_cm * 72 / 25.4 if first_indent_cm else 0.0
    n = wrap_lines(text, first_indent_pt=ind, font=font, size=size)
    return n * size * LINE_K


def fig_height(img_path, width_cm):
    with Image.open(img_path) as im:
        w, h = im.size
    h_cm = width_cm * h / w
    return h_cm * 72 / 25.4 + 2 * (14 * LINE_K) + 8   # картинка + подпись + отступы


def table_height(headers, rows, col_widths_cm, font_size=12):
    def cell_lines(text, width_cm):
        usable = width_cm * 72 / 25.4 - 2 * CELL_PAD_PT
        return wrap_lines(str(text), width_pt=max(usable, 20), size=font_size)

    h = 0.0
    hl = max(cell_lines(x, col_widths_cm[i]) for i, x in enumerate(headers))
    h += hl * font_size * LINE_K + TABLE_ROW_PAD + CELL_PAD_PT
    for row in rows:
        rl = max(cell_lines(str(row[i]), col_widths_cm[i]) for i in range(len(row)))
        h += rl * font_size * LINE_K + TABLE_ROW_PAD + CELL_PAD_PT
    return h
