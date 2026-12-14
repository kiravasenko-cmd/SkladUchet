#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Скриншоты окон АИС «Складской учёт» и иллюстрации раздела 3."""
import sys
sys.path.insert(0, "/home/user/SkladUchet/PracticeReport/scripts")
from winlib import *
from PIL import Image, ImageDraw

OUT = "/home/user/SkladUchet/PracticeReport/images/"

# ---------- тестовые данные (запасные части и комплектующие) ----------
TMC_ROWS = [
    ["1", "Подшипник роликовый 180205", "✔"],
    ["2", "Ремень приводной ГРМ-1200", "✔"],
    ["3", "Фильтр масляный ФМ-01", "✔"],
    ["4", "Фильтр воздушный ФВ-320", "✔"],
    ["5", "Свеча зажигания А17ДВР", "✔"],
    ["6", "Гидроцилиндр ГЦ-160", "✔"],
    ["7", "Клапан впускной В-8", "✔"],
    ["8", "Шестерня приводная Z=24", "✔"],
    ["9", "Вал карданный К-90", "✔"],
    ["10", "Радиатор охлаждения РО-45", "✔"],
    ["11", "Стартер 24В СТ-142", "✔"],
    ["12", "Аккумуляторная батарея 6СТ-190", "✔"],
    ["13", "Насос шестерённый НШ-32", "✔"],
    ["14", "Шланг гидравлический 1200 мм", "✔"],
    ["15", "Прокладка ГБЦ металлическая", "✔"],
]

SKLAD_ROWS = [
    ["1", "Склад запчастей", "✔"],
    ["2", "Склад комплектующих", "✔"],
    ["3", "Склад материалов", "✔"],
    ["4", "Склад инструментов", "✔"],
    ["5", "Склад упаковки", "✔"],
    ["6", "Склад готовой продукции", "✔"],
    ["7", "Склад компьютерной техники", "✔"],
    ["8", "Склад канцтоваров", "✔"],
    ["9", "Склад хозяйственных товаров", "✔"],
    ["10", "Основной склад", "✔"],
]

KLAD_ROWS = [
    ["001", "Иванов Иван Иванович", "✔"],
    ["002", "Петрова Мария Сергеевна", "✔"],
    ["003", "Сидоров Алексей Петрович", "✔"],
    ["004", "Козлова Елена Викторовна", "✔"],
    ["005", "Морозов Дмитрий Андреевич", "✔"],
    ["006", "Литвинова Ольга Николаевна", "✔"],
    ["007", "Кравцов Сергей Игоревич", "✔"],
    ["008", "Белова Анна Владимировна", "✔"],
    ["009", "Грибов Павел Олегович", "✔"],
    ["010", "Романюк Татьяна Ивановна", "✔"],
]

OPER_ROWS = [
    ["1", "Приход", "✔"],
    ["2", "Расход", "✔"],
]

MOVE_ROWS = [
    ["14.05.2026", "Подшипник роликовый 180205", "Склад запчастей", "Иванов Иван Иванович", "Приход", "120"],
    ["14.05.2026", "Фильтр масляный ФМ-01", "Склад запчастей", "Петрова Мария Сергеевна", "Расход", "35"],
    ["13.05.2026", "Ремень приводной ГРМ-1200", "Склад комплектующих", "Сидоров Алексей Петрович", "Расход", "18"],
    ["13.05.2026", "Свеча зажигания А17ДВР", "Склад комплектующих", "Иванов Иван Иванович", "Приход", "240"],
    ["12.05.2026", "Гидроцилиндр ГЦ-160", "Склад запчастей", "Козлова Елена Викторовна", "Приход", "6"],
    ["12.05.2026", "Вал карданный К-90", "Склад запчастей", "Морозов Дмитрий Андреевич", "Расход", "4"],
    ["11.05.2026", "Насос шестерённый НШ-32", "Склад материалов", "Литвинова Ольга Николаевна", "Приход", "25"],
    ["11.05.2026", "Аккумуляторная батарея 6СТ-190", "Склад запчастей", "Иванов Иван Иванович", "Расход", "7"],
    ["10.05.2026", "Шланг гидравлический 1200 мм", "Склад материалов", "Кравцов Сергей Игоревич", "Приход", "60"],
]

