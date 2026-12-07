using System;
using System.Data;
using System.Data.SqlClient;

namespace SkladUchet.Data
{
    // Все изменения движений из журнала сериализуются; проверяется остаток
    // на конец каждой даты, начиная с даты изменённой записи.
    public static class StockService
    {
        private const string LockMovements = "SELECT COUNT_BIG(*) FROM bazadvizheniya WITH (TABLOCKX, HOLDLOCK)";

        private static void CheckBalance(SqlConnection cn, SqlTransaction tx, int tmc, int sklad, DateTime changedDate, string errorMessage = null)
        {
            const string sql = @"
                WITH daily AS (
                    SELECT b.data_operacii,
                           SUM(CASE WHEN o.nazvanie = N'Приход' THEN b.kolichestvo
                                    WHEN o.nazvanie = N'Расход' THEN -b.kolichestvo ELSE 0 END) AS delta
                    FROM bazadvizheniya b JOIN operacii o ON o.kod_operacii = b.kod_operacii
                    WHERE b.kod_tmc = @t AND b.kod_sklada = @s
                    GROUP BY b.data_operacii
                ), balances AS (
                    SELECT data_operacii, SUM(delta) OVER (ORDER BY data_operacii ROWS UNBOUNDED PRECEDING) AS balance
                    FROM daily
                )
                SELECT TOP 1 data_operacii FROM balances
                WHERE data_operacii >= @d AND balance < 0 ORDER BY data_operacii";
            using (var cmd = new SqlCommand(sql, cn, tx))
            {
                cmd.Parameters.AddWithValue("@t", tmc);
                cmd.Parameters.AddWithValue("@s", sklad);
                cmd.Parameters.AddWithValue("@d", changedDate.Date);
                var date = cmd.ExecuteScalar();
                if (date != null && date != DBNull.Value)
                {
                    string day = ((DateTime)date).ToString("dd.MM.yyyy");
                    if (!string.IsNullOrEmpty(errorMessage))
                        throw new InvalidOperationException(errorMessage + " (" + day + ").");
                    throw new InvalidOperationException("Недостаточно товара: остаток станет отрицательным на " +
                        day + ". Проверьте движения по этому товару и складу.");
                }
            }
        }

