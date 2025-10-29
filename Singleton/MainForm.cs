using SingletonServices;
using SingletonServices.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Singleton
{
    public partial class MainForm : Form
    {
        private DBForm dbFormInstance;
        private DocumentForm docFormInstance;
        private ActionTracker tracker;

        public MainForm()
        {
            InitializeComponent();
            tracker = new ActionTracker();
            Logger.Instance.Log("Головна форма завантажена.");
        }

        private void btnOpenDB_Click(object sender, EventArgs e)
        {
            if (dbFormInstance == null || dbFormInstance.IsDisposed)
            {
                dbFormInstance = new DBForm();
            }
            tracker.RecordAction(new UserAction("Відкрито форму БД"));
            dbFormInstance.Show();
            dbFormInstance.BringToFront();
        }

        private void btnOpenDocs_Click(object sender, EventArgs e)
        {
            if (docFormInstance == null || docFormInstance.IsDisposed)
            {
                docFormInstance = new DocumentForm();
            }
            tracker.RecordAction(new UserAction("Відкрито форму документів"));
            docFormInstance.Show();
            docFormInstance.BringToFront();
        }

        private void btnLogAction_Click(object sender, EventArgs e)
        {
            // прямий запис у лог 
            Logger.Instance.Log("Натиснуто кастомну кнопку логування.");

            // або через трекер
            tracker.RecordAction(new UserAction("Натиснуто кнопку 'Залогувати Дію'"));
            MessageBox.Show("Дію залоговано!");

        }
    }
}
