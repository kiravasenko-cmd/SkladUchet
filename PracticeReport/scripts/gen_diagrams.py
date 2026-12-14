#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Диаграммы отчёта: Рис. 2.1, 4.1, 4.2, 4.3, Б.1 (matplotlib + DejaVuSans)."""
import matplotlib
matplotlib.use("Agg")
import matplotlib.pyplot as plt
from matplotlib.patches import FancyBboxPatch, Rectangle, FancyArrowPatch
from matplotlib import font_manager

FONT = "/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf"
FONT_B = "/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf"
font_manager.fontManager.addfont(FONT)
font_manager.fontManager.addfont(FONT_B)
plt.rcParams["font.family"] = "DejaVu Sans"

OUT = "/home/user/SkladUchet/PracticeReport/images/"


def box(ax, x, y, w, h, text, fc="#FFFFFF", ec="#3A2D2E", lw=1.4, fs=10.5,
        bold=False, tc="#3A2D2E", rounded=True):
    style = "round,pad=0.15,rounding_size=0.6" if rounded else "square,pad=0.1"
    p = FancyBboxPatch((x, y), w, h, boxstyle=style, linewidth=lw,
                       edgecolor=ec, facecolor=fc, mutation_aspect=1)
    ax.add_patch(p)
    ax.text(x + w / 2, y + h / 2, text, ha="center", va="center", fontsize=fs,
            color=tc, fontweight="bold" if bold else "normal", linespacing=1.25)
    return p


def arrow(ax, x1, y1, x2, y2, color="#5E2B34", lw=1.6, style="-|>", ms=12,
          ls="-"):
    a = FancyArrowPatch((x1, y1), (x2, y2), arrowstyle=style, mutation_scale=ms,
                        linewidth=lw, color=color, linestyle=ls,
                        shrinkA=0, shrinkB=0, zorder=1)
    ax.add_patch(a)


def flowlabel(ax, fig, x, y, text, fs=8.6):
    """Подпись потока с белой подложкой (Rectangle), чтобы стрелки не пересекали текст."""
    t = ax.text(x, y, text, ha="center", va="center", fontsize=fs, color="#5E2B34",
                linespacing=1.2, zorder=3)
    fig.canvas.draw()
    bb = t.get_window_extent(renderer=fig.canvas.get_renderer())
    inv = ax.transData.inverted()
    (x0, y0), (x1, y1) = inv.transform([[bb.x0, bb.y0], [bb.x1, bb.y1]])
    padx = (x1 - x0) * 0.05 + 0.35
    pady = (y1 - y0) * 0.10 + 0.25
    r = Rectangle((x0 - padx, y0 - pady), (x1 - x0) + 2 * padx, (y1 - y0) + 2 * pady,
                  facecolor="white", edgecolor="none", zorder=2)
    ax.add_patch(r)


