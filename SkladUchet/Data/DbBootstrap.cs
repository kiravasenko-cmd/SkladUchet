using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Reflection;
using System.Text;

namespace SkladUchet.Data
{
    /// <summary>
    /// Результат подготовки базы данных при запуске программы.
    /// </summary>
    public class DbInitResult
    {
        /// <summary>База готова к работе.</summary>
        public bool Success;

        /// <summary>Текст для пользователя: что сделано или почему не получилось.</summary>
        public string Message;

        /// <summary>Экземпляр SQL Server, к которому удалось подключиться.</summary>
        public string Server;

        /// <summary>Имя базы данных.</summary>
        public string Catalog;

        /// <summary>База была создана автоматически.</summary>
        public bool DatabaseCreated;

        /// <summary>Таблицы были созданы автоматически.</summary>
        public bool SchemaCreated;

        /// <summary>Демонстрационные данные были загружены.</summary>
        public bool SeedApplied;

        /// <summary>Количество товаров в базе.</summary>
        public int Goods;

        /// <summary>Количество складов в базе.</summary>
        public int Warehouses;

        /// <summary>Количество кладовщиков в базе.</summary>
        public int Keepers;

        /// <summary>Количество движений в базе.</summary>
        public int Movements;
    }

    /// <summary>
    /// Автоматическая подготовка базы данных.
    ///
    /// В исходной версии программы база была внешней: её нужно было заранее
    /// создать скриптом на сервере SQL Server. Здесь то же самое делает сама
    /// программа при первом запуске: находит доступный экземпляр SQL Server,
    /// создаёт базу, создаёт таблицы и загружает демонстрационные данные.
    ///
    /// Скрипты схемы и данных встроены в сборку, поэтому отдельные файлы
    /// с базой пользователю не нужны.
    /// </summary>
    public static class DbBootstrap
    {
        private const string MasterCatalog = "master";
        private const string DefaultCatalog = "SkladUchet";
        private const int ConnectTimeoutSeconds = 15;

        // Минимальный объём демоданных: если в базе меньше записей,
        // программа доливает недостающее скриптом с данными.
        private const int MinDemoGoods = 60;
        private const int MinDemoMovements = 1000;

        private const string SchemaResource = "SkladUchet.Sql.Schema.sql";
        private const string SchemaFile = "Schema.sql";
        private const string SeedResource = "SkladUchet.Sql.DemoData.sql";
        private const string SeedFile = "DemoData.sql";

        // Экземпляры, которые проверяются, если сервер из App.config недоступен.
        // LocalDB идёт первым: он устанавливается вместе с Visual Studio
        // и SQL Server Express и не требует отдельной настройки.
        private static readonly string[] FallbackServers =
        {
            "(localdb)\\MSSQLLocalDB",
            ".\\SQLEXPRESS",
            ".\\MSSQLSERVER",
            ".",
            "localhost",
            ".\\SERVER"
        };

        /// <summary>Результат последней подготовки базы (null, если её не было).</summary>
        public static DbInitResult LastResult { get; private set; }

