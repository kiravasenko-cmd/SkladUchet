using System;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace SkladUchet.Data
{
    /// <summary>
    /// Выгрузка таблиц в CSV для передачи данных и резервного копирования.
    /// Разделитель «;» и UTF-8 с BOM — так файлы корректно открываются в Excel.
    /// </summary>
    public static class ExportService
    {
        public static string ToCsv(DataTable table)
        {
            var sb = new StringBuilder();
            var headers = new string[table.Columns.Count];
            for (int c = 0; c < table.Columns.Count; c++) headers[c] = table.Columns[c].ColumnName;
            sb.AppendLine(string.Join(";", headers.Select(Escape)));

            foreach (DataRow row in table.Rows)
            {
                var cells = new string[table.Columns.Count];
                for (int c = 0; c < table.Columns.Count; c++) cells[c] = Format(row[c]);
                sb.AppendLine(string.Join(";", cells.Select(Escape)));
            }
            return sb.ToString();
        }

        public static void SaveCsv(DataTable table, string path)
        {
            // UTF8Encoding(true) — с BOM, иначе русские буквы в Excel читаются неверно.
            File.WriteAllText(path, ToCsv(table), new UTF8Encoding(true));
        }

        private static string Format(object value)
        {
            if (value == null || value == DBNull.Value) return "";
            if (value is DateTime dt) return dt.ToString("dd.MM.yyyy");
            if (value is decimal dec) return dec.ToString(CultureInfo.InvariantCulture);
            if (value is double dbl) return dbl.ToString(CultureInfo.InvariantCulture);
            return value.ToString();
        }

        private static string Escape(string value)
        {
            if (string.IsNullOrEmpty(value)) return "";
            if (value.IndexOf(';') >= 0 || value.IndexOf('"') >= 0 || value.IndexOf('\n') >= 0 || value.IndexOf('\r') >= 0)
                return "\"" + value.Replace("\"", "\"\"") + "\"";
            return value;
        }
    }
}