# ============================================================ Рисунок 2.1
def fig21():
    fig, ax = plt.subplots(figsize=(12.6, 8.2), dpi=200)
    ax.set_xlim(0, 100)
    ax.set_ylim(0, 100)
    ax.axis("off")
    ax.text(50, 97, "Информационные потоки складского учёта запасных частей\nи комплектующих на ОАО «Гомсельмаш»",
            ha="center", va="top", fontsize=13, fontweight="bold", linespacing=1.3)

    box(ax, 33, 42, 34, 15, "АИС «Складской учёт»\n(база данных MS SQL Server,\nрабочие места склада)",
        fc="#F3ECEC", ec="#5E2B34", lw=2, fs=11, bold=True)

    box(ax, 2, 74, 26, 11, "Цехи и участки\n(производственные подразделения)", fc="#FFFFFF")
    box(ax, 37, 74, 26, 11, "Служба главного\nмеханика (ремонт)", fc="#FFFFFF")
    box(ax, 72, 74, 26, 11, "Управление снабжения\n(закупка ЗЧ и К)", fc="#FFFFFF")
    box(ax, 2, 12, 26, 11, "Бухгалтерия\n(учёт материальных\nценностей)", fc="#FFFFFF")
    box(ax, 37, 12, 26, 11, "Планово-экономический\nотдел", fc="#FFFFFF")
    box(ax, 72, 12, 26, 11, "Руководство\n(принятие решений)", fc="#FFFFFF")

    arrow(ax, 15, 74, 38, 57.5)
    arrow(ax, 50, 74, 50, 57.5)
    arrow(ax, 85, 74, 62, 57.5)
    arrow(ax, 38, 42, 15, 23.5)
    arrow(ax, 50, 42, 50, 23.5)
    arrow(ax, 62, 42, 85, 23.5)

    flowlabel(ax, fig, 21.5, 67.5, "заявки на выдачу ЗЧ и К,\nлимитные карты")
    flowlabel(ax, fig, 50, 66.5, "заказ-наряды на ремонт")
    flowlabel(ax, fig, 80.5, 67.5, "приходные накладные,\nспецификации поставок")
    flowlabel(ax, fig, 21.5, 32, "ведомости движения\nматериальных ценностей")
    flowlabel(ax, fig, 50, 31, "остатки и обороты по складам")
    flowlabel(ax, fig, 80.5, 32, "отчёты, сводки,\nданные для планирования")

    box(ax, 2, 44.5, 24, 10, "Кладовщики складов ЗЧ и К\n(регистрация операций)", fc="#EFE7E7")
    box(ax, 74, 44.5, 24, 10, "Инженер-программист\n(сопровождение АИС)", fc="#EFE7E7")
    arrow(ax, 26, 49.5, 33, 49.5, lw=1.8)
    arrow(ax, 74, 49.5, 67, 49.5, lw=1.8)
    flowlabel(ax, fig, 29.5, 53.2, "данные\nопераций", fs=8.2)
    flowlabel(ax, fig, 70.5, 53.2, "настройки,\nобновление", fs=8.2)

    fig.savefig(OUT + "fig21_flows.png", bbox_inches="tight", facecolor="white")
    plt.close(fig)


# ============================================================ Рисунок 4.1 (IDEF0 A0)
def fig41():
    fig, ax = plt.subplots(figsize=(12.6, 7.8), dpi=200)
    ax.set_xlim(0, 100)
    ax.set_ylim(0, 100)
    ax.axis("off")

    box(ax, 27, 34, 46, 20, "A0\nВести складской учёт запасных частей\nи комплектующих в АИС",
        fc="#F3ECEC", ec="#5E2B34", lw=2.2, fs=12, bold=True)

    # входы (слева) — стрелки строго в боковую грань блока (y в 34..54)
    inputs = ["Данные о поступлении ЗЧ и К", "Заявки на выдачу ЗЧ и К", "Данные инвентаризации"]
    ys = [51, 44, 37]
    for t, y in zip(inputs, ys):
        box(ax, 1, y - 3.25, 22, 6.5, t, fc="#FFFFFF", fs=9.2)
        arrow(ax, 23, y, 27, y)

    outputs = ["Остатки ЗЧ и К на складах", "Отчёты и ведомости", "Данные для планирования закупок"]
    for t, y in zip(outputs, ys):
        box(ax, 77, y - 3.25, 22, 6.5, t, fc="#FFFFFF", fs=9.2)
        arrow(ax, 73, y, 77, y)

    ctrls = ["Положение о складском учёте", "Должностные инструкции", "Закон РБ № 99-З «О защите информации»"]
    xs = [12, 40, 62]
    ws = [22, 22, 32]
    for t, x, w in zip(ctrls, xs, ws):
        box(ax, x, 82, w, 8, t, fc="#FFFFFF", fs=9.2)
        arrow(ax, x + w / 2, 82, max(min(x + w / 2, 70), 30), 54)

    mechs = ["Кладовщик, инженер-программист", "ПЭВМ, сервер MS SQL Server, ЛВС", "АИС «Складской учёт» (C#, WinForms)"]
    xs = [4, 32, 62]
    ws = [26, 28, 33]
    for t, x, w in zip(mechs, xs, ws):
        box(ax, x, 8, w, 8, t, fc="#FFFFFF", fs=9.2)
        arrow(ax, x + w / 2, 16, max(min(x + w / 2, 70), 30), 34)

    ax.text(2, 72, "ВХОДЫ", fontsize=10, fontweight="bold", color="#5E2B34")
    ax.text(88, 72, "ВЫХОДЫ", fontsize=10, fontweight="bold", color="#5E2B34")
    ax.text(2, 93, "УПРАВЛЕНИЕ", fontsize=10, fontweight="bold", color="#5E2B34")
    ax.text(2, 2, "МЕХАНИЗМЫ", fontsize=10, fontweight="bold", color="#5E2B34")

    fig.savefig(OUT + "fig41_idef0_a0.png", bbox_inches="tight", facecolor="white")
    plt.close(fig)


