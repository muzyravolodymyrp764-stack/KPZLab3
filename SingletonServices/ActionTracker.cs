using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using SingletonServices.Models;

namespace SingletonServices
{
    public class ActionTracker
    {
        private readonly Logger logger;

        //створ екземпляр трекера
        public ActionTracker()
        {
            //одразу отримує доступ до логера
            logger = Logger.Instance;
            logger.Log("Створено екземпляр ActionTracker.");
        }

        // метод запису дії
        public void RecordAction(UserAction action)
        {
            logger.Log(action.getDescription());
        }
    }
}
