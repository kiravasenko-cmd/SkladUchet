using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using SkladUchet.Data;
using SkladUchet.Ui;

namespace SkladUchet.Forms
{
    public partial class MainForm : Form
    {
        private Label productsValue, warehousesValue, movementsValue, turnoverValue;
        private Label updated;
        private BarChart chart;

        public MainForm(string login, string role)
        {
            InitializeComponent();
            Session.Start(login, role);
            lblUserInfo.Text = "Пользователь: " + login + " (" + role + ")";
            BuildDashboard();
            Shown += (s, e) => RefreshDashboard();
        }

        private void BuildDashboard()
        {
            Text = "Складской учёт"; MinimumSize = new Size(900, 600); BackColor = Theme.Background;
            menuStrip1.BackColor = Theme.Primary; menuStrip1.ForeColor = Color.White;
            menuStrip1.Font = Theme.BodyFont;
            foreach (ToolStripMenuItem root in menuStrip1.Items)
                foreach (ToolStripItem child in root.DropDownItems) child.ForeColor = Theme.TextDark;
            lblWelcome.Visible = false;

            var page = new Panel { Dock = DockStyle.Fill, Padding = new Padding(24, 18, 24, 18), AutoScroll = true, BackColor = Theme.Background };
            Controls.Add(page); page.BringToFront();
            // Дашборд находится между меню и строкой состояния.
            menuStrip1.BringToFront(); statusStrip1.BringToFront();

            var layout = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoScroll = true };
            page.Controls.Add(layout);

            layout.Controls.Add(new Label { Text = "СКЛАДСКОЙ УЧЁТ", Font = Theme.TitleFont, ForeColor = Theme.TextDark, AutoSize = true, Margin = new Padding(4, 0, 0, 2) });
            layout.Controls.Add(new Label { Text = "Обзор склада и быстрый доступ к работе", Font = Theme.SubtitleFont, ForeColor = Theme.TextMuted, AutoSize = true, Margin = new Padding(4, 0, 0, 14) });

            var cards = new FlowLayoutPanel { AutoSize = true, WrapContents = false, Margin = new Padding(0, 0, 0, 14) };
            cards.Controls.Add(MakeCard("ТОВАРОВ В СПРАВОЧНИКЕ", out productsValue, Theme.Accent));
            cards.Controls.Add(MakeCard("СКЛАДОВ", out warehousesValue, Theme.Plum));
            cards.Controls.Add(MakeCard("ДВИЖЕНИЙ ВСЕГО", out movementsValue, Theme.Amber));
            cards.Controls.Add(MakeCard("ОБОРОТ ЗА 30 ДНЕЙ", out turnoverValue, Theme.Success));
            layout.Controls.Add(cards);

            var chartPanel = new Panel { Width = 760, Height = 226, BackColor = Theme.CardBackground, BorderStyle = BorderStyle.FixedSingle, Margin = new Padding(4, 0, 4, 14) };
            chartPanel.Controls.Add(new Label
            {
                Text = "Приход и расход по месяцам",
                Font = Theme.BodyBold,
                ForeColor = Theme.TextDark,
                Location = new Point(12, 8),
                AutoSize = true
            });
            chart = new BarChart { Location = new Point(8, 28), Size = new Size(744, 190), Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom };
            chartPanel.Controls.Add(chart);
            layout.Controls.Add(chartPanel);

            layout.Controls.Add(new Label { Text = "Быстрые действия", Font = Theme.BodyBold, ForeColor = Theme.TextDark, AutoSize = true, Margin = new Padding(4, 0, 0, 8) });
            var actions = new FlowLayoutPanel { AutoSize = true, WrapContents = false };
            AddAction(actions, "Остатки", () => OpenStock());
            AddAction(actions, "Приход / расход", () => miPrihod_Click(this, EventArgs.Empty));
            AddAction(actions, "Инвентаризация", () => OpenInventory());
            AddAction(actions, "Отчёты", () => miOtchPrihod_Click(this, EventArgs.Empty));
            layout.Controls.Add(actions);