# ============================================================ Рисунок 4.2 (декомпозиция)
def fig42():
    fig, ax = plt.subplots(figsize=(13.2, 8.8), dpi=200)
    ax.set_xlim(0, 118)
    ax.set_ylim(0, 100)
    ax.axis("off")
    ax.text(59, 98, "Декомпозиция A0 — функции АИС «Складской учёт»", ha="center",
            fontsize=12.5, fontweight="bold")

    # два ряда по 3 блока
    cols = [24, 52, 80]
    w = 22
    row1_y, row2_y, h = 52, 20, 15
    titles = [
        "A1\nВести справочники\n(ТМЦ, склады,\nкладовщики, операции)",
        "A2\nЗарегистрировать\nприход ЗЧ и К\nна склад",
        "A3\nЗарегистрировать\nрасход ЗЧ и К\nпо заявкам",
        "A4\nПровести\nинвентаризацию\nи корректировки",
        "A5\nРассчитать остатки\nна дату по складам",
        "A6\nСформировать отчёты\nи выгрузить\nдокументы",
    ]
    pos = [(cols[0], row1_y), (cols[1], row1_y), (cols[2], row1_y),
           (cols[0], row2_y), (cols[1], row2_y), (cols[2], row2_y)]
    for (x, y), t in zip(pos, titles):
        box(ax, x, y, w, h, t, fc="#F3ECEC", ec="#5E2B34", lw=1.8, fs=9.6)

    # входы слева
    box(ax, 0, 53, 20, 13, "Первичные документы:\nприходные накладные,\nзаявки цехов, сведения\nо ЗЧ и К", fc="#FFFFFF", fs=8.2)
    arrow(ax, 20, 59.5, 24, 59.5, lw=1.8)
    box(ax, 0, 21, 20, 13, "Данные инвентаризации\nи сверок остатков", fc="#FFFFFF", fs=8.2)
    arrow(ax, 20, 27.5, 24, 27.5, lw=1.8)

    # выходы справа
    arrow(ax, 102, 59.5, 106, 59.5, lw=1.8)
    flowlabel(ax, fig, 112, 59.5, "Данные движений\n(журнал операций)", fs=8.4)
    arrow(ax, 102, 27.5, 106, 27.5, lw=1.8)
    flowlabel(ax, fig, 112, 27.5, "Отчёты, ведомости,\nдокументы", fs=8.4)

    # последовательные связи в рядах
    arrow(ax, 46, 59.5, 52, 59.5, lw=1.8)
    arrow(ax, 74, 59.5, 80, 59.5, lw=1.8)
    arrow(ax, 46, 27.5, 52, 27.5, lw=1.8)
    arrow(ax, 74, 27.5, 80, 27.5, lw=1.8)
    # переход A3 -> A4 (вокруг рядов)
    arrow(ax, 91, 52, 91, 43, lw=1.5, style="-")
    arrow(ax, 91, 43, 35, 43, lw=1.5, style="-")
    arrow(ax, 35, 43, 35, 35, lw=1.5)

    # управление сверху
    box(ax, 24, 84, 78, 8, "Управление: положение о складском учёте, должностные инструкции, Закон РБ № 99-З «О защите информации»",
        fc="#FFFFFF", fs=8.8)
    for x in (35, 63, 91):
        arrow(ax, x, 84, x, 67, lw=1.1, ls="--", color="#7E3C44")
    flowlabel(ax, fig, 59, 79, "(управление распространяется на все функции A1–A6)", fs=7.8)

    # механизмы снизу
    box(ax, 24, 4, 78, 8, "Механизмы: кладовщик, инженер-программист; ПЭВМ, сервер MS SQL Server, АИС «Складской учёт»",
        fc="#FFFFFF", fs=8.8)
    for x in (35, 63, 91):
        arrow(ax, x, 12, x, 20, lw=1.1, ls="--", color="#7E3C44")

    fig.savefig(OUT + "fig42_idef0_dec.png", bbox_inches="tight", facecolor="white")
    plt.close(fig)


