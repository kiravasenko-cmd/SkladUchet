using System;
using System.Windows.Forms;

namespace SkladUchet.Forms
{
    public partial class MainForm : Form
    {
        private readonly string _login;
        private readonly string _role;

        public MainForm(string login, string role)
        {
            InitializeComponent();

            this.BackgroundImage = System.Drawing.Image.FromFile("2.png");

            _login = login;
            _role = role;
            lblUserInfo.Text = $"Пользователь: {_login} ({_role})";
        }

        // ---------- Справочники ----------
        private void miTmc_Click(object sender, EventArgs e)
        {
            using (var f = new TmcForm())
                f.ShowDialog(this);
        }

        private void miSklady_Click(object sender, EventArgs e)
        {
            using (var f = new SkladForm())
                f.ShowDialog(this);
        }

        private void miKladovshiki_Click(object sender, EventArgs e)
        {
            using (var f = new KladovshikForm())
                f.ShowDialog(this);
        }

        private void miOperacii_Click(object sender, EventArgs e)
        {
            using (var f = new OperaciiForm())
                f.ShowDialog(this);
        }

        // ---------- Документы ----------
        private void miPrihod_Click(object sender, EventArgs e)
        {
            using (var f = new MovementForm())
                f.ShowDialog(this);
        }

        private void miRashod_Click(object sender, EventArgs e)
        {
            using (var f = new MovementForm())
                f.ShowDialog(this);
        }

        // ---------- Отчёты ----------
        private void miOtchPrihod_Click(object sender, EventArgs e)
        {
            using (var f = new ReportsForm())
            {
                // Здесь можно передать индекс, но пока просто откроем форму
                f.ShowDialog(this);
            }
        }

        private void miOtchRashod_Click(object sender, EventArgs e) => miOtchPrihod_Click(sender, e);
        private void miOtchDvizhenie_Click(object sender, EventArgs e) => miOtchPrihod_Click(sender, e);

        

        private void MainForm_Load(object sender, EventArgs e)
        {

        }
    }
}