        public static void Add(int tmc, int sklad, string keeper, int operation, DateTime date, decimal quantity)
        {
            using (var cn = Db.Open())
            using (var tx = cn.BeginTransaction(IsolationLevel.Serializable))
            {
                using (var cmd = new SqlCommand(LockMovements, cn, tx)) cmd.ExecuteScalar();
                string name;
                using (var cmd = new SqlCommand("SELECT nazvanie FROM operacii WHERE kod_operacii=@o", cn, tx))
                {
                    cmd.Parameters.AddWithValue("@o", operation);
                    name = Convert.ToString(cmd.ExecuteScalar());
                }
                if (name != "Приход" && name != "Расход")
                    throw new InvalidOperationException("Для движения выберите операцию «Приход» или «Расход».");
                using (var cmd = new SqlCommand(@"INSERT INTO bazadvizheniya
                    (kod_tmc,kod_sklada,tab_marka,kod_operacii,data_operacii,kolichestvo)
                    VALUES (@t,@s,@k,@o,@d,@q)", cn, tx))
                {
                    cmd.Parameters.AddWithValue("@t", tmc); cmd.Parameters.AddWithValue("@s", sklad);
                    cmd.Parameters.AddWithValue("@k", keeper); cmd.Parameters.AddWithValue("@o", operation);
                    cmd.Parameters.AddWithValue("@d", date.Date);
                    var p = cmd.Parameters.Add("@q", SqlDbType.Decimal); p.Precision = 18; p.Scale = 3; p.Value = quantity;
                    cmd.ExecuteNonQuery();
                }
                if (name == "Расход") CheckBalance(cn, tx, tmc, sklad, date);
                tx.Commit();
            }
        }

        /// <summary>
        /// Корректировка по результатам инвентаризации. Расход списывает недостачу,
        /// приход зачисляет излишки. Проверяется, что после корректировки остаток
        /// не уходит в минус в последующие дни.
        /// </summary>
        public static void ApplyInventoryCorrection(int tmc, int sklad, string keeper, int operation, DateTime date, decimal quantity)
        {
            using (var cn = Db.Open())
            using (var tx = cn.BeginTransaction(IsolationLevel.Serializable))
            {
                using (var cmd = new SqlCommand(LockMovements, cn, tx)) cmd.ExecuteScalar();
                string name;
                using (var cmd = new SqlCommand("SELECT nazvanie FROM operacii WHERE kod_operacii=@o", cn, tx))
                {
                    cmd.Parameters.AddWithValue("@o", operation);
                    name = Convert.ToString(cmd.ExecuteScalar());
                }
                if (name != "Приход" && name != "Расход")
                    throw new InvalidOperationException("Корректировка возможна только операциями «Приход» или «Расход».");
                using (var cmd = new SqlCommand(@"INSERT INTO bazadvizheniya
                    (kod_tmc,kod_sklada,tab_marka,kod_operacii,data_operacii,kolichestvo)
                    VALUES (@t,@s,@k,@o,@d,@q)", cn, tx))
                {
                    cmd.Parameters.AddWithValue("@t", tmc); cmd.Parameters.AddWithValue("@s", sklad);
                    cmd.Parameters.AddWithValue("@k", keeper); cmd.Parameters.AddWithValue("@o", operation);
                    cmd.Parameters.AddWithValue("@d", date.Date);
                    var p = cmd.Parameters.Add("@q", SqlDbType.Decimal); p.Precision = 18; p.Scale = 3; p.Value = quantity;
                    cmd.ExecuteNonQuery();
                }
                if (name == "Расход")
                    CheckBalance(cn, tx, tmc, sklad, date,
                        "После списания недостачи остаток станет отрицательным: более поздние движения расходовали отсутствующий товар. Сначала скорректируйте их");
                tx.Commit();
            }
        }

        public static void RenameOperation(int id, string name)
        {
            using (var cn = Db.Open())
            using (var tx = cn.BeginTransaction(IsolationLevel.Serializable))
            {
                using (var cmd = new SqlCommand(LockMovements, cn, tx)) cmd.ExecuteScalar();
                using (var cmd = new SqlCommand("SELECT COUNT(*) FROM bazadvizheniya WHERE kod_operacii=@id", cn, tx))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    if (Convert.ToInt32(cmd.ExecuteScalar()) > 0)
                        throw new InvalidOperationException("Нельзя переименовать операцию, которая используется в движениях: это изменит расчёт остатков.");
                }
                using (var cmd = new SqlCommand("SELECT COUNT(*) FROM operacii WITH (UPDLOCK, HOLDLOCK) WHERE LOWER(nazvanie)=LOWER(@name) AND kod_operacii<>@id", cn, tx))
                {
                    cmd.Parameters.AddWithValue("@id", id); cmd.Parameters.AddWithValue("@name", name);
                    if (Convert.ToInt32(cmd.ExecuteScalar()) > 0) throw new InvalidOperationException("Операция с таким названием уже существует.");
                }
                using (var cmd = new SqlCommand("UPDATE operacii SET nazvanie=@name WHERE kod_operacii=@id", cn, tx))
                { cmd.Parameters.AddWithValue("@id", id); cmd.Parameters.AddWithValue("@name", name); cmd.ExecuteNonQuery(); }
                tx.Commit();
            }
        }

        public static void Delete(int id)
        {
            using (var cn = Db.Open())
            using (var tx = cn.BeginTransaction(IsolationLevel.Serializable))
            {
                using (var cmd = new SqlCommand(LockMovements, cn, tx)) cmd.ExecuteScalar();
                int tmc, sklad; DateTime date; string name;
                using (var cmd = new SqlCommand(@"SELECT b.kod_tmc,b.kod_sklada,b.data_operacii,o.nazvanie
                    FROM bazadvizheniya b JOIN operacii o ON o.kod_operacii=b.kod_operacii WHERE b.id=@id", cn, tx))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    using (var r = cmd.ExecuteReader())
                    {
                        if (!r.Read()) throw new InvalidOperationException("Запись уже удалена. Обновите журнал.");
                        tmc = r.GetInt32(0); sklad = r.GetInt32(1); date = r.GetDateTime(2); name = r.GetString(3);
                    }
                }
                using (var cmd = new SqlCommand("DELETE FROM bazadvizheniya WHERE id=@id", cn, tx))
                { cmd.Parameters.AddWithValue("@id", id); cmd.ExecuteNonQuery(); }
                if (name == "Приход") CheckBalance(cn, tx, tmc, sklad, date);
                tx.Commit();
            }
        }
    }
}