STOCK_ROWS = [
    ["2", "Склад комплектующих", "3", "Фильтр масляный ФМ-01", "145"],
    ["2", "Склад комплектующих", "5", "Свеча зажигания А17ДВР", "240"],
    ["1", "Склад запчастей", "1", "Подшипник роликовый 180205", "380"],
    ["1", "Склад запчастей", "6", "Гидроцилиндр ГЦ-160", "12"],
    ["1", "Склад запчастей", "9", "Вал карданный К-90", "8"],
    ["1", "Склад запчастей", "11", "Стартер 24В СТ-142", "16"],
    ["1", "Склад запчастей", "12", "Аккумуляторная батарея 6СТ-190", "24"],
    ["3", "Склад материалов", "13", "Насос шестерённый НШ-32", "31"],
    ["3", "Склад материалов", "14", "Шланг гидравлический 1200 мм", "72"],
]

REPORT_ROWS = [
    ["1", "Склад запчастей", "1", "Подшипник роликовый 180205", "Иванов Иван Иванович", "14.05.2026", "Приход", "120"],
    ["1", "Склад запчастей", "3", "Фильтр масляный ФМ-01", "Петрова Мария Сергеевна", "14.05.2026", "Приход", "80"],
    ["1", "Склад запчастей", "3", "Фильтр масляный ФМ-01", "Петрова Мария Сергеевна", "13.05.2026", "Расход", "35"],
    ["2", "Склад комплектующих", "5", "Свеча зажигания А17ДВР", "Иванов Иван Иванович", "13.05.2026", "Приход", "240"],
    ["2", "Склад комплектующих", "2", "Ремень приводной ГРМ-1200", "Сидоров Алексей Петрович", "13.05.2026", "Расход", "18"],
    ["1", "Склад запчастей", "6", "Гидроцилиндр ГЦ-160", "Козлова Елена Викторовна", "12.05.2026", "Приход", "6"],
    ["1", "Склад запчастей", "9", "Вал карданный К-90", "Морозов Дмитрий Андреевич", "12.05.2026", "Расход", "4"],
    ["3", "Склад материалов", "13", "Насос шестерённый НШ-32", "Литвинова Ольга Николаевна", "11.05.2026", "Приход", "25"],
]


# ============================== Окна приложения ==============================
def screen_login(with_error=False):
    p = Painter(760, 320, BG, "Авторизация — Складской учёт")
    p.text(56, 56, "Логин:", font=F(12), fill=TEXT, anchor="lm")
    p.textbox(126, 46, 220, 26, "admin")
    p.text(56, 102, "Пароль:", font=F(12), fill=TEXT, anchor="lm")
    p.textbox(126, 92, 220, 26, "•••••" if not with_error else "")
    p.rect(126, 132, 13, 13, fill=WHITE, outline=(120, 110, 112))
    p.text(146, 132, "Показать пароль", font=F(11), fill=TEXT, anchor="lm")
    if with_error:
        p.text(56, 162, "Неверный логин или пароль.", font=F(11), fill=DANGER, anchor="lm")
    p.button(126, 196, 100, 32, "Войти", bg=ACCENT)
    p.button(246, 196, 100, 32, "Выход", bg=PRIMARY)
    p.text(56, 248, "Демонстрационные учётные записи: admin / admin, klad / klad, nabl / nabl",
           font=F(10), fill=MUTED, anchor="lm")
    p.text(56, 270, "База данных: SkladUchet @ .\\SERVER — товаров: 150, движений: 5526",
           font=F(10), fill=MUTED, anchor="lm")
    return p.img


