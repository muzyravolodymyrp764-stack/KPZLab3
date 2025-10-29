namespace Singleton
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnLogAction = new System.Windows.Forms.Button();
            this.btnOpenDocs = new System.Windows.Forms.Button();
            this.btnOpenDB = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnLogAction
            // 
            this.btnLogAction.Location = new System.Drawing.Point(678, 320);
            this.btnLogAction.Name = "btnLogAction";
            this.btnLogAction.Size = new System.Drawing.Size(135, 23);
            this.btnLogAction.TabIndex = 5;
            this.btnLogAction.Text = "Залогувати Дію";
            this.btnLogAction.UseVisualStyleBackColor = true;
            this.btnLogAction.Click += new System.EventHandler(this.btnLogAction_Click);
            // 
            // btnOpenDocs
            // 
            this.btnOpenDocs.Location = new System.Drawing.Point(678, 272);
            this.btnOpenDocs.Name = "btnOpenDocs";
            this.btnOpenDocs.Size = new System.Drawing.Size(135, 23);
            this.btnOpenDocs.TabIndex = 4;
            this.btnOpenDocs.Text = "Редактор Документів";
            this.btnOpenDocs.UseVisualStyleBackColor = true;
            this.btnOpenDocs.Click += new System.EventHandler(this.btnOpenDocs_Click);
            // 
            // btnOpenDB
            // 
            this.btnOpenDB.Location = new System.Drawing.Point(678, 220);
            this.btnOpenDB.Name = "btnOpenDB";
            this.btnOpenDB.Size = new System.Drawing.Size(135, 23);
            this.btnOpenDB.TabIndex = 3;
            this.btnOpenDB.Text = "Керування БД";
            this.btnOpenDB.UseVisualStyleBackColor = true;
            this.btnOpenDB.Click += new System.EventHandler(this.btnOpenDB_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1399, 679);
            this.Controls.Add(this.btnLogAction);
            this.Controls.Add(this.btnOpenDocs);
            this.Controls.Add(this.btnOpenDB);
            this.Name = "MainForm";
            this.Text = "Form1";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnLogAction;
        private System.Windows.Forms.Button btnOpenDocs;
        private System.Windows.Forms.Button btnOpenDB;
    }
}