            updated = new Label { AutoSize = true, ForeColor = Theme.TextMuted, Margin = new Padding(5, 16, 0, 0) };
            layout.Controls.Add(updated);

            var refresh = Theme.SecondaryButton("Обновить обзор");
            refresh.Width = 160; refresh.Click += (s, e) => RefreshDashboard();
            layout.Controls.Add(refresh);

            BuildMenu();
            ApplyRights();
        }

        private void BuildMenu()
        {
            var stock = new ToolStripMenuItem("Остатки по складам") { ForeColor = Theme.TextDark };
            stock.Click += (s, e) => OpenStock();
            miDokumenty.DropDownItems.Add(stock);

            var inventory = new ToolStripMenuItem("Инвентаризация (сверка)") { ForeColor = Theme.TextDark };
            inventory.Click += (s, e) => OpenInventory();
            miDokumenty.DropDownItems.Add(inventory);

            var stockReport = new ToolStripMenuItem("Отчёт по остаткам") { ForeColor = Theme.TextDark };
            stockReport.Click += (s, e) => OpenReports(3);
            miOthchety.DropDownItems.Add(stockReport);

            var keeperReport = new ToolStripMenuItem("Отчёт по кладовщикам") { ForeColor = Theme.TextDark };
            keeperReport.Click += (s, e) => OpenReports(4);
            miOthchety.DropDownItems.Add(keeperReport);

            var service = new ToolStripMenuItem("Сервис") { ForeColor = Color.White };
            var about = new ToolStripMenuItem("О программе") { ForeColor = Theme.TextDark };
            about.Click += (s, e) => ShowAbout();
            service.DropDownItems.Add(about);
            var exit = new ToolStripMenuItem("Выход") { ForeColor = Theme.TextDark };
            exit.Click += (s, e) => Close();
            service.DropDownItems.Add(exit);
            menuStrip1.Items.Add(service);
        }

        /// <summary>Краткая информация о программе и текущих правах.</summary>
        private void ShowAbout()
        {
            var version = System.Reflection.Assembly.GetExecutingAssembly().GetName().Version.ToString();
            MessageBox.Show(
                "Складской учёт — автоматизированная система учёта товарно-материальных ценностей.\n\n" +
                "Версия: " + version + "\n" +
                "Пользователь: " + Session.Login + " (" + Session.Role + ")\n" +
                "Права: " + Session.DescribeRights() + "\n\n" +
                "Возможности: справочники, журнал движений, остатки по складам, " +
                "инвентаризация, отчёты с печатью и выгрузкой в Excel, Word и CSV.",
                "О программе", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>Ограничивает меню согласно роли пользователя.</summary>
        private void ApplyRights()
        {
            if (Session.CanRegisterMovement) return;

            // Наблюдатель не регистрирует движения; справочники остаются
            // доступными для просмотра — изменение в них всё равно запрещено.
            foreach (ToolStripItem item in miDokumenty.DropDownItems)
                if (item.Text == "Приход/Расход") item.Enabled = false;
        }

        private static Panel MakeCard(string title, out Label value, Color color)
        {
            var panel = new Panel { Width = 180, Height = 96, BackColor = Color.White, Margin = new Padding(5), BorderStyle = BorderStyle.FixedSingle };
            panel.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 5, BackColor = color });
            panel.Controls.Add(new Label { Text = title, Font = Theme.CardTitleFont, ForeColor = Theme.TextMuted, Location = new Point(14, 18), AutoSize = true });
            value = new Label { Text = "—", Font = Theme.CardValueFont, ForeColor = Theme.TextDark, Location = new Point(14, 42), AutoSize = true };
            panel.Controls.Add(value);
            return panel;
        }

        private static void AddAction(FlowLayoutPanel panel, string text, Action action)
        {
            var button = Theme.PrimaryButton(text);
            button.Width = 170; button.Height = 42;
            button.Click += (s, e) => action();
            panel.Controls.Add(button);
        }

