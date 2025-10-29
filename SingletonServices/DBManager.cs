using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SingletonServices
{
    public sealed class DBManager
    {
        private static readonly Lazy<DBManager> lazyInstance =
            new Lazy<DBManager>(() => new DBManager());

        public static DBManager Instance => lazyInstance.Value;

        private readonly string connectionString;
        private readonly Logger logger; // поле для логера

        private DBManager()
        {
            connectionString = "Server=myServerAddress;Database=myDataBase;User Id=myUsername;Password=myPassword;";

            logger = Logger.Instance;
            logger.Log("Менеджер БД ініціалізовано.");
        }
        public void Connect()
        {
            logger.Log("Спроба підключення до бази даних...");
            Console.WriteLine("DB Connected (simulation)");
            logger.Log("Підключення до БД успішне.");
        }

        public void Disconnect()
        {
            logger.Log("Відключення від бази даних...");
            Console.WriteLine("DB Disconnected (simulation)");
        }

        public string ExecuteQuery(string sql)
        {
            logger.Log($"Виконання запиту: {sql}");
            return "Query results (simulation)";
        }

        public void ExecuteNonQuery(string sql)
        {
            logger.Log($"Виконання команди (non-query): {sql}");
        }
    }
}
