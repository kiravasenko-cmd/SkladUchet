using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using ClosedXML.Excel;
using SkladUchet.Data;
using SkladUchet.Ui;

namespace SkladUchet.Forms
{
    /// <summary>
    /// Сверка фактических остатков с учётными: показывает системный остаток,
    /// позволяет ввести фактическое количество и зарегистрировать корректировки
    /// приходом или расходом от даты сверки.
    /// </summary>
    public class InventoryForm : Form
    {
        private readonly ComboBox cbSklad = new ComboBox();
        private readonly ComboBox cbKlad = new ComboBox();
        private readonly DateTimePicker dtDate = new DateTimePicker();
        private readonly TextBox txtSearch = new TextBox();
        private readonly DataGridView grid = new DataGridView();
        private readonly Label summary = new Label();
        private readonly Label legend = new Label();

        private DataTable _data;
        private int _skladId;
        private int _prihodCode;
        private int _rashodCode;

        public InventoryForm()
        {
            Text = "Инвентаризация (сверка остатков)";
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(940, 620); MinimumSize = new Size(760, 460);
            BackColor = Theme.Background; Font = Theme.BodyFont;

            var header = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 150, Padding = new Padding(12), BackColor = Theme.Primary, WrapContents = true };
            header.Controls.Add(MakeLabel("Склад:"));
            cbSklad.DropDownStyle = ComboBoxStyle.DropDownList; cbSklad.Width = 200;
            header.Controls.Add(cbSklad);
            header.SetFlowBreak(cbSklad, true);

            header.Controls.Add(MakeLabel("Дата сверки:"));
            dtDate.Format = DateTimePickerFormat.Short; dtDate.Value = DateTime.Today; dtDate.Width = 110;
            header.Controls.Add(dtDate);

            header.Controls.Add(MakeLabel("Кладовщик:"));
            cbKlad.DropDownStyle = ComboBoxStyle.DropDownList; cbKlad.Width = 200;
            header.Controls.Add(cbKlad);

            header.Controls.Add(MakeLabel("Поиск товара:"));
            txtSearch.Width = 160;
            header.Controls.Add(txtSearch);
            header.SetFlowBreak(txtSearch, true);

            var load = Theme.PrimaryButton("Показать остатки");
            load.Click += (s, e) => LoadStock();
            header.Controls.Add(load);

            var apply = Theme.SecondaryButton("Оформить корректировки");
            apply.ForeColor = Theme.TextDark;
            apply.Click += (s, e) => ApplyAdjustments();
            if (!Session.CanRegisterMovement)
            {
                apply.Enabled = false;
                apply.Text = "Недоступно";
            }
            header.Controls.Add(apply);

            var export = Theme.SecondaryButton("Выгрузить в Excel");
            export.ForeColor = Theme.TextDark;
            export.Click += (s, e) => ExportExcel();
            header.Controls.Add(export);

            legend.Text = "Введите фактическое количество в колонке «Фактически». Оформить корректировки можно только по заполненным строкам.";
            legend.ForeColor = Color.FromArgb(230, 214, 214); legend.AutoSize = true; legend.Padding = new Padding(0, 8, 0, 0);
            header.SetFlowBreak(export, true);
            header.Controls.Add(legend);

            Theme.StyleGrid(grid);
            grid.Dock = DockStyle.Fill;
            grid.ReadOnly = false;
            grid.DataError += (s, e) => e.ThrowException = false;

            summary.Dock = DockStyle.Bottom; summary.Height = 30; summary.Padding = new Padding(12, 5, 0, 0);
            summary.ForeColor = Theme.TextDark;

            Controls.Add(grid); Controls.Add(summary); Controls.Add(header);

            Shown += (s, e) => LoadReferenceData();
            txtSearch.TextChanged += (s, e) => ApplySearch();
        }

        private static Label MakeLabel(string text)
        {
            return new Label { Text = text, ForeColor = Color.White, AutoSize = true, Padding = new Padding(0, 7, 5, 0) };
        }

