using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.IO;

namespace SingletonServices
{
    // sealed забороняє наслідування
    public sealed class Logger
    {
        // Lazy<T> для лінивої і потоко-безпечної ініціал
        private static readonly Lazy<Logger> lazyInstance =
            new Lazy<Logger>(() => new Logger());

        // реалізація  getInstance()
        public static Logger Instance => lazyInstance.Value;

        private readonly string logFilePath;
        private static readonly object fileLock = new object(); // для безпеч запису з різних потоків

        private Logger()
        {
            logFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "app_log.txt");
            Log("Логгер ініціалізовано. Шлях до файлу: " + logFilePath);
        }

        //метод log(msg)
        public void Log(string message)
        {
            //lock = два потоки не спробують записатися у файл одночасно
            lock (fileLock)
            {
                try
                {
                    using (StreamWriter sw = File.AppendText(logFilePath))
                    {
                        sw.WriteLine($"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - {message}");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error writing to log file: {ex.Message}");
                }
            }
        }
    }
}
