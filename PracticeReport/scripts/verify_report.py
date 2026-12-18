#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Финальная проверка отчёта: целостность ZIP/XML, картинки, таблицы, страницы."""
import sys, zipfile, json, re
sys.path.insert(0, "/home/user/SkladUchet/PracticeReport/scripts")
from lxml import etree
import build_report as B
from report_lib import TEXT_H_PT

DOCX = "/home/user/SkladUchet/PracticeReport/Отчет_по_практике_Васенко_КП.docx"
NS = {"w": "http://schemas.openxmlformats.org/wordprocessingml/2006/main",
      "r": "http://schemas.openxmlformats.org/officeDocument/2006/relationships",
      "wp": "http://schemas.openxmlformats.org/drawingml/2006/wordprocessingDrawing"}

ok = True


def check(cond, msg):
    global ok
    print(("  OK   " if cond else "  FAIL ") + msg)
    if not cond:
        ok = False


print("=== 1. Целостность ZIP/XML ===")
z = zipfile.ZipFile(DOCX)
check(z.testzip() is None, "ZIP-архив целостен")
names = z.namelist()
check("word/document.xml" in names, "word/document.xml присутствует")
doc_xml = etree.fromstring(z.read("word/document.xml"))
styles_xml = etree.fromstring(z.read("word/styles.xml"))
check(True, f"document.xml разобран ({len(z.read('word/document.xml'))//1024} КБ)")

print("=== 2. Картинки и таблицы ===")
media = [n for n in names if n.startswith("word/media/")]
check(len(media) == 26, f"картинок в архиве: {len(media)} (ожидается 26)")
n_tables = len(doc_xml.findall(".//w:tbl", NS))
check(n_tables == 17, f"таблиц в документе: {n_tables} (ожидается 17)")
n_pict = len(doc_xml.findall(".//w:drawing", NS))
check(n_pict == 26, f"встроенных рисунков в тексте: {n_pict}")
captions = [t.text for t in doc_xml.findall(".//w:t", NS) if t.text and t.text.startswith("Рисунок")]
check(len(captions) == 26, f"подписей «Рисунок …»: {len(captions)}")
tcaps = [t.text for t in doc_xml.findall(".//w:t", NS) if t.text and t.text.startswith("Таблица")]
print(f"        подписей «Таблица …»: {len(tcaps)}")

print("=== 3. Оформление ===")
rf_styles = styles_xml.findall(".//w:rFonts", NS)
good = all(all(f.get("{%s}%s" % (NS["w"], a)) == "Times New Roman"
               for a in ("ascii", "hAnsi", "cs", "eastAsia")) for f in rf_styles)
check(good, f"все rFonts стилей — Times New Roman ({len(rf_styles)} шт.)")
rf_doc = doc_xml.findall(".//w:rFonts", NS)
ALLOWED = ("Times New Roman", "Courier New")
good2 = all(len({f.get("{%s}%s" % (NS["w"], a)) for a in ("ascii", "hAnsi", "cs", "eastAsia")}) == 1
            and f.get("{%s}ascii" % NS["w"]) in ALLOWED for f in rf_doc)
check(good2, f"все rFonts текста единообразны: Times New Roman / Courier New ({len(rf_doc)} шт.)")
themes = [f for f in rf_doc + rf_styles if any(f.get(qn) is not None for qn in
          ["{%s}asciiTheme" % NS["w"], "{%s}hAnsiTheme" % NS["w"]])]
check(len(themes) == 0, "тематические шрифты Word удалены")
sect = doc_xml.find(".//w:sectPr", NS)
pg = sect.find("w:pgSz", NS)
check(pg.get("{%s}w" % NS["w"]) == "11906" and pg.get("{%s}h" % NS["w"]) == "16838",
      "формат страницы A4 (11906×16838 twips)")
mar = sect.find("w:pgMar", NS)
m = {a: mar.get("{%s}%s" % (NS["w"], a)) for a in ("left", "right", "top", "bottom")}
check(m["left"] == "1701" and m["right"] == "850" and m["top"] == "1134" and m["bottom"] == "1134",
      f"поля 30/15/20/20 мм: {m}")
title_ref = sect.find("w:titlePg", NS)
check(title_ref is not None, "different_first_page_header_footer включён")
footer_xml = etree.fromstring(z.read([n for n in names if n.startswith("word/footer")][0]))
instr = " ".join(t.text or "" for t in footer_xml.findall(".//w:instrText", NS))
check("PAGE" in instr, "поле PAGE в нижнем колонтитуле")
fonts_footer = footer_xml.findall(".//w:rFonts", NS)
check(all(f.get("{%s}ascii" % NS["w"]) == "Times New Roman" for f in fonts_footer),
      "колонтитул — Times New Roman")

print("=== 4. Расчёт страниц заголовков (по высоте контента) ===")
blocks = B.build_blocks()
pages, toc_entries, toc_pages = B.measure_pages(blocks)
title_h = 38 * B.LINE
check(title_h < TEXT_H_PT, f"титульный лист помещается на 1 страницу ({title_h:.0f} / {TEXT_H_PT:.0f} пт)")
check(toc_pages == 1, f"«СОДЕРЖАНИЕ» занимает {toc_pages} стр.")
idx_of, j = {}, 0
for i, b in enumerate(blocks):
    if b[0] in ("h1", "h2", "hcenter"):
        idx_of[j] = i; j += 1
print("        ── итоговые номера страниц «СОДЕРЖАНИЯ» ──")
for n, b in enumerate(toc_entries):
    print(f"        стр. {pages.get(idx_of[n], 0):>3}  {b[1][:62]}")
last = max(pages.values())
total_est = last
for i, b in enumerate(blocks):
    pass
print(f"        последний заголовок на стр. {last}; ожидаемый объём ≈ {last + 12} стр.")

print("=== 5. Текстовая целостность ===")
all_text = "".join(t.text or "" for t in doc_xml.findall(".//w:t", NS))
for needle in ["Васенко Киры Павловны", "Гомсельмаш", "УНП" if False else "400051757",
               "2026/2027 учебный год", "ПРИЛОЖЕНИЕ Г", "SHA-256", "bazadvizheniya",
               "М.П."]:
    check(needle in all_text, f"текст содержит «{needle}»")
check("col_widths" not in all_text and "TODO" not in all_text, "нет артефактов генерации")
n_code = all_text.count("using System")
check(n_code > 50, f"листинг кода присутствует (вхождений «using System»: {n_code})")

print()
print("ИТОГ:", "все проверки пройдены" if ok else "ЕСТЬ ОШИБКИ")
sys.exit(0 if ok else 1)
