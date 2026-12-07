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
            else // ОСВ (ДВИЖЕНИЕ)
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
                    JOIN operacii o ON b.kod_operacii = o.kod_operacii
                    WHERE b.data_operacii <= @to
                    GROUP BY s.kod_sklada, s.nazvanie, t.kod_tmc, t.naimenovanie
                    ORDER BY s.nazvanie, t.naimenovanie";
            }

            try
            {
                _currentReport = Db.Query(sql,
                    new SqlParameter("@from", from),
                    new SqlParameter("@to", to));

                _reportFrom = from; _reportTo = dtpTo.Value.Date;
                dgvReport.DataSource = _currentReport;

                if (reportType == 0 || reportType == 1)
                    dgvReport.Columns["Дата операции"].DefaultCellStyle.Format = "dd.MM.yyyy";

                if (_currentReport.Rows.Count > 0)
                {
                    lblSummary.Text = $"Всего строк: {_currentReport.Rows.Count}";
                    if (reportType != 2) // Для прихода/расхода считаем общее кол-во
                    {
                        decimal total = 0;
                        foreach (DataRow row in _currentReport.Rows)
                            total += Convert.ToDecimal(row["Количество"]);
                        lblSummary.Text += $" | Общее кол-во: {total}";
                    }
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

        // --- ПЕЧАТЬ ---
        // --- ВЫВОД В WORD (Вместо печати) ---
        private void btnPrint_Click(object sender, EventArgs e)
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
                            string text = val is DateTime dt ? dt.ToShortDateString() : val?.ToString();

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
            Font fontTitle = new Font("Arial", 14, FontStyle.Bold);
            Font fontHeader = new Font("Arial", 10, FontStyle.Bold);
            Font fontBody = new Font("Arial", 10);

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
                    g.DrawString(val?.ToString(), fontBody, Brushes.Black, x, y);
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
                                cell.Style.Fill.BackgroundColor = XLColor.LightGray;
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
    }
}