        private void LoadReferenceData()
        {
            try
            {
                cbSklad.DataSource = Db.Query("SELECT kod_sklada, nazvanie FROM sklad ORDER BY nazvanie");
                cbSklad.DisplayMember = "nazvanie"; cbSklad.ValueMember = "kod_sklada";

                cbKlad.DataSource = Db.Query("SELECT tab_marka, fio FROM kladovshik ORDER BY fio");
                cbKlad.DisplayMember = "fio"; cbKlad.ValueMember = "tab_marka";

                var ops = Db.Query("SELECT kod_operacii, nazvanie FROM operacii WHERE nazvanie IN (N'Приход', N'Расход')");
                foreach (DataRow row in ops.Rows)
                {
                    if ((string)row["nazvanie"] == "Приход") _prihodCode = Convert.ToInt32(row["kod_operacii"]);
                    if ((string)row["nazvanie"] == "Расход") _rashodCode = Convert.ToInt32(row["kod_operacii"]);
                }
                if (_prihodCode == 0 || _rashodCode == 0)
                    throw new InvalidOperationException("В справочнике операций должны быть «Приход» и «Расход».");

                LoadStock();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить справочники: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadStock()
        {
            if (cbSklad.SelectedValue == null) return;
            _skladId = Convert.ToInt32(cbSklad.SelectedValue);

            try
            {
                const string sql = @"
                    SELECT t.kod_tmc AS [Код],
                           t.naimenovanie AS [ТМЦ],
                           ISNULL((SELECT SUM(CASE WHEN o.nazvanie = N'Приход' THEN b.kolichestvo
                                                 WHEN o.nazvanie = N'Расход' THEN -b.kolichestvo ELSE 0 END)
                                   FROM bazadvizheniya b JOIN operacii o ON o.kod_operacii = b.kod_operacii
                                  WHERE b.kod_tmc = t.kod_tmc AND b.kod_sklada = @sklad AND b.data_operacii <= @date), 0) AS [Системный остаток]
                    FROM tovary t
                    ORDER BY t.naimenovanie";

                _data = Db.Query(sql, new SqlParameter("@sklad", _skladId), new SqlParameter("@date", dtDate.Value.Date));

                // Колонки ввода и отклонения добавляются на стороне клиента.
                var fakt = _data.Columns.Add("Фактически", typeof(decimal));
                fakt.AllowDBNull = true;
                fakt.DefaultValue = DBNull.Value;

                var diff = _data.Columns.Add("Отклонение", typeof(decimal));
                diff.AllowDBNull = true;
                diff.DefaultValue = DBNull.Value;

                grid.DataSource = _data;

                grid.Columns["Код"].ReadOnly = true;
                grid.Columns["ТМЦ"].ReadOnly = true;
                grid.Columns["Системный остаток"].ReadOnly = true;
                grid.Columns["Отклонение"].ReadOnly = true;
                grid.Columns["Фактически"].ReadOnly = false;
                grid.Columns["Системный остаток"].DefaultCellStyle.Format = "N3";
                grid.Columns["Фактически"].DefaultCellStyle.Format = "N3";
                grid.Columns["Отклонение"].DefaultCellStyle.Format = "N3";
                grid.Columns["Код"].FillWeight = 12;
                grid.Columns["ТМЦ"].FillWeight = 48;
                grid.Columns["Системный остаток"].FillWeight = 20;
                grid.Columns["Фактически"].FillWeight = 20;
                grid.Columns["Отклонение"].FillWeight = 20;

                grid.CellValueChanged -= Grid_CellValueChanged;
                grid.CellValueChanged += Grid_CellValueChanged;

                ApplySearch();
            }
            catch (Exception ex)
            {
                grid.DataSource = null;
                summary.Text = "Остатки не загружены.";
                MessageBox.Show("Не удалось загрузить остатки: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Grid_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (!grid.Columns[e.ColumnIndex].Name.Equals("Фактически")) return;

            var row = grid.Rows[e.RowIndex];
            decimal system = ToDecimal(row.Cells["Системный остаток"].Value);
            var raw = row.Cells["Фактически"].Value;
            bool filled = raw != null && raw != DBNull.Value;
            decimal diffValue = filled ? ToDecimal(raw) - system : 0m;

            row.Cells["Отклонение"].Value = filled ? (object)diffValue : DBNull.Value;
            row.Cells["Отклонение"].Style.ForeColor = !filled ? Theme.TextDark
                : (diffValue < 0 ? Theme.Danger : (diffValue > 0 ? Theme.Success : Theme.TextDark));

            UpdateSummary();
        }

        private static decimal ToDecimal(object value)
        {
            if (value == null || value == DBNull.Value) return 0m;
            if (value is decimal d) return d;
            decimal parsed;
            return decimal.TryParse(value.ToString().Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out parsed) ? parsed : 0m;
        }

        private void ApplySearch()
        {
            if (_data == null) return;
            var query = txtSearch.Text.Trim();
            foreach (DataGridViewRow row in grid.Rows)
            {
                string name = row.Cells["ТМЦ"].Value?.ToString() ?? "";
                row.Visible = query.Length == 0 || name.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0;
            }
            UpdateSummary();
        }

        private void UpdateSummary()
        {
            int visible = 0, filled = 0;
            decimal diff = 0;
            foreach (DataGridViewRow row in grid.Rows)
            {
                if (!row.Visible) continue;
                visible++;
                var value = row.Cells["Фактически"].Value;
                if (value == null || value == DBNull.Value) continue;
                filled++;
                diff += ToDecimal(row.Cells["Отклонение"].Value);
            }
            summary.Text = $"Позиций: {visible}   •   Сверено: {filled}   •   Отклонение: {diff.ToString("N3")}";
        }

        private void ApplyAdjustments()
        {
            if (!Session.CanRegisterMovement)
            {
                MessageBox.Show("Оформление корректировок доступно администратору и кладовщику.", "Недостаточно прав", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cbSklad.SelectedValue == null || cbKlad.SelectedValue == null)
            {
                MessageBox.Show("Выберите склад и кладовщика.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            grid.EndEdit(); // фиксируем последнее введённое значение

            var lines = new System.Collections.Generic.List<Tuple<int, decimal, decimal>>();
            foreach (DataGridViewRow row in grid.Rows)
            {
                var value = row.Cells["Фактически"].Value;
                if (value == null || value == DBNull.Value || string.IsNullOrWhiteSpace(value.ToString())) continue;
                int code = Convert.ToInt32(row.Cells["Код"].Value);
                decimal system = ToDecimal(row.Cells["Системный остаток"].Value);
                decimal actual = ToDecimal(value);
                if (decimal.Round(actual - system, 3) == 0) continue;
                lines.Add(Tuple.Create(code, system, actual));
            }

            if (lines.Count == 0)
            {
                MessageBox.Show("Нет расхождений: заполните колонку «Фактически» там, где количество отличается от учётного.",
                    "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show($"Оформить корректировки по {lines.Count} позициям от {dtDate.Value.ToShortDateString()}?",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            string keeper = Convert.ToString(cbKlad.SelectedValue);
            int done = 0;
            var errors = new System.Text.StringBuilder();

            foreach (var line in lines)
            {
                decimal delta = line.Item3 - line.Item2;
                decimal quantity = Math.Abs(delta);
                int operation = delta > 0 ? _prihodCode : _rashodCode;
                try
                {
                    StockService.ApplyInventoryCorrection(line.Item1, _skladId, keeper, operation, dtDate.Value.Date, quantity);
                    done++;
                }
                catch (Exception ex)
                {
                    errors.AppendLine($"Код {line.Item1}: {ex.Message}");
                }
            }

            LoadStock();

            if (done > 0 && errors.Length == 0)
                MessageBox.Show($"Оформлено корректировок: {done}.", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else if (errors.Length > 0)
                MessageBox.Show($"Оформлено корректировок: {done}.\n\nНе удалось оформить:\n{errors}",
                    "Готово с ошибками", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            else
                MessageBox.Show("Не удалось оформить корректировки:\n" + errors, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void ExportExcel()
        {
            if (_data == null || _data.Rows.Count == 0)
            {
                MessageBox.Show("Сначала загрузите остатки.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var sfd = new SaveFileDialog { Filter = "Excel Files|*.xlsx", FileName = "Инвентаризация_" + DateTime.Now.ToString("ddMMyyyy") })
            {
                if (sfd.ShowDialog() != DialogResult.OK) return;
                try
                {
                    using (var workbook = new XLWorkbook())
                    {
                        var ws = workbook.Worksheets.Add("Сверка");
                        ws.Cell(1, 1).Value = "Инвентаризация: " + cbSklad.Text;
                        ws.Cell(1, 1).Style.Font.Bold = true; ws.Cell(1, 1).Style.Font.FontSize = 14;
                        ws.Cell(2, 1).Value = "Дата сверки: " + dtDate.Value.ToShortDateString();
                        ws.Cell(3, 1).Value = "Кладовщик: " + cbKlad.Text;

                        for (int c = 0; c < _data.Columns.Count; c++)
                        {
                            var cell = ws.Cell(5, c + 1);
                            cell.Value = _data.Columns[c].ColumnName;
                            cell.Style.Font.Bold = true;
                            cell.Style.Fill.BackgroundColor = XLColor.FromArgb(239, 227, 227);
                            cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                        }

                        for (int r = 0; r < _data.Rows.Count; r++)
                            for (int c = 0; c < _data.Columns.Count; c++)
                            {
                                var cell = ws.Cell(r + 6, c + 1);
                                cell.Value = _data.Rows[r][c].ToString();
                                if (_data.Columns[c].ColumnName == "Фактически" || _data.Columns[c].ColumnName == "Отклонение")
                                    cell.Style.NumberFormat.Format = "0.000";
                                cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                            }

                        ws.Columns().AdjustToContents();
                        workbook.SaveAs(sfd.FileName);
                    }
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