        /// <summary>
        /// Готовит базу данных к работе. Возвращает описание результата,
        /// при неудаче в <see cref="DbInitResult.Success"/> будет false.
        /// </summary>
        public static DbInitResult Ensure()
        {
            var result = new DbInitResult();
            LastResult = result;

            Exception lastError = null;

            // Перебираем серверы: сначала из App.config, затем локальные экземпляры.
            // Каждый кандидат проверяется целиком: подключение, создание базы и наполнение.
            foreach (string candidate in BuildCandidates(Db.ConfiguredConnectionString))
            {
                var builder = new SqlConnectionStringBuilder(candidate);
                string catalog = CatalogOf(builder);
                result.Server = builder.DataSource;
                result.Catalog = catalog;

                try
                {
                    // 1. Подключаемся к системной базе и создаём рабочую, если её нет.
                    using (var master = new SqlConnection(ToCatalog(builder, MasterCatalog)))
                    {
                        master.Open();
                        if (!DatabaseExists(master, catalog))
                        {
                            CreateDatabase(master, catalog);
                            result.DatabaseCreated = true;
                        }
                    }

                    // 2. Создаём недостающие таблицы и заполняем базу данными.
                    using (var cn = new SqlConnection(candidate))
                    {
                        cn.Open();

                        if (!AllTablesExist(cn))
                        {
                            RunEmbeddedScript(cn, SchemaResource, SchemaFile);
                            result.SchemaCreated = true;
                        }

                        // Индексы нужны для отчётов: история движений большая.
                        EnsureIndexes(cn);

                        // Демоданные доливаются, если база пустая или в ней
                        // заметно меньше записей, чем загружает скрипт.
                        if (NeedsDemoData(cn))
                        {
                            RunEmbeddedScript(cn, SeedResource, SeedFile);
                            result.SeedApplied = true;
                        }

                        result.Goods = CountOf(cn, "SELECT COUNT(*) FROM tovary");
                        result.Movements = CountOf(cn, "SELECT COUNT(*) FROM bazadvizheniya");
                        result.Warehouses = CountOf(cn, "SELECT COUNT(*) FROM sklad");
                        result.Keepers = CountOf(cn, "SELECT COUNT(*) FROM kladovshik");
                    }

                    // 3. Все последующие обращения к базе идут через найденное подключение.
                    Db.UseConnectionString(candidate);

                    result.Success = true;
                    result.Server = builder.DataSource;
                    result.Catalog = catalog;

                    var actions = new List<string>();
                    if (result.DatabaseCreated) actions.Add("создана база данных");
                    if (result.SchemaCreated) actions.Add("созданы таблицы");
                    if (result.SeedApplied) actions.Add("загружены демонстрационные данные");
                    result.Message = "База данных «" + catalog + "» готова"
                        + (actions.Count == 0 ? "." : ": " + string.Join(", ", actions.ToArray()) + ".")
                        + " Товаров: " + result.Goods + ", складов: " + result.Warehouses
                        + ", кладовщиков: " + result.Keepers + ", движений: " + result.Movements + ".";
                    return result;
                }
                catch (Exception ex)
                {
                    lastError = ex;
                    result.DatabaseCreated = false;
                    result.SchemaCreated = false;
                    result.SeedApplied = false;
                    result.Server = builder.DataSource;
                    result.Catalog = catalog;
                }
            }

            result.Success = false;
            result.Message =
                "Не удалось подключиться к SQL Server.\n\n" +
                "Проверены сервер из App.config и стандартные локальные экземпляры " +
                "(LocalDB, SQLEXPRESS, локальный экземпляр SQL Server).\n\n" +
                "Что можно сделать:\n" +
                "• установить SQL Server Express LocalDB (входит в Visual Studio и SQL Server Express) " +
                "либо SQL Server Express;\n" +
                "• либо указать свой сервер в строке подключения SkladUchetCS файла SkladUchet\\App.config.\n\n" +
                "Если сервер доступен, но у вашей учётной записи нет прав на создание базы, " +
                "выполните скрипты SkladUchet\\Sql\\TDatabase.sql (новая база) или " +
                "SkladUchet\\Sql\\DemoData.sql (существующая база) от имени администратора SQL Server.\n\n" +
                "Текст ошибки: " + (lastError == null ? "нет данных" : lastError.Message);
            return result;
        }

        /// <summary>
        /// Список строк подключения для проверки: сначала из App.config,
        /// затем те же параметры с заменой сервера на локальные экземпляры.
        /// </summary>
        private static IEnumerable<string> BuildCandidates(string configured)
        {
            var seen = new List<string>();
            SqlConnectionStringBuilder template;

            try
            {
                template = new SqlConnectionStringBuilder(configured);
            }
            catch (Exception)
            {
                template = new SqlConnectionStringBuilder();
            }

            if (string.IsNullOrEmpty(template.DataSource))
                template.DataSource = FallbackServers[0];
            if (string.IsNullOrEmpty(template.InitialCatalog))
                template.InitialCatalog = DefaultCatalog;

            // Сначала сервер из App.config, затем локальные экземпляры.
            var servers = new List<string>();
            servers.Add(template.DataSource);
            servers.AddRange(FallbackServers);

            foreach (string server in servers)
            {
                var builder = new SqlConnectionStringBuilder(template.ConnectionString)
                {
                    DataSource = server,
                    ConnectTimeout = ConnectTimeoutSeconds
                };

                string candidate = builder.ConnectionString;
                if (seen.Contains(candidate)) continue;
                seen.Add(candidate);
                yield return candidate;
            }
        }