def screen_main():
    p = Painter(1080, 700, BG, "Складской учёт")
    p.menustrip(["Справочники", "Документы", "Отчёты", "Сервис"])
    # заголовок
    p.text(30, 52, "СКЛАДСКОЙ УЧЁТ", font=F(20, True), fill=TEXT, anchor="lm")
    p.text(30, 84, "Обзор склада и быстрый доступ к работе", font=F(11), fill=MUTED, anchor="lm")
    # карточки
    cards = [("ТОВАРОВ В СПРАВОЧНИКЕ", "150", ACCENT),
             ("СКЛАДОВ", "10", PLUM),
             ("ДВИЖЕНИЙ ВСЕГО", "5 526", AMBER),
             ("ОБОРОТ ЗА 30 ДНЕЙ", "12 864", SUCCESS)]
    x = 30
    for title, val, color in cards:
        p.rect(x, 112, 190, 96, fill=WHITE, outline=LINE)
        p.rect(x, 112, 190, 5, fill=color)
        p.text(x + 16, 132, title, font=F(8, True), fill=MUTED, anchor="lm")
        p.text(x + 16, 168, val, font=F(21, True), fill=TEXT, anchor="lm")
        x += 202
    # график
    p.rect(30, 232, 830, 250, fill=WHITE, outline=LINE)
    p.text(44, 248, "Приход и расход по месяцам", font=F(11, True), fill=TEXT, anchor="lm")
    months = ["дек", "янв", "фев", "мар", "апр", "май"]
    prihod = [820, 940, 880, 1020, 1130, 1080]
    rashod = [640, 780, 700, 860, 950, 890]
    gx, gy, gw, gh = 70, 285, 770, 170
    p.d.line([gx, gy + gh, gx + gw, gy + gh], fill=(150, 140, 140))
    maxv = 1200
    for i, m in enumerate(months):
        cx = gx + 30 + i * 122
        h1 = int(gh * prihod[i] / maxv)
        h2 = int(gh * rashod[i] / maxv)
        p.rect(cx, gy + gh - h1, 34, h1, fill=ACCENT)
        p.rect(cx + 42, gy + gh - h2, 34, h2, fill=PLUM)
        p.text_center(cx + 38, gy + gh + 14, m, font=F(9), fill=MUTED)
    p.rect(700, 250, 12, 12, fill=ACCENT)
    p.text(718, 250, "Приход", font=F(9), fill=MUTED, anchor="lm")
    p.rect(770, 250, 12, 12, fill=PLUM)
    p.text(788, 250, "Расход", font=F(9), fill=MUTED, anchor="lm")
    # быстрые действия
    p.text(30, 500, "Быстрые действия", font=F(11, True), fill=TEXT, anchor="lm")
    x = 30
    for label in ("Остатки", "Приход / расход", "Инвентаризация", "Отчёты"):
        p.button(x, 524, 178, 44, label, bg=ACCENT, fs=11)
        x += 190
    p.text(32, 592, "Обновлено: 14.05.2026 10:24", font=F(10), fill=MUTED, anchor="lm")
    p.button(30, 616, 170, 32, "Обновить обзор", bg=SURFACE, fg=TEXT, r=8)
    p.statusbar("Пользователь: admin (Администратор)")
    p.save(OUT + "app_main.png")
    return p.img


def screen_spravochnik(title, columns, rows, count_text, path):
    p = Painter(1030, 590, BG, title)
    p.text(18, 16, title, font=F(16, True), fill=TEXT, anchor="lm")
    p.text(18, 66, "Поиск:", font=F(11), fill=TEXT, anchor="lm")
    p.textbox(78, 60, 200, 26)
    p.text(300, 66, "Фильтр:", font=F(11), fill=TEXT, anchor="lm")
    p.combo(352, 60, 150, 26, "Код")
    p.textbox(512, 60, 100, 26)
    p.text(618, 66, "до:", font=F(11), fill=TEXT, anchor="lm")
    p.textbox(648, 60, 100, 26)
    p.button(768, 59, 100, 27, "Сбросить", bg=SURFACE, fg=TEXT)
    p.button(18, 98, 120, 28, "Добавить", bg=ACCENT)
    p.button(148, 98, 120, 28, "Удалить", bg=DANGER)
    p.button(278, 98, 120, 28, "Обновить", bg=SURFACE, fg=TEXT)
    p.button(408, 98, 120, 28, "Сортировка", bg=SURFACE, fg=TEXT)
    p.grid(18, 158, 980, 360, columns, rows,
           col_weights=[12, 62, 8], align={0: "c", 2: "c"}, fs=10)
    p.text(1000, 532, count_text, font=F(10), fill=MUTED, anchor="rm")
    p.save(path)


def screen_tmc():
    screen_spravochnik("Справочник ТМЦ", ["Код", "Наименование ТМЦ", "Изм."],
                       TMC_ROWS, "Показано: 15 / 15", OUT + "app_tmc.png")


def screen_sklad():
    screen_spravochnik("Справочник Склады", ["Код", "Название склада", "Изм."],
                       SKLAD_ROWS, "Показано: 10 / 10", OUT + "app_sklad.png")


def screen_klad():
    screen_spravochnik("Справочник Кладовщики", ["Таб. номер", "ФИО кладовщика", "Изм."],
                       KLAD_ROWS, "Показано: 20 / 20", OUT + "app_klad.png")


def screen_oper():
    screen_spravochnik("Справочник Операции", ["Код", "Название операции", "Изм."],
                       OPER_ROWS, "Показано: 2 / 2", OUT + "app_oper.png")


