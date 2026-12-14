#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Мини-рендерер окон Windows Forms / Windows для скриншотов отчёта (Pillow)."""
from PIL import Image, ImageDraw, ImageFont

FDIR = "/usr/share/fonts/truetype/dejavu/"
_cache = {}


def F(size=12, bold=False, mono=False):
    key = (size, bold, mono)
    if key not in _cache:
        if mono:
            name = "DejaVuSansMono-Bold.ttf" if bold else "DejaVuSansMono.ttf"
        else:
            name = "DejaVuSans-Bold.ttf" if bold else "DejaVuSans.ttf"
        _cache[key] = ImageFont.truetype(FDIR + name, size)
    return _cache[key]


# Палитра приложения (SkladUchet/Ui/Theme.cs)
PRIMARY = (94, 43, 52)
PRIMARY_DARK = (72, 32, 39)
ACCENT = (155, 76, 84)
ACCENT_DARK = (126, 60, 68)
PLUM = (108, 76, 106)
AMBER = (176, 128, 78)
SUCCESS = (74, 124, 96)
DANGER = (160, 68, 68)
BG = (247, 243, 242)
CARD = (255, 255, 255)
SURFACE = (243, 236, 236)
TEXT = (58, 45, 46)
MUTED = (138, 116, 118)
GRID_ALT = (250, 244, 244)
WHITE = (255, 255, 255)
LINE = (190, 178, 180)


