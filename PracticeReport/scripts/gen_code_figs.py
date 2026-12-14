#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Фрагменты кода с подсветкой синтаксиса: Рис. 4.4–4.6 (Pygments + Pillow)."""
from pygments import highlight
from pygments.lexers import SqlLexer, CSharpLexer
from pygments.formatters import ImageFormatter

OUT = "/home/user/SkladUchet/PracticeReport/images/"

def make_fmt():
    # ВАЖНО: для каждого фрагмента — свежий форматтер, иначе ImageFormatter
    # сохраняет состояние между вызовами и дорисовывает код поверх предыдущего.
    return ImageFormatter(
        font_name="/usr/share/fonts/truetype/dejavu/DejaVuSansMono.ttf",
        font_size=19,
        style="default",
        line_numbers=False,
        image_pad=14,
        line_pad=4,
    )

# Рисунок 4.4 — SELECT с JOIN (MovementForm.cs, метод LoadData)
SQL_SELECT = """\
SELECT b.id AS [ID], b.data_operacii AS [Дата], t.naimenovanie AS [ТМЦ],
       s.nazvanie AS [Склад], k.fio AS [Кладовщик], o.nazvanie AS [Операция],
       b.kolichestvo AS [Кол-во]
FROM bazadvizheniya b
JOIN tovary t ON b.kod_tmc = t.kod_tmc
JOIN sklad s ON b.kod_sklada = s.kod_sklada
JOIN kladovshik k ON b.tab_marka = k.tab_marka
JOIN operacii o ON b.kod_operacii = o.kod_operacii
ORDER BY b.data_operacii DESC, b.id DESC"""

# Рисунок 4.5 — параметризованный INSERT (StockService.cs, метод Add)
CS_INSERT = """\
using (var cmd = new SqlCommand(@"INSERT INTO bazadvizheniya
    (kod_tmc,kod_sklada,tab_marka,kod_operacii,data_operacii,kolichestvo)
    VALUES (@t,@s,@k,@o,@d,@q)", cn, tx))
{
    cmd.Parameters.AddWithValue("@t", tmc);
    cmd.Parameters.AddWithValue("@s", sklad);
    cmd.Parameters.AddWithValue("@k", keeper);
    cmd.Parameters.AddWithValue("@o", operation);
    cmd.Parameters.AddWithValue("@d", date.Date);
    var p = cmd.Parameters.Add("@q", SqlDbType.Decimal);
    p.Precision = 18; p.Scale = 3; p.Value = quantity;
    cmd.ExecuteNonQuery();
}"""

# Рисунок 4.6 — транзакция и UPDATE (StockService.cs, метод RenameOperation)
CS_UPDATE = """\
using (var cn = Db.Open())
using (var tx = cn.BeginTransaction(IsolationLevel.Serializable))
{
    using (var cmd = new SqlCommand(LockMovements, cn, tx)) cmd.ExecuteScalar();
    using (var cmd = new SqlCommand("SELECT COUNT(*) FROM operacii WITH " +
        "(UPDLOCK, HOLDLOCK) WHERE LOWER(nazvanie)=LOWER(@name) " +
        "AND kod_operacii<>@id", cn, tx))
    {
        cmd.Parameters.AddWithValue("@id", id);
        cmd.Parameters.AddWithValue("@name", name);
        if (Convert.ToInt32(cmd.ExecuteScalar()) > 0)
            throw new InvalidOperationException(
                "Операция с таким названием уже существует.");
    }
    using (var cmd = new SqlCommand(
        "UPDATE operacii SET nazvanie=@name WHERE kod_operacii=@id", cn, tx))
    {
        cmd.Parameters.AddWithValue("@id", id);
        cmd.Parameters.AddWithValue("@name", name);
        cmd.ExecuteNonQuery();
    }
    tx.Commit();
}"""

open(OUT + "fig44_select.png", "wb").write(highlight(SQL_SELECT, SqlLexer(), make_fmt()))
open(OUT + "fig45_insert.png", "wb").write(highlight(CS_INSERT, CSharpLexer(), make_fmt()))
open(OUT + "fig46_update.png", "wb").write(highlight(CS_UPDATE, CSharpLexer(), make_fmt()))
print("code figures done")