def screen_move():
    p = Painter(1030, 620, BG, "Движение ТМЦ")
    # верхняя тёмная панель с вводом движения
    p.rect(0, 30, 1030, 150, fill=PRIMARY)
    p.text(18, 46, "Регистрация движения", font=F(15, True), fill=WHITE, anchor="lm")
    labels = [("ТМЦ:", 18), ("Склад:", 258), ("Кладовщик:", 448), ("Операция:", 720)]
    for t, x in labels:
        p.text(x, 92, t, font=F(10), fill=WHITE, anchor="lm")
    p.combo(58, 86, 190, 25, "Подшипник роликовый 180205", fs=9)
    p.combo(306, 86, 132, 25, "Склад запчастей", fs=9)
    p.combo(536, 86, 172, 25, "Иванов Иван Иванович", fs=9)
    p.combo(800, 86, 110, 25, "Приход", fs=9)
    p.text(18, 132, "Дата:", font=F(10), fill=WHITE, anchor="lm")
    p.combo(58, 126, 108, 25, "14.05.2026", fs=9)
    p.text(186, 132, "Кол-во:", font=F(10), fill=WHITE, anchor="lm")
    p.textbox(244, 126, 84, 25, "120")
    p.button(352, 125, 128, 27, "Добавить запись", bg=ACCENT, fs=9)
    # фильтры
    p.rect(0, 180, 1030, 110, fill=SURFACE)
    p.text(18, 192, "Фильтрация данных:", font=F(11, True), fill=TEXT, anchor="lm")
    p.text(18, 226, "Период с:", font=F(10), fill=TEXT, anchor="lm")
    p.combo(80, 220, 108, 25, "14.04.2026", fs=9)
    p.text(198, 226, "по:", font=F(10), fill=TEXT, anchor="lm")
    p.combo(224, 220, 108, 25, "14.05.2026", fs=9)
    p.text(352, 226, "ТМЦ:", font=F(10), fill=TEXT, anchor="lm")
    p.combo(352, 250, 158, 25, "(все)", fs=9)
    p.text(522, 226, "Склад:", font=F(10), fill=TEXT, anchor="lm")
    p.combo(522, 250, 138, 25, "(все)", fs=9)
    p.text(672, 226, "Кладовщик:", font=F(10), fill=TEXT, anchor="lm")
    p.combo(672, 250, 158, 25, "(все)", fs=9)
    p.text(842, 226, "Операция:", font=F(10), fill=TEXT, anchor="lm")
    p.combo(842, 250, 120, 25, "(все)", fs=9)
    p.button(18, 252, 110, 27, "Применить", bg=ACCENT, fs=9)
    p.button(140, 252, 130, 27, "Сбросить фильтр", bg=SURFACE, fg=TEXT, fs=9)
    p.button(282, 252, 110, 27, "В CSV", bg=SUCCESS, fs=9)
    p.button(760, 252, 130, 27, "Удалить запись", bg=DANGER, fs=9)
    p.button(902, 252, 100, 27, "Обновить", bg=SURFACE, fg=TEXT, fs=9)
    # журнал
    colors = {}
    for i, r in enumerate(MOVE_ROWS):
        colors[(i, 5)] = SUCCESS if r[4] == "Приход" else DANGER
        colors[(i, 4)] = SUCCESS if r[4] == "Приход" else DANGER
    p.grid(18, 300, 980, 258,
           ["Дата", "ТМЦ", "Склад", "Кладовщик", "Операция", "Кол-во"],
           MOVE_ROWS, col_weights=[10, 25, 15, 25, 10, 8],
           align={0: "c", 4: "c", 5: "c"}, fs=9, row_h=28, colors=colors)
    p.text(1000, 570, "Найдено записей: 5526", font=F(10), fill=MUTED, anchor="rm")
    p.save(OUT + "app_move.png")


def screen_stock():
    p = Painter(980, 620, BG, "Остатки по складам")
    p.rect(0, 30, 980, 118, fill=PRIMARY)
    p.text(18, 48, "Остатки на дату", font=F(12, True), fill=WHITE, anchor="lm")
    p.combo(180, 42, 120, 26, "14.05.2026", fs=10)
    p.text(18, 88, "Поиск товара или склада", font=F(10), fill=WHITE, anchor="lm")
    p.textbox(180, 82, 190, 26)
    p.button(384, 81, 110, 28, "Показать", bg=ACCENT, fs=10)
    p.button(506, 81, 150, 28, "Выгрузить в CSV", bg=SURFACE, fg=TEXT, fs=10)
    p.text(18, 122, "Учитываются движения до выбранной даты включительно. Нулевые остатки также показаны.",
           font=F(9), fill=(230, 214, 214), anchor="lm")
    p.grid(18, 164, 944, 380,
           ["Код склада", "Название склада", "Код ТМЦ", "Наименование ТМЦ", "Остаток"],
           STOCK_ROWS, col_weights=[10, 22, 8, 42, 12], align={0: "c", 2: "c", 4: "r"},
           fs=10, row_h=30)
    p.text(18, 562, "Позиций: 9   •   Суммарный остаток: 928   •   Только товары с движениями до выбранной даты",
           font=F(10), fill=TEXT, anchor="lm")
    p.save(OUT + "app_stock.png")