class Painter:
    def __init__(self, w, h, bg=BG, title=None, title_fg=WHITE, title_bg=PRIMARY,
                 chrome=30, scale=1):
        self.w, self.h = w, h
        self.img = Image.new("RGB", (w, h), bg)
        self.d = ImageDraw.Draw(self.img)
        self.chrome = chrome
        if title is not None:
            self.window_chrome(title, title_fg, title_bg)

    # ---------- базовые ----------
    def rect(self, x, y, w, h, fill=None, outline=None, r=0, width=1):
        if r > 0:
            self.d.rounded_rectangle([x, y, x + w, y + h], radius=r, fill=fill,
                                     outline=outline, width=width)
        else:
            self.d.rectangle([x, y, x + w, y + h], fill=fill, outline=outline,
                             width=width)

    def text(self, x, y, s, font=None, fill=TEXT, anchor="la"):
        self.d.text((x, y), s, font=font or F(12), fill=fill, anchor=anchor)

    def text_center(self, x, y, s, font=None, fill=TEXT):
        self.d.text((x, y), s, font=font or F(12), fill=fill, anchor="mm")

    # ---------- окно ----------
    def window_chrome(self, title, fg=WHITE, bg=PRIMARY, h=30):
        self.rect(0, 0, self.w, h, fill=bg)
        self.text(12, h // 2, title, font=F(13, True), fill=fg, anchor="lm")
        # кнопки окна
        cx = self.w - 16
        for sym in ("—", "□", "✕"):
            self.text_center(cx, h // 2, sym, font=F(12), fill=fg)
            cx -= 26

    # ---------- виджеты ----------
    def button(self, x, y, w, h, label, bg=ACCENT, fg=WHITE, bold=True, fs=11,
               r=6, outline=None):
        self.rect(x, y, w, h, fill=bg, outline=outline, r=r)
        self.text_center(x + w / 2, y + h / 2, label, font=F(fs, bold), fill=fg)

    def textbox(self, x, y, w, h, value="", fs=11, gray=False):
        self.rect(x, y, w, h, fill=WHITE, outline=(120, 110, 112), r=1)
        if value:
            self.text(x + 6, y + h / 2, value, font=F(fs), fill=(120, 120, 120) if gray else TEXT, anchor="lm")

    def combo(self, x, y, w, h, value, fs=11):
        self.rect(x, y, w, h, fill=WHITE, outline=(120, 110, 112), r=1)
        self.text(x + 6, y + h / 2, value, font=F(fs), fill=TEXT, anchor="lm")
        self.rect(x + w - 19, y + 2, 17, h - 4, fill=(238, 232, 232), outline=(170, 160, 162))
        self.d.polygon([(x + w - 15, y + h / 2 - 2), (x + w - 5, y + h / 2 - 2),
                        (x + w - 10, y + h / 2 + 4)], fill=(70, 60, 62))

    def grid(self, x, y, w, h, columns, rows, col_weights=None, fs=10,
             header_h=34, row_h=26, align=None, colors=None, bold_rows=None):
        """columns: список заголовков; rows: список списков текстов."""
        n = len(columns)
        col_weights = col_weights or [1] * n
        total = sum(col_weights)
        widths = [int(w * cw / total) for cw in col_weights]
        widths[-1] = w - sum(widths[:-1])
        self.rect(x, y, w, h, fill=WHITE, outline=LINE)
        # шапка
        self.rect(x, y, w, header_h, fill=PRIMARY)
        cx = x
        for i, c in enumerate(columns):
            self.text_center(cx + widths[i] / 2, y + header_h / 2, c, font=F(fs, True), fill=WHITE)
            if i:
                self.d.line([cx, y, cx, y + header_h], fill=PRIMARY_DARK)
            cx += widths[i]
        # строки
        cy = y + header_h
        for ri, row in enumerate(rows):
            if cy + row_h > y + h:
                break
            if ri % 2 == 1:
                self.rect(x, cy, w, row_h, fill=GRID_ALT)
            self.d.line([x, cy, x + w, cy], fill=(225, 216, 216))
            cx = x
            for i, cell in enumerate(row):
                col = TEXT
                if colors and colors.get((ri, i)):
                    col = colors[(ri, i)]
                fnt = F(fs, True) if (bold_rows and ri in bold_rows) else F(fs)
                if align and align.get(i) == "c":
                    self.text_center(cx + widths[i] / 2, cy + row_h / 2, str(cell), font=fnt, fill=col)
                elif align and align.get(i) == "r":
                    self.text(cx + widths[i] - 6, cy + row_h / 2, str(cell), font=fnt, fill=col, anchor="rm")
                else:
                    self.text(cx + 6, cy + row_h / 2, str(cell), font=fnt, fill=col, anchor="lm")
                cx += widths[i]
            cy += row_h

    def menustrip(self, items, h=26, bg=PRIMARY):
        self.rect(0, 0, self.w, h, fill=bg)
        x = 10
        for it in items:
            self.text(x, h / 2, it, font=F(11), fill=WHITE, anchor="lm")
            x += int(self.d.textlength(it, font=F(11))) + 26

    def statusbar(self, text, y=None, h=22):
        y = self.h - h if y is None else y
        self.rect(0, y, self.w, h, fill=(240, 234, 234))
        self.d.line([0, y, self.w, y], fill=LINE)
        self.text(10, y + h / 2, text, font=F(10), fill=MUTED, anchor="lm")

    def save(self, path):
        self.img.save(path)


# ---------- диалоги Windows ----------
def draw_msgbox(parent_img, title, message, icon="warning", buttons=("OK",),
                x=None, y=None, w=430):
    """Модальный MessageBox поверх снимка родительского окна."""
    img = parent_img.copy()
    d = ImageDraw.Draw(img)
    lines = message.split("\n")
    h = 78 + len(lines) * 18 + 40
    W, H = img.size
    x = (W - w) // 2 if x is None else x
    y = (H - h) // 2 if y is None else y
    # тень
    d.rectangle([x + 4, y + 4, x + w + 4, y + h + 4], fill=(210, 200, 200))
    d.rectangle([x, y, x + w, y + h], fill=(250, 250, 250), outline=(120, 110, 112))
    d.rectangle([x, y, x + w, y + 30], fill=(255, 255, 255))
    d.line([x, y + 30, x + w, y + 30], fill=(200, 190, 190))
    d.text((x + 10, y + 15), title, font=F(11, True), fill=(40, 40, 40), anchor="lm")
    d.text((x + w - 20, y + 15), "✕", font=F(11), fill=(90, 90, 90), anchor="mm")
    # иконка
    icx, icy = x + 28, y + 30 + (h - 30 - 40) / 2 + 6
    if icon == "warning":
        d.polygon([(icx, icy - 16), (icx - 17, icy + 13), (icx + 17, icy + 13)], fill=(240, 190, 60), outline=(200, 150, 30))
        d.text((icx, icy + 2), "!", font=F(14, True), fill=(90, 60, 10), anchor="mm")
    elif icon == "error":
        d.ellipse([icx - 15, icy - 15, icx + 15, icy + 15], fill=(200, 70, 70))
        d.text((icx, icy), "✕", font=F(14, True), fill=WHITE, anchor="mm")
    elif icon == "info":
        d.ellipse([icx - 15, icy - 15, icx + 15, icy + 15], fill=(80, 130, 200))
        d.text((icx, icy), "i", font=F(15, True), fill=WHITE, anchor="mm")
    elif icon == "question":
        d.ellipse([icx - 15, icy - 15, icx + 15, icy + 15], fill=(80, 130, 200))
        d.text((icx, icy), "?", font=F(15, True), fill=WHITE, anchor="mm")
    # текст
    ty = y + 44
    for ln in lines:
        d.text((x + 58, ty), ln, font=F(11), fill=(30, 30, 30))
        ty += 18
    # кнопки
    bw, bh = 86, 26
    bx = x + w - 16 - bw
    by = y + h - 14 - bh
    for b in reversed(buttons):
        d.rectangle([bx, by, bx + bw, by + bh], fill=(225, 225, 225), outline=(120, 115, 115))
        d.text((bx + bw / 2, by + bh / 2), b, font=F(11), fill=(20, 20, 20), anchor="mm")
        bx -= bw + 12
    return img


def draw_inputbox(parent_img, title, prompt, value=""):
    """Диалог InputBox (Microsoft.VisualBasic) поверх снимка."""
    img = parent_img.copy()
    d = ImageDraw.Draw(img)
    w, h = 400, 150
    W, H = img.size
    x, y = (W - w) // 2, (H - h) // 2
    d.rectangle([x + 4, y + 4, x + w + 4, y + h + 4], fill=(210, 200, 200))
    d.rectangle([x, y, x + w, y + h], fill=(250, 250, 250), outline=(120, 110, 112))
    d.rectangle([x, y, x + w, y + 28], fill=(255, 255, 255))
    d.line([x, y + 28, x + w, y + 28], fill=(200, 190, 190))
    d.text((x + 10, y + 14), title, font=F(11, True), fill=(40, 40, 40), anchor="lm")
    d.text((x + w - 20, y + 14), "✕", font=F(11), fill=(90, 90, 90), anchor="mm")
    d.text((x + 16, y + 42), prompt, font=F(11), fill=(30, 30, 30))
    d.rectangle([x + 16, y + 66, x + w - 16, y + 92], fill=WHITE, outline=(120, 110, 112))
    if value:
        d.text((x + 22, y + 79), value, font=F(11), fill=TEXT, anchor="lm")
    else:
        d.line([x + 22, y + 70, x + 22, y + 88], fill=(30, 30, 30))  # каретка
    bx, by, bw, bh = x + w - 16 - 82, y + h - 14 - 26, 82, 26
    d.rectangle([bx, by, bx + bw, by + bh], fill=(225, 225, 225), outline=(120, 115, 115))
    d.text((bx + bw / 2, by + bh / 2), "ОК", font=F(11), fill=(20, 20, 20), anchor="mm")
    d.rectangle([bx - 94, by, bx - 12, by + bh], fill=(225, 225, 225), outline=(120, 115, 115))
    d.text((bx - 53, by + bh / 2), "Отмена", font=F(11), fill=(20, 20, 20), anchor="mm")
    return img