        private static string CatalogOf(SqlConnectionStringBuilder builder)
        {
            return string.IsNullOrEmpty(builder.InitialCatalog)
                ? DefaultCatalog
                : builder.InitialCatalog;
        }

        private static string ToCatalog(SqlConnectionStringBuilder builder, string catalog)
        {
            var copy = new SqlConnectionStringBuilder(builder.ConnectionString)
            {
                InitialCatalog = catalog,
                ConnectTimeout = ConnectTimeoutSeconds
            };
            return copy.ConnectionString;
        }

        private static bool DatabaseExists(SqlConnection master, string catalog)
        {
            using (var cmd = new SqlCommand("SELECT CASE WHEN DB_ID(@n) IS NULL THEN 0 ELSE 1 END", master))
            {
                cmd.Parameters.AddWithValue("@n", catalog);
                return Convert.ToInt32(cmd.ExecuteScalar()) == 1;
            }
        }

        private static void CreateDatabase(SqlConnection master, string catalog)
        {
            // CREATE DATABASE допустим только отдельным оператором, поэтому он
            // выполняется через динамический SQL. Имя экранируется квадратными
            // скобками, служебные символы внутри имени удваиваются.
            string quoted = "[" + catalog.Replace("]", "]]") + "]";

            using (var cmd = new SqlCommand(
                "IF DB_ID(@n) IS NULL EXEC('CREATE DATABASE " + quoted + "')", master))
            {
                cmd.Parameters.AddWithValue("@n", catalog);
                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Проверяет наличие всех таблиц приложения: схема нужна целиком.
        /// </summary>
        private static bool AllTablesExist(SqlConnection cn)
        {
            var tables = new[] { "tovary", "sklad", "kladovshik", "operacii", "bazadvizheniya", "polzovateli" };

            using (var cmd = new SqlCommand(
                "SELECT COUNT(*) FROM sys.objects WHERE type = N'U' AND name IN (" +
                "(N'tovary'), (N'sklad'), (N'kladovshik'), (N'operacii'), (N'bazadvizheniya'), (N'polzovateli'))", cn))
            {
                return Convert.ToInt32(cmd.ExecuteScalar()) == tables.Length;
            }
        }

        /// <summary>
        /// Число записей в таблице по запросу (0, если запрос не выполнился).
        /// </summary>
        private static int CountOf(SqlConnection cn, string sql)
        {
            using (var cmd = new SqlCommand(sql, cn))
            {
                object value = cmd.ExecuteScalar();
                return value == null || value == DBNull.Value
                    ? 0
                    : Convert.ToInt32(value);
            }
        }

        /// <summary>
        /// Проверяет, что демоданных достаточно. Если база пустая или в ней
        /// заметно меньше записей, чем загружает скрипт, программа доливает
        /// недостающее (скрипт идемпотентный — дубли не появляются).
        /// </summary>
        private static bool NeedsDemoData(SqlConnection cn)
        {
            if (CountOf(cn, "SELECT COUNT(*) FROM polzovateli") == 0) return true;
            if (CountOf(cn, "SELECT COUNT(*) FROM tovary") < MinDemoGoods) return true;
            if (CountOf(cn, "SELECT COUNT(*) FROM bazadvizheniya") < MinDemoMovements) return true;
            return false;
        }

        /// <summary>
        /// Создаёт индексы для отчётов по движениям, если их ещё нет.
        /// </summary>
        private static void EnsureIndexes(SqlConnection cn)
        {
            const string sql = @"
                IF NOT EXISTS (SELECT 1 FROM sys.indexes
                               WHERE object_id = OBJECT_ID('bazadvizheniya')
                                 AND name = 'IX_bazadvizheniya_data')
                    CREATE NONCLUSTERED INDEX IX_bazadvizheniya_data
                        ON bazadvizheniya(data_operacii);
                IF NOT EXISTS (SELECT 1 FROM sys.indexes
                               WHERE object_id = OBJECT_ID('bazadvizheniya')
                                 AND name = 'IX_bazadvizheniya_tmc_sklad')
                    CREATE NONCLUSTERED INDEX IX_bazadvizheniya_tmc_sklad
                        ON bazadvizheniya(kod_tmc, kod_sklada);";

            using (var cmd = new SqlCommand(sql, cn))
            {
                cmd.CommandTimeout = 120;
                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Выполняет встроенный SQL-скрипт пакетами (разделитель — строка GO).
        /// </summary>
        private static void RunEmbeddedScript(SqlConnection cn, string resourceName, string fileName)
        {
            string script = ReadResource(resourceName, fileName);
            if (string.IsNullOrEmpty(script))
                throw new InvalidOperationException("Не удалось прочитать встроенный скрипт " + fileName + ".");

            foreach (string batch in SplitBatches(script))
            {
                string sql = StripUseStatements(batch);
                if (!HasExecutableStatement(sql)) continue;

                using (var cmd = new SqlCommand(sql, cn))
                {
                    cmd.CommandTimeout = 120;
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private static string ReadResource(string resourceName, string fileName)
        {
            Assembly asm = typeof(DbBootstrap).Assembly;

            using (Stream stream = asm.GetManifestResourceStream(resourceName))
            {
                if (stream != null) return ReadStream(stream);
            }

            // Имя ресурса может отличаться от ожидаемого в зависимости от
            // настроек сборки, поэтому ищем по имени файла скрипта.
            foreach (string name in asm.GetManifestResourceNames())
            {
                if (!name.EndsWith(fileName, StringComparison.OrdinalIgnoreCase)) continue;

                using (Stream stream = asm.GetManifestResourceStream(name))
                {
                    if (stream != null) return ReadStream(stream);
                }
            }

            return null;
        }

        private static string ReadStream(Stream stream)
        {
            using (var reader = new StreamReader(stream, new UTF8Encoding(false), true))
                return reader.ReadToEnd();
        }

        /// <summary>
        /// Делит скрипт на пакеты по строкам GO.
        /// </summary>
        private static IEnumerable<string> SplitBatches(string script)
        {
            var current = new StringBuilder();
            using (var reader = new StringReader(script))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    if (line.Trim().Equals("GO", StringComparison.OrdinalIgnoreCase))
                    {
                        yield return current.ToString();
                        current.Length = 0;
                        continue;
                    }
                    current.AppendLine(line);
                }
            }
            if (current.Length > 0) yield return current.ToString();
        }

        /// <summary>
        /// Убирает операторы USE: нужная база уже выбрана в строке подключения,
        /// а имя из скрипта может отличаться от имени базы у пользователя.
        /// </summary>
        private static string StripUseStatements(string batch)
        {
            var result = new StringBuilder();
            using (var reader = new StringReader(batch))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    string trimmed = line.Trim();
                    if (trimmed.StartsWith("USE ", StringComparison.OrdinalIgnoreCase) &&
                        trimmed.EndsWith(";", StringComparison.Ordinal))
                    {
                        continue;
                    }
                    result.AppendLine(line);
                }
            }
            return result.ToString();
        }

        /// <summary>
        /// Проверяет, что в пакете осталась хотя бы одна исполняемая строка
        /// (пустые пакеты и одни комментарии выполнять не нужно).
        /// </summary>
        private static bool HasExecutableStatement(string sql)
        {
            using (var reader = new StringReader(sql))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    string trimmed = line.Trim();
                    if (trimmed.Length == 0) continue;
                    if (trimmed.StartsWith("--", StringComparison.Ordinal)) continue;
                    return true;
                }
            }
            return false;
        }
    }
}