def screen_inventory():
    p = Painter(980, 640, BG, "Инвентаризация (сверка остатков)")
    p.rect(0, 30, 980, 150, fill=PRIMARY)
    p.text(18, 48, "Склад:", font=F(11), fill=WHITE, anchor="lm")
    p.combo(80, 42, 200, 27, "Склад запчастей", fs=10)
    p.text(18, 88, "Дата сверки:", font=F(11), fill=WHITE, anchor="lm")
    p.combo(118, 82, 110, 27, "14.05.2026", fs=10)
    p.text(248, 88, "Кладовщик:", font=F(11), fill=WHITE, anchor="lm")
    p.combo(344, 82, 190, 27, "Иванов Иван Иванович", fs=10)
    p.text(18, 128, "Фактически: вводите количество в жёлтые ячейки, затем оформите корректировки.",
           font=F(9), fill=(230, 214, 214), anchor="lm")
    rows = [
        ["1", "Подшипник роликовый 180205", "380", "372", "−8"],
        ["6", "Гидроцилиндр ГЦ-160", "12", "12", "0"],
        ["9", "Вал карданный К-90", "8", "9", "+1"],
        ["11", "Стартер 24В СТ-142", "16", "16", "0"],
        ["12", "Аккумуляторная батарея 6СТ-190", "24", "20", "−4"],
        ["13", "Насос шестерённый НШ-32", "31", "31", "0"],
        ["15", "Прокладка ГБЦ металлическая", "54", "55", "+1"],
    ]
    colors = {(0, 4): DANGER, (2, 4): SUCCESS, (4, 4): DANGER, (6, 4): SUCCESS}
    p.grid(18, 196, 944, 300,
           ["Код ТМЦ", "Наименование ТМЦ", "Учётный остаток", "Фактически", "Отклонение"],
           rows, col_weights=[8, 40, 14, 14, 12], align={0: "c", 2: "c", 3: "c", 4: "c"},
           fs=10, row_h=32, colors=colors)
    # жёлтые ячейки ввода в колонке «Фактически» (поверх сетки)
    facts = ["372", "12", "9", "16", "20", "31", "55"]
    for i, v in enumerate(facts):
        y = 230 + i * 32
        p.rect(624, y + 5, 90, 22, fill=(255, 244, 180), outline=(200, 180, 90))
        p.text_center(669, y + 16, v, font=F(10), fill=TEXT)
    p.button(18, 512, 210, 30, "Оформить корректировки", bg=ACCENT, fs=10)
    p.button(240, 512, 150, 30, "Выгрузить в Excel", bg=SUCCESS, fs=10)
    p.text(18, 560, "Сверено позиций: 7   •   Расхождений: 4   •   Оформление корректировок доступно администратору и кладовщику",
           font=F(10), fill=MUTED, anchor="lm")
    p.save(OUT + "app_inventory.png")


def screen_reports():
    p = Painter(1030, 600, BG, "Отчёты")
    p.rect(0, 30, 1030, 130, fill=PRIMARY)
    p.text(18, 44, "Отчёты", font=F(15, True), fill=WHITE, anchor="lm")
    p.text(18, 88, "Период с:", font=F(10), fill=WHITE, anchor="lm")
    p.combo(80, 82, 108, 25, "14.04.2026", fs=9)
    p.text(198, 88, "по:", font=F(10), fill=WHITE, anchor="lm")
    p.combo(224, 82, 108, 25, "14.05.2026", fs=9)
    p.text(352, 88, "Тип отчета:", font=F(10), fill=WHITE, anchor="lm")
    p.combo(432, 82, 310, 25, "Отчет по приходу", fs=9)
    p.button(18, 118, 120, 27, "Сформировать", bg=ACCENT, fs=9)
    p.button(148, 118, 120, 27, "Печать", bg=SURFACE, fg=TEXT, fs=9)
    p.button(278, 118, 120, 27, "В Excel", bg=SUCCESS, fs=9)
    p.button(408, 118, 120, 27, "В Word", bg=PLUM, fs=9)
    p.button(538, 118, 120, 27, "В CSV", bg=AMBER, fs=9)
    colors = {(i, 6): (SUCCESS if r[6] == "Приход" else DANGER) for i, r in enumerate(REPORT_ROWS)}
    p.grid(18, 178, 994, 320,
           ["Код склада", "Название склада", "Код ТМЦ", "Наименование ТМЦ",
            "ФИО кладовщика", "Дата операции", "Вид операции", "Количество"],
           REPORT_ROWS, col_weights=[8, 15, 7, 24, 19, 11, 10, 8],
           align={0: "c", 2: "c", 5: "c", 6: "c", 7: "c"}, fs=8, row_h=34, colors=colors)
    p.text(18, 516, "Записей: 8   •   Период: 14.04.2026 – 14.05.2026   •   Итого количество: 528",
           font=F(10), fill=TEXT, anchor="lm")
    p.save(OUT + "app_reports.png")