# ============================================================ Рисунок 4.3 (ER-схема)
def er_table(ax, x, y, w, name, fields, fs=9.0):
    row_h = 4.2
    head_h = 5.4
    box(ax, x, y, w, head_h, name, fc="#5E2B34", ec="#3A2D2E", lw=1.4, fs=fs + 0.8,
        bold=True, tc="white", rounded=False)
    cy = y - row_h
    for f in fields:
        ax.add_patch(Rectangle((x, cy), w, row_h, facecolor="white",
                               edgecolor="#3A2D2E", linewidth=1.0))
        ax.text(x + 1.0, cy + row_h / 2, f, ha="left", va="center", fontsize=fs)
        cy -= row_h


def fig43():
    fig, ax = plt.subplots(figsize=(13.4, 9.2), dpi=200)
    ax.set_xlim(0, 100)
    ax.set_ylim(0, 100)
    ax.axis("off")
    ax.text(50, 99, "Физическая ER-схема базы данных SkladUchet (СУБД MS SQL Server)",
            ha="center", fontsize=12.5, fontweight="bold")

    er_table(ax, 36, 68, 30, "bazadvizheniya  «База движения»", [
        "id  INT  PK IDENTITY",
        "kod_tmc  INT  FK → tovary",
        "kod_sklada  INT  FK → sklad",
        "tab_marka  NVARCHAR(20)  FK",
        "kod_operacii  INT  FK → operacii",
        "data_operacii  DATE  NOT NULL",
        "kolichestvo  DECIMAL(18,3)",
    ])
    er_table(ax, 1, 82, 27, "tovary  «ТМЦ»", [
        "kod_tmc  INT  PK IDENTITY",
        "naimenovanie  NVARCHAR(200)",
    ])
    er_table(ax, 1, 52, 27, "sklad  «Склад»", [
        "kod_sklada  INT  PK IDENTITY",
        "nazvanie  NVARCHAR(150)",
    ])
    er_table(ax, 1, 22, 27, "kladovshik  «Кладовщик»", [
        "tab_marka  NVARCHAR(20)  PK",
        "fio  NVARCHAR(200)",
    ])
    er_table(ax, 72, 82, 27, "operacii  «Операции»", [
        "kod_operacii  INT  PK IDENTITY",
        "nazvanie  NVARCHAR(100)",
    ])
    er_table(ax, 72, 52, 27, "polzovateli  «Пользователи»", [
        "id  INT  PK IDENTITY",
        "login  NVARCHAR(50)  UNIQUE",
        "parol  NVARCHAR(100)  SHA-256",
        "rol  NVARCHAR(30)",
    ])

    def link(x1, y1, x2, y2, label, lx, ly):
        arrow(ax, x1, y1, x2, y2, lw=1.5, style="-", color="#5E2B34")
        flowlabel(ax, fig, lx, ly, label, fs=8.8)

    link(28, 84, 36, 74, "1 — ∞", 31.5, 81.5)
    link(28, 56, 36, 62, "1 — ∞", 31.5, 56.5)
    link(28, 26, 36, 54, "1 — ∞", 31.5, 34)
    link(72, 84, 66, 74, "1 — ∞", 69.5, 81.5)
    ax.text(85, 38, "polzovateli — учётные записи\n(связей с движением нет)",
            fontsize=8.4, color="#5E2B34", ha="center", linespacing=1.2)

    ax.text(1, 8, "PK — первичный ключ,  FK — внешний ключ.\nИндексы: IX_bazadvizheniya_data (data_operacii),\nIX_bazadvizheniya_tmc_sklad (kod_tmc, kod_sklada).",
            fontsize=8.6, color="#3A2D2E", linespacing=1.3)

    fig.savefig(OUT + "fig43_er.png", bbox_inches="tight", facecolor="white")
    plt.close(fig)


