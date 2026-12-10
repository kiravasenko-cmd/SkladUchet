using ClosedXML.Excel; // Потребуется установить через NuGet
using SkladUchet.Data;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using Xceed.Words.NET;


namespace SkladUchet.Forms
{
    public partial class ReportsForm : Form
    {
        private DataTable _currentReport;
        private string _currentReportTitle;
        private DateTime _reportFrom, _reportTo;

        public ReportsForm()
        {
            InitializeComponent();
            SkladUchet.Ui.Theme.StyleGrid(dgvReport);
            dtpFrom.Value = DateTime.Today.AddMonths(-1); // По умолчанию за последний месяц
            dtpTo.Value = DateTime.Today;
            LoadTmcCombo();
        }

        private void LoadTmcCombo()
        {
            try
            {
                cbTmc.DataSource = Db.Query("SELECT kod_tmc, naimenovanie FROM tovary ORDER BY naimenovanie");
                cbTmc.DisplayMember = "naimenovanie";
                cbTmc.ValueMember = "kod_tmc";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить справочник ТМЦ: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>Предварительный выбор типа отчёта (используется из главного меню).</summary>
        public void SelectReport(int reportType)
        {
            if (reportType < 0 || reportType >= cbReportType.Items.Count) return;
            cbReportType.SelectedIndex = reportType;
        }

        // Поле выбора ТМЦ показывается только для соответствующего отчёта.
        private void cbReportType_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool needTmc = cbReportType.SelectedIndex == 5;
            lblTmc.Visible = needTmc;
            cbTmc.Visible = needTmc;
        }

        // --- ФОРМИРОВАНИЕ ОТЧЕТА ---
        private void btnGenerate_Click(object sender, EventArgs e)
        {
            if (dtpFrom.Value.Date > dtpTo.Value.Date)
            {
                MessageBox.Show("Дата начала периода не может быть позже даты окончания.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string previousTitle = _currentReportTitle;
            string sql = "";
            DateTime from = dtpFrom.Value.Date;
            DateTime to = dtpTo.Value.Date; // data_operacii имеет тип DATE

            int reportType = cbReportType.SelectedIndex;

            // Базовый набор столбцов для всех отчетов
            string baseSelect = @"
                SELECT s.kod_sklada AS [Код склада], 
                       s.nazvanie AS [Название склада], 
                       t.kod_tmc AS [Код ТМЦ], 
                       t.naimenovanie AS [Наименование ТМЦ], 
                       k.fio AS [ФИО кладовщика], 
                       b.data_operacii AS [Дата операции], 
                       o.nazvanie AS [Вид операции],
                       b.kolichestvo AS [Количество]
                FROM bazadvizheniya b
                JOIN tovary t ON b.kod_tmc = t.kod_tmc
                JOIN sklad s ON b.kod_sklada = s.kod_sklada
                JOIN kladovshik k ON b.tab_marka = k.tab_marka
                JOIN operacii o ON b.kod_operacii = o.kod_operacii
            ";

            if (reportType == 0) // ПРИХОД
            {
                _currentReportTitle = "Отчет по приходу";
                sql = baseSelect + @"
                    WHERE o.nazvanie = N'Приход' 
                      AND b.data_operacii >= @from AND b.data_operacii <= @to
                    ORDER BY b.data_operacii, t.naimenovanie";
            }
            else if (reportType == 1) // РАСХОД
            {
                _currentReportTitle = "Отчет по расходу";
                sql = baseSelect + @"
                    WHERE o.nazvanie = N'Расход' 
                      AND b.data_operacii >= @from AND b.data_operacii <= @to
                    ORDER BY b.data_operacii, t.naimenovanie";
            }
            else if (reportType == 2) // ОСВ (ДВИЖЕНИЕ)
            {
                _currentReportTitle = "Оборотно-сальдовая ведомость (Движение)";
                // Входящий остаток включает историю до начала периода.
                sql = @"
                    SELECT s.kod_sklada AS [Код склада], s.nazvanie AS [Название склада],
                           t.kod_tmc AS [Код ТМЦ], t.naimenovanie AS [Наименование ТМЦ],
                           SUM(CASE WHEN b.data_operacii < @from THEN
                               CASE WHEN o.nazvanie=N'Приход' THEN b.kolichestvo WHEN o.nazvanie=N'Расход' THEN -b.kolichestvo ELSE 0 END ELSE 0 END) AS [Начальный остаток],
                           SUM(CASE WHEN b.data_operacii >= @from AND o.nazvanie=N'Приход' THEN b.kolichestvo ELSE 0 END) AS [Приход],
                           SUM(CASE WHEN b.data_operacii >= @from AND o.nazvanie=N'Расход' THEN b.kolichestvo ELSE 0 END) AS [Расход],
                           SUM(CASE WHEN o.nazvanie=N'Приход' THEN b.kolichestvo WHEN o.nazvanie=N'Расход' THEN -b.kolichestvo ELSE 0 END) AS [Конечный остаток]
                    FROM bazadvizheniya b
                    JOIN tovary t ON b.kod_tmc = t.kod_tmc
                    JOIN sklad s ON b.kod_sklada = s.kod_sklada
                    JOIN operacii o ON o.kod_operacii = b.kod_operacii
                    WHERE b.data_operacii <= @to
                    GROUP BY s.kod_sklada, s.nazvanie, t.kod_tmc, t.naimenovanie
                    ORDER BY s.nazvanie, t.naimenovanie";
            }
            else if (reportType == 3) // ОСТАТКИ НА ДАТУ
            {
                _currentReportTitle = "Остатки на дату по складам";
                sql = @"
                    SELECT s.kod_sklada AS [Код склада], s.nazvanie AS [Название склада],
                           t.kod_tmc AS [Код ТМЦ], t.naimenovanie AS [Наименование ТМЦ],
                           SUM(CASE WHEN o.nazvanie=N'Приход' THEN b.kolichestvo WHEN o.nazvanie=N'Расход' THEN -b.kolichestvo ELSE 0 END) AS [Остаток]
                    FROM bazadvizheniya b
                    JOIN tovary t ON b.kod_tmc = t.kod_tmc
                    JOIN sklad s ON b.kod_sklada = s.kod_sklada
                    JOIN operacii o ON o.kod_operacii = b.kod_operacii
                    WHERE b.data_operacii <= @to
                    GROUP BY s.kod_sklada, s.nazvanie, t.kod_tmc, t.naimenovanie
                    ORDER BY s.nazvanie, t.naimenovanie";
            }
            else if (reportType == 4) // ПО КЛАДОВЩИКАМ
            {
                _currentReportTitle = "Отчет по кладовщикам";
                sql = @"
                    SELECT k.tab_marka AS [Табельный номер],
                           k.fio AS [ФИО кладовщика],
                           SUM(CASE WHEN o.nazvanie=N'Приход' THEN b.kolichestvo ELSE 0 END) AS [Приход],
                           SUM(CASE WHEN o.nazvanie=N'Расход' THEN b.kolichestvo ELSE 0 END) AS [Расход],
                           COUNT(*) AS [Количество операций]
                    FROM bazadvizheniya b
                    JOIN kladovshik k ON b.tab_marka = k.tab_marka
                    JOIN operacii o ON o.kod_operacii = b.kod_operacii
                    WHERE b.data_operacii >= @from AND b.data_operacii <= @to
                    GROUP BY k.tab_marka, k.fio
                    ORDER BY [Количество операций] DESC";
            }
            else // ДВИЖЕНИЯ ПО ВЫБРАННОМУ ТМЦ
            {
                if (cbTmc.SelectedValue == null)
                {
                    MessageBox.Show("Выберите товар для отчёта.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                _currentReportTitle = "Движения по выбранному ТМЦ";
                sql = baseSelect + @"
                    WHERE b.kod_tmc = @tmc
                      AND b.data_operacii >= @from AND b.data_operacii <= @to
                    ORDER BY b.data_operacii";
            }

            try
            {
                _currentReport = Db.Query(sql,
                    new SqlParameter("@from", from),
                    new SqlParameter("@to", to),
                    new SqlParameter("@tmc", cbTmc.SelectedValue == null ? (object)DBNull.Value : cbTmc.SelectedValue));

                _reportFrom = from; _reportTo = dtpTo.Value.Date;
                dgvReport.DataSource = _currentReport;

                if (reportType == 0 || reportType == 1 || reportType == 5)
                    dgvReport.Columns["Дата операции"].DefaultCellStyle.Format = "dd.MM.yyyy";

                if (reportType == 3)
                    dgvReport.Columns["Остаток"].DefaultCellStyle.Format = "N3";
                if (reportType == 4)
                {
                    dgvReport.Columns["Приход"].DefaultCellStyle.Format = "N3";
                    dgvReport.Columns["Расход"].DefaultCellStyle.Format = "N3";
                }

                if (_currentReport.Rows.Count > 0)
                {
                    lblSummary.Text = $"Всего строк: {_currentReport.Rows.Count}";
                    decimal total = 0;
                    string totalLabel = "";
                    switch (reportType)
                    {
                        case 0:
                        case 1:
                        case 5:
                            total = SumColumn("Количество"); totalLabel = "Общее кол-во";
                            break;
                        case 2:
                            total = SumColumn("Приход"); totalLabel = "Приход за период";
                            break;
                        case 3:
                            total = SumColumn("Остаток"); totalLabel = "Суммарный остаток";
                            break;
                        case 4:
                            total = SumColumn("Приход") + SumColumn("Расход"); totalLabel = "Приход и расход";
                            break;
                    }
                    if (total != 0) lblSummary.Text += $" | {totalLabel}: {total:N3}";
                }
                else
                {
                    lblSummary.Text = "Нет данных за выбранный период.";
                }
            }
            catch (Exception ex)
            {
                _currentReportTitle = previousTitle;
                MessageBox.Show("Ошибка формирования отчета: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>Сумма значений одного столбца отчёта.</summary>
        private decimal SumColumn(string name)
        {
            if (!_currentReport.Columns.Contains(name)) return 0;
            decimal total = 0;
            foreach (DataRow row in _currentReport.Rows)
                if (row[name] != DBNull.Value) total += Convert.ToDecimal(row[name]);
            return total;
        }

        // --- ПЕЧАТЬ (предпросмотр) ---
        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (_currentReport == null || _currentReport.Rows.Count == 0)
            {
                MessageBox.Show("Сначала сформируйте отчет.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                using (var document = new PrintDocument())
                {
                    document.DocumentName = _currentReportTitle;
                    document.PrintPage += PrintDocument_PrintPage;
                    using (var preview = new PrintPreviewDialog { Document = document, Width = 1000, Height = 700 })
                    {
                        preview.ShowDialog(this);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка печати: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // --- ВЫВОД В WORD ---
        private void btnWord_Click(object sender, EventArgs e)
        {
            if (_currentReport == null || _currentReport.Rows.Count == 0)
            {
                MessageBox.Show("Сначала сформируйте отчет.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Создаем временный файл Word
            string tempPath = System.IO.Path.Combine(System.IO.Path.GetTempPath(), $"{_currentReportTitle}_{DateTime.Now:ddMMyyyy_HHmmss}.docx");

            try
            {
                using (var document = DocX.Create(tempPath))
                {
                    // 1. Заголовок
                    var titleParagraph = document.InsertParagraph(_currentReportTitle);
                    titleParagraph.Font("Arial").FontSize(16).Bold().Alignment = Xceed.Document.NET.Alignment.center;

                    var dateParagraph = document.InsertParagraph($"Период: с {_reportFrom.ToShortDateString()} по {_reportTo.ToShortDateString()}");
                    dateParagraph.Font("Arial").FontSize(12).Alignment = Xceed.Document.NET.Alignment.center;
                    document.InsertParagraph(); // Пустая строка

                    // 2. Создаем таблицу
                    int rowCount = _currentReport.Rows.Count + 1; // +1 для заголовка
                    int colCount = _currentReport.Columns.Count;
                    var table = document.AddTable(rowCount, colCount);

                    table.Alignment = Xceed.Document.NET.Alignment.center;
                    table.Design = Xceed.Document.NET.TableDesign.TableGrid; // Сетка

                    // 3. Заполняем шапку таблицы
                    for (int c = 0; c < colCount; c++)
                    {
                        var cell = table.Rows[0].Cells[c];
                        cell.Paragraphs[0].Append(_currentReport.Columns[c].ColumnName).Font("Arial").FontSize(10).Bold();
                        cell.Paragraphs[0].Alignment = Xceed.Document.NET.Alignment.center;
                    }

                    // 4. Заполняем данные
                    for (int r = 0; r < _currentReport.Rows.Count; r++)
                    {
                        for (int c = 0; c < colCount; c++)
                        {
                            var val = _currentReport.Rows[r][c];
                            string text = val is DateTime dt ? dt.ToShortDateString() : (val?.ToString() ?? "");

                            var cell = table.Rows[r + 1].Cells[c];
                            cell.Paragraphs[0].Append(text).Font("Arial").FontSize(10);
                        }
                    }

                    // 5. Автоподбор ширины (чтобы всё влезло на лист А4)
                    table.AutoFit = Xceed.Document.NET.AutoFit.Window;

                    document.InsertTable(table);
                    document.Save();
                }

                // Открываем созданный файл Word (программа по умолчанию, например Word)
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(tempPath) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка генерации документа Word: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PrintDocument_PrintPage(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            var fontTitle = new Font("Arial", 14, FontStyle.Bold);
            var fontHeader = new Font("Arial", 10, FontStyle.Bold);
            var fontBody = new Font("Arial", 10);

            int y = 50;
            // Заголовок
            g.DrawString(_currentReportTitle, fontTitle, Brushes.Black, 50, y);
            y += 30;
            g.DrawString($"Период: с {_reportFrom.ToShortDateString()} по {_reportTo.ToShortDateString()}", fontBody, Brushes.Black, 50, y);
            y += 30;

            // Шапка таблицы
            int x = 50;
            int colWidth = 150;
            foreach (DataColumn col in _currentReport.Columns)
            {
                g.DrawString(col.ColumnName, fontHeader, Brushes.Black, x, y);
                x += colWidth;
            }
            y += 25;
            g.DrawLine(Pens.Black, 50, y, x, y); // Линия под шапкой
            y += 10;

            // Данные
            foreach (DataRow row in _currentReport.Rows)
            {
                x = 50;
                foreach (var val in row.ItemArray)
                {
                    g.DrawString(val?.ToString() ?? "", fontBody, Brushes.Black, x, y);
                    x += colWidth;
                }
                y += 25;

                // Перенос на новую страницу
                if (y > e.MarginBounds.Bottom)
                {
                    e.HasMorePages = true;
                    return;
                }
            }
            e.HasMorePages = false;
        }

        // --- ЭКСПОРТ В EXCEL ---
        private void btnExport_Click(object sender, EventArgs e)
        {
            if (_currentReport == null || _currentReport.Rows.Count == 0)
            {
                MessageBox.Show("Сначала сформируйте отчет.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog() { Filter = "Excel Files|*.xlsx", FileName = _currentReportTitle })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (var workbook = new XLWorkbook())
                        {
                            var worksheet = workbook.Worksheets.Add("Отчет");

                            // Заголовок
                            worksheet.Cell(1, 1).Value = _currentReportTitle;
                            worksheet.Cell(1, 1).Style.Font.Bold = true;
                            worksheet.Cell(1, 1).Style.Font.FontSize = 14;

                            worksheet.Cell(2, 1).Value = $"Период: {_reportFrom.ToShortDateString()} - {_reportTo.ToShortDateString()}";

                            // Заголовки таблицы
                            for (int i = 0; i < _currentReport.Columns.Count; i++)
                            {
                                var cell = worksheet.Cell(4, i + 1);
                                cell.Value = _currentReport.Columns[i].ColumnName;
                                cell.Style.Font.Bold = true;
                                cell.Style.Fill.BackgroundColor = XLColor.FromArgb(239, 227, 227);
                                cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                            }

                            // Данные
                            for (int r = 0; r < _currentReport.Rows.Count; r++)
                            {
                                for (int c = 0; c < _currentReport.Columns.Count; c++)
                                {
                                    var cell = worksheet.Cell(r + 5, c + 1);
                                    cell.Value = _currentReport.Rows[r][c].ToString();
                                    cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                                }
                            }

                            worksheet.Columns().AdjustToContents();
                            workbook.SaveAs(sfd.FileName);
                        }
                        MessageBox.Show("Отчет успешно выгружен в Excel!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка экспорта: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        // --- ЭКСПОРТ В CSV ---
        private void btnCsv_Click(object sender, EventArgs e)
        {
            if (_currentReport == null || _currentReport.Rows.Count == 0)
            {
                MessageBox.Show("Сначала сформируйте отчет.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog() { Filter = "CSV Files|*.csv", FileName = _currentReportTitle })
            {
                if (sfd.ShowDialog() != DialogResult.OK) return;
                try
                {
                    ExportService.SaveCsv(_currentReport, sfd.FileName);
                    MessageBox.Show("Отчет выгружен в файл:\n" + sfd.FileName, "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка экспорта: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