def screen_about():
    base = screen_main()
    msg = ("Складской учёт — автоматизированная система учёта товарно-материальных ценностей.\n\n"
           "Версия: 1.0.0.0\n"
           "Пользователь: admin (Администратор)\n"
           "Права: Администратор: справочники, движения, отчёты\n\n"
           "Возможности: справочники, журнал движений, остатки по складам,\n"
           "инвентаризация, отчёты с печатью и выгрузкой в Excel, Word и CSV.")
    img = draw_msgbox(base, "О программе", msg, icon="info", w=560)
    img.save(OUT + "app_about.png")


# ============================== Тесты (4.7–4.10) ==============================
def test_empty_field():
    base = screen_spravochnik_img("Справочник ТМЦ", ["Код", "Наименование ТМЦ", "Изм."],
                                  TMC_ROWS, "Показано: 15 / 15")
    step1 = draw_inputbox(base, "Добавление ТМЦ", "Введите наименование ТМЦ (до 200 символов):", "")
    img = draw_msgbox(step1, "Ошибка", "Наименование не может быть пустым.", icon="warning")
    img.save(OUT + "test_empty.png")


def test_duplicate():
    base = screen_spravochnik_img("Справочник ТМЦ", ["Код", "Наименование ТМЦ", "Изм."],
                                  TMC_ROWS, "Показано: 15 / 15")
    step1 = draw_inputbox(base, "Добавление ТМЦ", "Введите наименование ТМЦ (до 200 символов):",
                          "Подшипник роликовый 180205")
    img = draw_msgbox(step1, "Ошибка", "ТМЦ с таким наименованием уже существует.", icon="warning")
    img.save(OUT + "test_duplicate.png")


def test_fk_delete():
    base = screen_spravochnik_img("Справочник ТМЦ", ["Код", "Наименование ТМЦ", "Изм."],
                                  TMC_ROWS, "Показано: 15 / 15")
    img = draw_msgbox(base, "Ошибка", "Нельзя удалить, запись используется в движении.",
                      icon="error")
    img.save(OUT + "test_fk.png")


def test_wrong_password():
    base = screen_login(with_error=True)
    img = draw_msgbox(base, "Авторизация — Складской учёт",
                      "Неверный логин или пароль.\nВведите корректные учётные данные и повторите попытку.",
                      icon="error", w=460)
    img.save(OUT + "test_password.png")


def screen_spravochnik_img(title, columns, rows, count_text):
    p = Painter(1030, 590, BG, title)
    p.text(18, 16, title, font=F(16, True), fill=TEXT, anchor="lm")
    p.text(18, 66, "Поиск:", font=F(11), fill=TEXT, anchor="lm")
    p.textbox(78, 60, 200, 26)
    p.text(300, 66, "Фильтр:", font=F(11), fill=TEXT, anchor="lm")
    p.combo(352, 60, 150, 26, "Код")
    p.textbox(512, 60, 100, 26)
    p.text(618, 66, "до:", font=F(11), fill=TEXT, anchor="lm")
    p.textbox(648, 60, 100, 26)
    p.button(768, 59, 100, 27, "Сбросить", bg=SURFACE, fg=TEXT)
    p.button(18, 98, 120, 28, "Добавить", bg=ACCENT)
    p.button(148, 98, 120, 28, "Удалить", bg=DANGER)
    p.button(278, 98, 120, 28, "Обновить", bg=SURFACE, fg=TEXT)
    p.button(408, 98, 120, 28, "Сортировка", bg=SURFACE, fg=TEXT)
    p.grid(18, 158, 980, 360, columns, rows, col_weights=[12, 62, 8],
           align={0: "c", 2: "c"}, fs=10)
    p.text(1000, 532, count_text, font=F(10), fill=MUTED, anchor="rm")
    return p.img


