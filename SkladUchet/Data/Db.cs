using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;

namespace SkladUchet.Data
{
    public static class Db
    {
        // Строка подключения из App.config. Она же используется, если
        // подготовка базы не нашла доступного сервера.
        public static string ConfiguredConnectionString
        {
            get
            {
                var entry = ConfigurationManager.ConnectionStrings["SkladUchetCS"];
                return entry == null ? string.Empty : entry.ConnectionString;
            }
        }

        // Фактически используемая строка подключения. После подготовки базы
        // сюда попадает найденный рабочий экземпляр SQL Server.
        private static string _connectionString;

        public static string ConnectionString
        {
            get
            {
                if (string.IsNullOrEmpty(_connectionString))
                    _connectionString = ConfiguredConnectionString;
                return _connectionString;
            }
        }

        /// <summary>
        /// Запоминает строку подключения, найденную при подготовке базы.
        /// </summary>
        public static void UseConnectionString(string connectionString)
        {
            if (!string.IsNullOrEmpty(connectionString))
                _connectionString = connectionString;
        }

        // ---------- Подключение ----------
        public static SqlConnection Open()
        {
            var cn = new SqlConnection(ConnectionString);
            cn.Open();
            return cn;
        }

        // ---------- SELECT → DataTable ----------
        public static DataTable Query(string sql, params SqlParameter[] prms)
        {
            var dt = new DataTable();
            using (var cn = Open())
            using (var cmd = new SqlCommand(sql, cn))
            {
                if (prms != null && prms.Length > 0)
                    cmd.Parameters.AddRange(prms);
                using (var da = new SqlDataAdapter(cmd))
                    da.Fill(dt);
            }
            return dt;
        }

        // ---------- INSERT/UPDATE/DELETE ----------
        public static int Execute(string sql, params SqlParameter[] prms)
        {
            using (var cn = Open())
            using (var cmd = new SqlCommand(sql, cn))
            {
                if (prms != null && prms.Length > 0)
                    cmd.Parameters.AddRange(prms);
                return cmd.ExecuteNonQuery();
            }
        }

        // ---------- COUNT / MAX / SCOPE_IDENTITY ----------
        public static object Scalar(string sql, params SqlParameter[] prms)
        {
            using (var cn = Open())
            using (var cmd = new SqlCommand(sql, cn))
            {
                if (prms != null && prms.Length > 0)
                    cmd.Parameters.AddRange(prms);
                return cmd.ExecuteScalar();
            }
        }

        // ---------- SHA-256 ----------
        public static string Sha256(string text)
        {
            using (var sha = SHA256.Create())
            {
                var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(text));
                var sb = new StringBuilder(bytes.Length * 2);
                foreach (var b in bytes) sb.Append(b.ToString("X2"));
                return sb.ToString();
            }
        }

        private static string Sha256Unicode(string text)
        {
            using (var sha = SHA256.Create())
                return BitConverter.ToString(sha.ComputeHash(Encoding.Unicode.GetBytes(text))).Replace("-", "");
        }

        // ---------- Авторизация ----------
        public static bool Login(string login, string parol, out string rol)
        {
            rol = null;
            var dt = Query(
                "SELECT rol FROM polzovateli WHERE login=@l AND (parol=@p OR parol=@legacy)",
                new SqlParameter("@l", login),
                new SqlParameter("@p", Sha256(parol)),
                new SqlParameter("@legacy", Sha256Unicode(parol)));
            if (dt.Rows.Count == 0) return false;
            rol = dt.Rows[0]["rol"].ToString();
            return true;
        }
    }
}