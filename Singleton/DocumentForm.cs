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
    public partial class DocumentForm : Form
    {
       
        public DocumentForm()
        {
            InitializeComponent();
            Logger.Instance.Log("Форму документів створено.");
        }

        

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Ім'я не може бути порожнім");
                return;
            }

            // створ модель документа
            var doc = new Document(txtName.Text, txtContent.Text);
            DocumentSaver.Instance.Save(doc);

            MessageBox.Show("Документ збережено (Перевір app_log.txt та папку /MyDocuments/)");
            txtName.Text = "";
            txtContent.Text = "";
        }
    }
}