# ============================== Раздел 3: сопровождение ==============================
def win31_setup():
    """Установка Windows: разметка диска."""
    p = Painter(1020, 620, (243, 243, 243), "Установка Windows", title_fg=(40, 40, 40),
                title_bg=(243, 243, 243))
    p.rect(0, 0, 1020, 30, fill=(243, 243, 243))
    p.text(12, 15, "Установка Windows", font=F(12), fill=(40, 40, 40), anchor="lm")
    p.text_center(1000, 15, "✕", font=F(12), fill=(40, 40, 40))
    p.text(60, 80, "Где вы хотите установить Windows?", font=F(19), fill=(30, 30, 30), anchor="lm")
    rows = [
        ["Диск 0 Незанятое пространство", "512,0 ГБ", "512,0 ГБ"],
        ["Диск 0 Раздел 1: Система", "500,0 МБ", "499,0 МБ"],
        ["Диск 0 Раздел 2: Основной", "255,5 ГБ", "120,3 ГБ"],
        ["Диск 0 Раздел 3: Данные", "255,5 ГБ", "255,5 ГБ"],
    ]
    p.rect(60, 130, 900, 210, fill=WHITE, outline=(170, 170, 170))
    p.rect(60, 130, 900, 34, fill=(230, 230, 230), outline=(170, 170, 170))
    for i, hname in enumerate(["Название", "Общий размер", "Свободно"]):
        p.text(72 + i * 300, 147, hname, font=F(11, True), fill=(40, 40, 40), anchor="lm")
    cy = 164
    for i, r in enumerate(rows):
        if i == 2:
            p.rect(61, cy, 898, 38, fill=(200, 222, 245))
        for j, cell in enumerate(r):
            p.text(72 + j * 300, cy + 19, cell, font=F(11), fill=(30, 30, 30), anchor="lm")
        cy += 38
    p.text(60, 356, "При установке Windows на новый диск будет создана таблица разделов GPT со\n"
                    "системными разделами. Разметку диска можно изменить вручную.", font=F(10),
           fill=(90, 90, 90))
    p.button(60, 420, 110, 32, "Создать", bg=(225, 225, 225), fg=(30, 30, 30), r=2)
    p.button(182, 420, 110, 32, "Применить", bg=(225, 225, 225), fg=(30, 30, 30), r=2)
    p.button(304, 420, 110, 32, "Удалить", bg=(225, 225, 225), fg=(30, 30, 30), r=2)
    p.button(760, 540, 110, 34, "Назад", bg=(225, 225, 225), fg=(30, 30, 30), r=2)
    p.button(882, 540, 110, 34, "Далее", bg=(0, 120, 215), fg=WHITE, r=2)
    p.save(OUT + "win31_setup.png")


def win32_soft():
    """Visual Studio Installer: среда выполнения и прикладное ПО."""
    p = Painter(1020, 620, WHITE, "Visual Studio Installer", title_fg=(40, 40, 40),
                title_bg=(245, 245, 245))
    p.rect(0, 0, 1020, 30, fill=(245, 245, 245))
    p.text(12, 15, "Visual Studio Installer — установка компонентов", font=F(12), fill=(40, 40, 40), anchor="lm")
    p.text_center(1000, 15, "✕", font=F(12), fill=(40, 40, 40))
    # левая панель
    p.rect(0, 30, 220, 590, fill=(240, 240, 245))
    p.rect(0, 70, 220, 36, fill=(225, 228, 240))
    p.text(24, 88, "Рабочие нагрузки", font=F(11, True), fill=(40, 40, 40), anchor="lm")
    p.text(24, 130, "Отдельные компоненты", font=F(11), fill=(80, 80, 80), anchor="lm")
    p.text(24, 162, "Языковые пакеты", font=F(11), fill=(80, 80, 80), anchor="lm")
    p.text(24, 194, "Место установки", font=F(11), fill=(80, 80, 80), anchor="lm")
    p.text(260, 52, "Установка для «Складского учёта» (C#, .NET Framework 4.8, MS SQL Server)",
           font=F(13, True), fill=(30, 30, 30), anchor="lm")
    items = [
        ("Разработка классических приложений .NET (C# / Windows Forms)", True),
        ("Среда выполнения .NET Framework 4.8 Developer Pack", True),
        ("SQL Server Express LocalDB (экземпляр базы данных)", True),
        ("SQL Server Management Studio (SSMS)", True),
        ("NuGet-пакеты ClosedXML и DocX (выгрузка Excel / Word)", True),
        ("Управление версиями Git", False),
        ("Средства анализа кода и модульного тестирования", False),
    ]
    y = 100
    for name, checked in items:
        p.rect(260, y, 22, 22, fill=WHITE, outline=(120, 120, 130))
        if checked:
            p.d.line([(263, y + 12), (268, y + 17)], fill=(0, 120, 215), width=3)
            p.d.line([(268, y + 17), (278, y + 5)], fill=(0, 120, 215), width=3)
        p.text(296, y + 11, name, font=F(11), fill=(30, 30, 30), anchor="lm")
        y += 42
    p.rect(260, 420, 720, 70, fill=(250, 250, 252), outline=(200, 200, 210))
    p.text(276, 440, "Объём на диске: 8,4 ГБ   •   Выбрано компонентов: 5", font=F(11), fill=(60, 60, 60), anchor="lm")
    p.text(276, 466, "Каталог установки: C:\\Program Files\\Microsoft Visual Studio\\2022", font=F(10), fill=(110, 110, 110), anchor="lm")
    p.button(760, 545, 100, 34, "Отмена", bg=(225, 225, 225), fg=(30, 30, 30), r=2)
    p.button(872, 545, 110, 34, "Установить", bg=(0, 120, 215), fg=WHITE, r=2)
    p.save(OUT + "win32_soft.png")


