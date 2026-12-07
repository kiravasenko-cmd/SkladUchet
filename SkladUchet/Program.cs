using System;
using System.Windows.Forms;
using SkladUchet.Data;
using SkladUchet.Forms;

namespace SkladUchet
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Готовим базу данных: при первом запуске программа сама создаёт
            // её на доступном экземпляре SQL Server и наполняет данными.
            var init = DbBootstrap.Ensure();
            if (!init.Success)
            {
                MessageBox.Show(
                    init.Message,
                    "Складской учёт — не удалось подготовить базу данных",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            using (var login = new LoginForm())
            {
                if (login.ShowDialog() != DialogResult.OK)
                    return;

                Application.Run(new MainForm(login.UserLogin, login.UserRole));
            }
        }
    }
}
