using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SingletonServices.Models
{
    public class UserAction
    {
        public string ActionName { get; private set; }
        public DateTime Timestamp { get; private set; }

        public UserAction(string actionName)
        {
            ActionName = actionName;
            Timestamp = DateTime.Now;
        }

        // метод з діаграмкі
        public string getDescription()
        {
            return $"Дія: '{ActionName}' час: {Timestamp}";
        }
    }
}