# ============================================================ Рисунок Б.1 (оргструктура)
def figb1():
    fig, ax = plt.subplots(figsize=(13.2, 9.2), dpi=200)
    ax.set_xlim(0, 104)
    ax.set_ylim(0, 100)
    ax.axis("off")
    ax.text(52, 98.5, "Организационная структура управления ОАО «Гомсельмаш»",
            ha="center", fontsize=12.5, fontweight="bold")

    box(ax, 34, 87, 36, 7, "Министерство промышленности\nРеспублики Беларусь", fc="#EFE7E7", fs=9.5, bold=True)
    arrow(ax, 52, 87, 52, 82.8, lw=1.8)

    box(ax, 30, 73, 44, 9, "Генеральный директор ОАО «Гомсельмаш»\n(управляющая компания холдинга «ГОМСЕЛЬМАШ»)",
        fc="#5E2B34", ec="#3A2D2E", fs=9.6, bold=True, tc="white")

    # шина заместителей
    ax.plot([52, 52], [73, 70], color="#5E2B34", lw=1.3)
    cols = [6, 25, 44, 63, 82]
    w = 18
    ax.plot([cols[0] + w / 2, cols[-1] + w / 2], [70, 70], color="#5E2B34", lw=1.3)
    deputies = [
        "Первый заместитель —\nглавный инженер",
        "Заместитель\nпо производству",
        "Заместитель по\nкоммерческим вопросам",
        "Заместитель по идеологии\nи социальным вопросам",
        "Главный бухгалтер",
    ]
    for x, t in zip(cols, deputies):
        ax.plot([x + w / 2, x + w / 2], [70, 66.6], color="#5E2B34", lw=1.1)
        box(ax, x, 58, w, 8.6, t, fc="#FFFFFF", fs=8.2)

    # функциональные подразделения
    lvl2 = [
        "Производственные\nобъединения и цеха\n(заготовительный, литейный,\nмеханосборочный, ремонтный)",
        "Управление снабжения\nи сбыта, склады ЗЧ и К",
        "Научно-технический центр\nкомбайностроения (НТЦК),\nконструкторские бюро",
        "Управление кадров,\nучебный центр",
        "Отдел охраны труда,\nслужба АСУ/ИТ",
    ]
    for x, t in zip(cols, lvl2):
        arrow(ax, x + w / 2, 58, x + w / 2, 52.6, lw=1.1)
        box(ax, x, 38, w, 14.6, t, fc="#FFFFFF", fs=8.0)

    # холдинг: дочерние компании и филиалы (стрелки по боковым коридорам)
    box(ax, 8, 12, 42, 15, "Дочерние компании холдинга:\nОАО «ЗЛиН» (литьё и нормали), ОАО «ГЗ СИиТО»\n(специнструмент и оснастка), ОАО «СМЗ»\n(Светлогорский машиностроительный завод),\nОАО «НТЦК», ОАО «СП-Строй»", fc="#EFE7E7", fs=8.2)
    box(ax, 54, 12, 44, 15, "Филиалы ОАО «Гомсельмаш»:\n«Топаз», санаторий «Машиностроитель»,\nДворец культуры «Гомсельмаш», СОК «Гомсельмаш»,\n«Юбилейный-Агро», производство\n«Светлогорский машиностроительный завод»", fc="#EFE7E7", fs=8.2)
    # левый коридор x=3, правый x=101
    arrow(ax, 30, 77, 3, 77, lw=1.1, ls="--", style="-", color="#7E3C44")
    arrow(ax, 3, 77, 3, 19.5, lw=1.1, style="-", color="#7E3C44")
    arrow(ax, 3, 19.5, 8, 19.5, lw=1.1, color="#7E3C44")
    arrow(ax, 74, 77, 101, 77, lw=1.1, ls="--", style="-", color="#7E3C44")
    arrow(ax, 101, 77, 101, 19.5, lw=1.1, style="-", color="#7E3C44")
    arrow(ax, 101, 19.5, 98, 19.5, lw=1.1, color="#7E3C44")

    fig.savefig(OUT + "figb1_org.png", bbox_inches="tight", facecolor="white")
    plt.close(fig)


if __name__ == "__main__":
    fig21()
    fig41()
    fig42()
    fig43()
    figb1()
    print("diagrams done")
