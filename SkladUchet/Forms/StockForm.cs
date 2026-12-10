using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using SkladUchet.Data;
using SkladUchet.Ui;

namespace SkladUchet.Forms
{
    /// <summary>
    /// Остатки по складам на выбранную дату с поиском и выгрузкой.
    /// </summary>
    public class StockForm : Form
    {
        private readonly DateTimePicker date = new DateTimePicker();
        private readonly TextBox search = new TextBox();
        private readonly DataGridView grid = new DataGridView();
        private readonly Label summary = new Label();

        public StockForm()
        {
            Text = "Остатки по складам";
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(920, 590); MinimumSize = new Size(720, 430);
            BackColor = Theme.Background; Font = Theme.BodyFont;

            var header = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 150, Padding = new Padding(12), BackColor = Theme.Primary, WrapContents = true };
            header.Controls.Add(new Label { Text = "Остатки на дату", ForeColor = Color.White, AutoSize = true, Padding = new Padding(0, 7, 5, 0) });
            date.Format = DateTimePickerFormat.Short; date.Width = 120; date.Value = DateTime.Today;
            header.Controls.Add(date);
            header.SetFlowBreak(date, true);

            header.Controls.Add(new Label { Text = "Поиск товара или склада", ForeColor = Color.White, AutoSize = true, Padding = new Padding(12, 7, 5, 0) });
            search.Width = 190; header.Controls.Add(search);

            var refresh = Theme.PrimaryButton("Показать");
            refresh.Click += (s, e) => LoadStock();
            header.Controls.Add(refresh);

            var export = Theme.SecondaryButton("Выгрузить в CSV");
            export.ForeColor = Theme.TextDark;
            export.Click += (s, e) => ExportCsv();
            header.Controls.Add(export);

            var hint = new Label
            {
                Text = "Учитываются движения до выбранной даты включительно. Нулевые остатки также показаны.",
                ForeColor = Color.FromArgb(230, 214, 214),
                AutoSize = true,
                Padding = new Padding(0, 8, 0, 0)
            };
            header.SetFlowBreak(export, true);
            header.Controls.Add(hint);

            Theme.StyleGrid(grid);
            grid.Dock = DockStyle.Fill;

            summary.Dock = DockStyle.Bottom; summary.Height = 30; summary.Padding = new Padding(12, 5, 0, 0);
            summary.ForeColor = Theme.TextDark;

            Controls.Add(grid); Controls.Add(summary); Controls.Add(header);
            Shown += (s, e) => LoadStock();
            search.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { LoadStock(); e.SuppressKeyPress = true; } };
            date.ValueChanged += (s, e) => LoadStock();
        }

        private void LoadStock()
        {
            try
            {
                const string sql = @"SELECT s.nazvanie AS [Склад], t.kod_tmc AS [Код ТМЦ], t.naimenovanie AS [ТМЦ],
                    SUM(CASE WHEN o.nazvanie=N'Приход' THEN b.kolichestvo WHEN o.nazvanie=N'Расход' THEN -b.kolichestvo ELSE 0 END) AS [Остаток]
                    FROM bazadvizheniya b JOIN sklad s ON s.kod_sklada=b.kod_sklada
                    JOIN tovary t ON t.kod_tmc=b.kod_tmc JOIN operacii o ON o.kod_operacii=b.kod_operacii
                    WHERE b.data_operacii<=@date AND (CHARINDEX(@search, t.naimenovanie)>0 OR CHARINDEX(@search, s.nazvanie)>0)
                    GROUP BY s.kod_sklada,s.nazvanie,t.kod_tmc,t.naimenovanie ORDER BY s.nazvanie,t.naimenovanie";

                grid.DataSource = Db.Query(sql, new SqlParameter("@date", date.Value.Date), new SqlParameter("@search", search.Text.Trim()));
                grid.Columns["Остаток"].DefaultCellStyle.Format = "N3";

                decimal total = 0;
                foreach (DataRow row in ((DataTable)grid.DataSource).Rows) total += Convert.ToDecimal(row["Остаток"]);
                summary.Text = $"Позиций: {grid.Rows.Count}   •   Суммарный остаток: {total:N3}   •   Только товары с движениями до выбранной даты";
            }
            catch (Exception ex)
            {
                grid.DataSource = null;
                summary.Text = "Остатки не загружены.";
                MessageBox.Show("Не удалось загрузить остатки: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ExportCsv()
        {
            if (grid.DataSource == null || grid.Rows.Count == 0)
            {
                MessageBox.Show("Нет данных для выгрузки.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var table = new DataTable();
            foreach (DataGridViewColumn column in grid.Columns)
            {
                if (!column.Visible) continue;
                table.Columns.Add(column.HeaderText);
            }

            foreach (DataGridViewRow row in grid.Rows)
            {
                var values = new object[table.Columns.Count];
                int i = 0;
                foreach (DataGridViewColumn column in grid.Columns)
                {
                    if (!column.Visible) continue;
                    values[i++] = row.Cells[column.Index].Value;
                }
                table.Rows.Add(values);
            }

            using (var sfd = new SaveFileDialog { Filter = "CSV Files|*.csv", FileName = "Остатки_" + date.Value.ToString("ddMMyyyy") })
            {
                if (sfd.ShowDialog() != DialogResult.OK) return;
                try
                {
                    ExportService.SaveCsv(table, sfd.FileName);
                    MessageBox.Show("Файл сохранён: " + sfd.FileName, "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка выгрузки: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
