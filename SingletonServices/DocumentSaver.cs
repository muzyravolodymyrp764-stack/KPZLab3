using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using SingletonServices.Models; //для доступу до Document
using System.IO;

namespace SingletonServices
{
    public sealed class DocumentSaver
    {
        private static readonly Lazy<DocumentSaver> lazyInstance =
            new Lazy<DocumentSaver>(() => new DocumentSaver());

        public static DocumentSaver Instance => lazyInstance.Value;

        private readonly string savePath;
        private readonly Logger logger;
        private DocumentSaver()
        {
            savePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "MyDocuments");
            if (!Directory.Exists(savePath))
            {
                Directory.CreateDirectory(savePath);
            }

            logger = Logger.Instance;
            logger.Log($"Зберігач документів ініціалізовано. Шлях: {savePath}");
        }

        // метод з діаграмки
        public void Save(Document doc)
        {
            logger.Log($"Спроба зберегти документ: {doc.getName()}");
            try
            {
                string fullPath = Path.Combine(savePath, $"{doc.getName()}.txt");
                File.WriteAllText(fullPath, doc.getContent());
                logger.Log($"Документ успішно збережено: {fullPath}");
            }
            catch (Exception ex)
            {
                logger.Log($"ПОМИЛКА: Не вдалося зберегти документ. {ex.Message}");
            }
        }
    }
}