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

            this.BackgroundImage = System.Drawing.Image.FromFile("1.png");
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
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