def win33_devman():
    """Диспетчер устройств: проверка драйверов."""
    p = Painter(1020, 620, WHITE, "Диспетчер устройств", title_fg=(40, 40, 40),
                title_bg=(245, 245, 245))
    p.rect(0, 0, 1020, 30, fill=(245, 245, 245))
    p.text(12, 15, "Диспетчер устройств", font=F(12), fill=(40, 40, 40), anchor="lm")
    p.text_center(1000, 15, "✕", font=F(12), fill=(40, 40, 40))
    p.rect(0, 30, 1020, 32, fill=(250, 250, 252))
    p.text(16, 46, "Файл   Действие   Вид   Справка", font=F(10), fill=(40, 40, 40), anchor="lm")
    rows = [
        ("▸", "Батареи", False),
        ("▸", "Видеоадаптеры", False),
        ("▸", "Звуковые, игровые и видеоустройства", False),
        ("▾", "Клавиатуры", True),
        ("", "    HID Keyboard Device — драйвер 10.0.19041.1", False),
        ("▸", "Компьютеры", False),
        ("▾", "Мониторы", True),
        ("", "    Универсальный монитор PnP — драйвер 10.0.19041.1", False),
        ("▾", "Мыши и иные указывающие устройства", True),
        ("", "    HID-compliant mouse — драйвер 10.0.19041.1", False),
        ("▾", "Обработчики системных плат", True),
        ("", "    Intel(R) Management Engine Interface — 22.4.0.0", False),
        ("▾", "Принтеры", True),
        ("", "    HP LaserJet M404dn — драйвер 5.0.1.0", False),
        ("", "    Xerox Phaser 3330 — драйвер 5.2.4.1", False),
        ("▾", "Сетевые адаптеры", True),
        ("", "    Intel(R) Ethernet Connection I219-LM — 12.19.1.2", False),
        ("", "    Realtek RTL8821CE 802.11ac — 2024.10.0.1", False),
        ("▸", "Системные устройства", False),
        ("▸", "Устройства HID", False),
    ]
    y = 76
    for arrow, name, _ in rows:
        if name.startswith("    "):
            p.text(72, y + 11, name.strip(), font=F(10), fill=(70, 70, 70), anchor="lm")
            p.rect(46, y + 6, 10, 10, fill=(120, 170, 120))
        else:
            p.text(28, y + 11, arrow, font=F(10), fill=(60, 60, 60), anchor="lm")
            p.text(48, y + 11, name, font=F(11), fill=(30, 30, 30), anchor="lm")
        y += 26
    p.save(OUT + "win33_devman.png")


if __name__ == "__main__":
    screen_login().save(OUT + "app_login.png")
    screen_main()
    screen_tmc()
    screen_sklad()
    screen_klad()
    screen_oper()
    screen_move()
    screen_stock()
    screen_inventory()
    screen_reports()
    screen_about()
    test_empty_field()
    test_duplicate()
    test_fk_delete()
    test_wrong_password()
    win31_setup()
    win32_soft()
    win33_devman()
    print("screens done")