        private void RefreshDashboard()
        {
            try
            {
                var dt = Db.Query(@"
                    SELECT (SELECT COUNT(*) FROM tovary) AS goods,
                           (SELECT COUNT(*) FROM sklad) AS warehouses,
                           (SELECT COUNT(*) FROM bazadvizheniya) AS movements,
                           (SELECT ISNULL(SUM(kolichestvo), 0) FROM bazadvizheniya
                             WHERE data_operacii >= DATEADD(DAY, -30, CAST(GETDATE() AS DATE))) AS turnover");

                productsValue.Text = dt.Rows[0]["goods"].ToString();
                warehousesValue.Text = dt.Rows[0]["warehouses"].ToString();
                movementsValue.Text = dt.Rows[0]["movements"].ToString();
                turnoverValue.Text = Convert.ToDecimal(dt.Rows[0]["turnover"]).ToString("N0");

                LoadChart();
                updated.Text = "Обновлено: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm");
            }
            catch (Exception ex)
            {
                productsValue.Text = warehousesValue.Text = movementsValue.Text = turnoverValue.Text = "—";
                updated.Text = "Не удалось загрузить обзор. Проверьте подключение к базе данных.";
                MessageBox.Show(updated.Text + "\n" + ex.Message, "Складской учёт", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void LoadChart()
        {
            var dt = Db.Query(@"
                SELECT YEAR(b.data_operacii) AS y, MONTH(b.data_operacii) AS m,
                       SUM(CASE WHEN o.nazvanie=N'Приход' THEN b.kolichestvo ELSE 0 END) AS prichod,
                       SUM(CASE WHEN o.nazvanie=N'Расход' THEN b.kolichestvo ELSE 0 END) AS rashod
                FROM bazadvizheniya b
                JOIN operacii o ON o.kod_operacii = b.kod_operacii
                WHERE b.data_operacii >= DATEADD(MONTH, -5, DATEADD(DAY, 1-DATEPART(DAY, CAST(GETDATE() AS DATE)), CAST(GETDATE() AS DATE)))
                GROUP BY YEAR(b.data_operacii), MONTH(b.data_operacii)
                ORDER BY y, m");

            var items = new System.Collections.Generic.List<BarChart.Item>();
            var monthNames = new[] { "янв", "фев", "мар", "апр", "май", "июн", "июл", "авг", "сен", "окт", "ноя", "дек" };

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                int y = Convert.ToInt32(dt.Rows[i]["y"]);
                int m = Convert.ToInt32(dt.Rows[i]["m"]);
                items.Add(new BarChart.Item
                {
                    Label = monthNames[m - 1],
                    First = Convert.ToDouble(dt.Rows[i]["prichod"]),
                    Second = Convert.ToDouble(dt.Rows[i]["rashod"])
                });
            }

            chart.SetData(items, "Приход", "Расход");
        }

        private void OpenForm(Func<Form> create, bool refresh)
        {
            try { using (var form = create()) form.ShowDialog(this); }
            catch (Exception ex) { MessageBox.Show("Не удалось открыть раздел: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            if (refresh) RefreshDashboard();
        }

        private void OpenStock() { OpenForm(() => new StockForm(), false); }
        private void OpenInventory() { OpenForm(() => new InventoryForm(), false); }
        private void miTmc_Click(object sender, EventArgs e) { OpenForm(() => new TmcForm(), true); }
        private void miSklady_Click(object sender, EventArgs e) { OpenForm(() => new SkladForm(), true); }
        private void miKladovshiki_Click(object sender, EventArgs e) { OpenForm(() => new KladovshikForm(), true); }
        private void miOperacii_Click(object sender, EventArgs e) { OpenForm(() => new OperaciiForm(), true); }
        private void miPrihod_Click(object sender, EventArgs e) { OpenForm(() => new MovementForm(), true); }
        private void miOtchPrihod_Click(object sender, EventArgs e) { OpenReports(0); }

        /// <summary>Открывает форму отчётов с заранее выбранным типом отчёта.</summary>
        private void OpenReports(int reportType)
        {
            try
            {
                using (var form = new ReportsForm())
                {
                    form.SelectReport(reportType);
                    form.ShowDialog(this);
                }
            }
            catch (Exception ex) { MessageBox.Show("Не удалось открыть отчёты: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
    }
}
