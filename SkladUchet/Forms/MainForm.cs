using System;
using System.Drawing;
using System.Windows.Forms;
using SkladUchet.Data;
using SkladUchet.Ui;

namespace SkladUchet.Forms
{
    public partial class MainForm : Form
    {
        private Label productsValue, warehousesValue, movementsValue;
        private Label updated;

        public MainForm(string login, string role)
        {
            InitializeComponent();
            lblUserInfo.Text = "Пользователь: " + login + " (" + role + ")";
            BuildDashboard();
            Shown += (s, e) => RefreshDashboard();
        }

        private void BuildDashboard()
        {
            Text = "Складской учёт"; MinimumSize = new Size(850, 580); BackColor = Theme.Background;
            menuStrip1.BackColor = Theme.Primary; menuStrip1.ForeColor = Color.White;
            menuStrip1.Font = Theme.BodyFont;
            foreach (ToolStripMenuItem root in menuStrip1.Items)
                foreach (ToolStripItem child in root.DropDownItems) child.ForeColor = Theme.TextDark;
            lblWelcome.Visible = false;
            var page = new Panel { Dock = DockStyle.Fill, Padding = new Padding(28, 20, 28, 20), AutoScroll = true, BackColor = Theme.Background };
            Controls.Add(page); page.BringToFront();
            // Дашборд находится между меню и строкой состояния.
            menuStrip1.BringToFront(); statusStrip1.BringToFront();
            var layout = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoScroll = true };
            page.Controls.Add(layout);
            layout.Controls.Add(new Label { Text = "СКЛАДСКОЙ УЧЁТ", Font = Theme.TitleFont, ForeColor = Theme.TextDark, AutoSize = true, Margin = new Padding(4, 0, 0, 2) });
            layout.Controls.Add(new Label { Text = "Обзор и быстрый доступ к работе со складом", Font = Theme.SubtitleFont, ForeColor = Theme.TextMuted, AutoSize = true, Margin = new Padding(4, 0, 0, 18) });
            var cards = new FlowLayoutPanel { AutoSize = true, WrapContents = false, Margin = new Padding(0, 0, 0, 18) };
            cards.Controls.Add(MakeCard("ТОВАРОВ В СПРАВОЧНИКЕ", out productsValue, Theme.Accent));
            cards.Controls.Add(MakeCard("СКЛАДОВ", out warehousesValue, Theme.Blue));
            cards.Controls.Add(MakeCard("ДВИЖЕНИЙ ВСЕГО", out movementsValue, Theme.Orange));
            layout.Controls.Add(cards);
            layout.Controls.Add(new Label { Text = "Быстрые действия", Font = Theme.BodyBold, ForeColor = Theme.TextDark, AutoSize = true, Margin = new Padding(4, 0, 0, 10) });
            var actions = new FlowLayoutPanel { AutoSize = true, WrapContents = false };
            AddAction(actions, "Остатки", () => OpenStock());
            AddAction(actions, "Приход / расход", () => miPrihod_Click(this, EventArgs.Empty));
            AddAction(actions, "Товары", () => miTmc_Click(this, EventArgs.Empty));
            AddAction(actions, "Отчёты", () => miOtchPrihod_Click(this, EventArgs.Empty));
            layout.Controls.Add(actions);
            updated = new Label { AutoSize = true, ForeColor = Theme.TextMuted, Margin = new Padding(5, 20, 0, 0) };
            layout.Controls.Add(updated);
            var refresh = Theme.SecondaryButton("Обновить обзор"); refresh.Width = 160; refresh.Click += (s, e) => RefreshDashboard(); layout.Controls.Add(refresh);
            var item = new ToolStripMenuItem("Остатки по складам") { ForeColor = Theme.TextDark }; item.Click += (s, e) => OpenStock(); miDokumenty.DropDownItems.Add(item);
        }

        private static Panel MakeCard(string title, out Label value, Color color)
        {
            var panel = new Panel { Width = 220, Height = 100, BackColor = Color.White, Margin = new Padding(5), BorderStyle = BorderStyle.FixedSingle };
            panel.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 5, BackColor = color });
            panel.Controls.Add(new Label { Text = title, Font = Theme.CardTitleFont, ForeColor = Theme.TextMuted, Location = new Point(14, 18), AutoSize = true });
            value = new Label { Text = "—", Font = Theme.CardValueFont, ForeColor = Theme.TextDark, Location = new Point(14, 42), AutoSize = true };
            panel.Controls.Add(value); return panel;
        }
        private static void AddAction(FlowLayoutPanel panel, string text, Action action)
        {
            var button = Theme.PrimaryButton(text); button.Width = 160; button.Height = 42;
            button.Click += (s, e) => action(); panel.Controls.Add(button);
        }
        private void RefreshDashboard()
        {
            try
            {
                var dt = Db.Query("SELECT (SELECT COUNT(*) FROM tovary) AS goods, (SELECT COUNT(*) FROM sklad) AS warehouses, (SELECT COUNT(*) FROM bazadvizheniya) AS movements");
                productsValue.Text = dt.Rows[0]["goods"].ToString(); warehousesValue.Text = dt.Rows[0]["warehouses"].ToString(); movementsValue.Text = dt.Rows[0]["movements"].ToString();
                updated.Text = "Обновлено: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm");
            }
            catch (Exception ex)
            {
                productsValue.Text = warehousesValue.Text = movementsValue.Text = "—";
                updated.Text = "Не удалось загрузить обзор. Проверьте подключение к базе данных.";
                MessageBox.Show(updated.Text + "\n" + ex.Message, "Складской учёт", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void OpenForm(Func<Form> create, bool refresh)
        {
            try { using (var form = create()) form.ShowDialog(this); }
            catch (Exception ex) { MessageBox.Show("Не удалось открыть раздел: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            if (refresh) RefreshDashboard();
        }
        private void OpenStock() { OpenForm(() => new StockForm(), false); }
        private void miTmc_Click(object sender, EventArgs e) { OpenForm(() => new TmcForm(), true); }
        private void miSklady_Click(object sender, EventArgs e) { OpenForm(() => new SkladForm(), true); }
        private void miKladovshiki_Click(object sender, EventArgs e) { OpenForm(() => new KladovshikForm(), true); }
        private void miOperacii_Click(object sender, EventArgs e) { OpenForm(() => new OperaciiForm(), true); }
        private void miPrihod_Click(object sender, EventArgs e) { OpenForm(() => new MovementForm(), true); }
        private void miOtchPrihod_Click(object sender, EventArgs e) { OpenForm(() => new ReportsForm(), false); }
    }
}
