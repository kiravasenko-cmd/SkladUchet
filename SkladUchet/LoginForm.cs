using System;
using System.Windows.Forms;
using SkladUchet.Data;

namespace SkladUchet.Forms
{
    public partial class LoginForm : Form
    {
        public string UserRole { get; private set; }
        public string UserLogin { get; private set; }

        public LoginForm()
        {
            InitializeComponent();

            BackColor = SkladUchet.Ui.Theme.Background;
            Font = SkladUchet.Ui.Theme.BodyFont;
            SkladUchet.Ui.Theme.StyleButton(btnLogin, SkladUchet.Ui.Theme.Accent);
            SkladUchet.Ui.Theme.StyleButton(btnExit, SkladUchet.Ui.Theme.Primary);
            lblHint.Visible = true;

            // Показываем, к какой базе подключилась программа: так пользователю
            // видно, что база находится на SQL Server, а не «внутри программы».
            var init = DbBootstrap.LastResult;
            if (init != null && init.Success)
            {
                lblDb.Text = "База данных: " + init.Catalog + " @ " + init.Server
                    + " — товаров: " + init.Goods + ", движений: " + init.Movements;
                lblDb.Visible = true;
            }
        }

        // ---------- Вход ----------
        private void btnLogin_Click(object sender, EventArgs e)
        {
            lblError.Visible = false;

            var login = txtLogin.Text.Trim();
            var parol = txtParol.Text;

            if (login.Length == 0 || parol.Length == 0)
            {
                ShowError("Введите логин и пароль.");
                return;
            }

            try
            {
            if (Db.Login(login, parol, out string rol))
            {
                UserRole = rol;
                UserLogin = login;
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                ShowError("Неверный логин или пароль.");
                txtParol.Clear();
                txtParol.Focus();
            }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось подключиться к базе данных. Проверьте строку подключения в App.config.\n" + ex.Message, "Ошибка подключения", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Показ и сокрытие пароля
        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            // PasswordChar = '\0' означает обычный текст без маскирования.
            if (chkShowPassword.Checked)
            {
                txtParol.UseSystemPasswordChar = false;
                txtParol.PasswordChar = '\0';
            }
            else
            {
                txtParol.UseSystemPasswordChar = false;
                txtParol.PasswordChar = '\u25CF';
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void ShowError(string text)
        {
            lblError.Text = text;
            lblError.Visible = true;
        }
    }
}