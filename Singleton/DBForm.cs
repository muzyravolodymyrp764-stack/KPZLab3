using SingletonServices;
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
    public partial class DBForm : Form
    {
        public DBForm()
        {
            InitializeComponent();
            Logger.Instance.Log("Форму БД створено.");
        }

        private void btnConnect_Click(object sender, EventArgs e)
        {
            DBManager.Instance.Connect();
            MessageBox.Show("Підключено (Перевір app_log.txt)");
        }

        private void btnQuery_Click(object sender, EventArgs e)
        {
            DBManager.Instance.ExecuteQuery("SELECT * FROM Users");
            MessageBox.Show("Запит виконано (Перевір app_log.txt)");
        }

        private void btnDisconnect_Click(object sender, EventArgs e)
        {
            DBManager.Instance.Disconnect();
            MessageBox.Show("Відключено (Перевір app_log.txt)");
        }
    }
}
