namespace SkladUchet.Data
{
    /// <summary>
    /// Текущий пользователь приложения и его права.
    /// Роль хранится в таблице polzovateli и передаётся после входа.
    /// Администратор — полный доступ, Кладовщик — работа с движениями
    /// и остатками, Наблюдатель — только просмотр.
    /// </summary>
    public static class Session
    {
        public static string Login { get; private set; }
        public static string Role { get; private set; }

        public static bool IsAdmin => Is("Администратор");
        public static bool IsKeeper => Is("Кладовщик");
        public static bool IsViewer => Is("Наблюдатель");

        /// <summary>Изменение справочников (добавление, переименование, удаление).</summary>
        public static bool CanEditReference => IsAdmin;

        /// <summary>Регистрация прихода и расхода в журнале.</summary>
        public static bool CanRegisterMovement => IsAdmin || IsKeeper;

        /// <summary>Удаление и исправление ранее зарегистрированных движений.</summary>
        public static bool CanDeleteMovement => IsAdmin;

        public static void Start(string login, string role)
        {
            Login = login ?? "";
            Role = role ?? "";
        }

        private static bool Is(string role)
        {
            return string.Equals(Role, role, System.StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>Краткое описание прав для подсказки в интерфейсе.</summary>
        public static string DescribeRights()
        {
            if (IsAdmin) return "Администратор: справочники, движения, отчёты";
            if (IsKeeper) return "Кладовщик: движения, остатки, отчёты";
            if (IsViewer) return "Наблюдатель: просмотр остатков и отчётов";
            return "Права определены ролью в базе данных";
        }
    }
}
