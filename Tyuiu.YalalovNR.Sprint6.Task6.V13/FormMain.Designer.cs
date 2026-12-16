namespace Tyuiu.YalalovNR.Sprint6.Task6.V13
{
    partial class FormMain
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox textBoxIn_YNR;
        private System.Windows.Forms.TextBox textBoxOut_YNR;
        private System.Windows.Forms.Button buttonOpenFile;
        private System.Windows.Forms.Button buttonDone;
        private System.Windows.Forms.Button buttonHelp;
        private System.Windows.Forms.OpenFileDialog openFileDialogTask_YNR;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.textBoxIn_YNR = new System.Windows.Forms.TextBox();
            this.textBoxOut_YNR = new System.Windows.Forms.TextBox();
            this.buttonOpenFile = new System.Windows.Forms.Button();
            this.buttonDone = new System.Windows.Forms.Button();
            this.buttonHelp = new System.Windows.Forms.Button();
            this.openFileDialogTask_YNR = new System.Windows.Forms.OpenFileDialog();
            this.SuspendLayout();

            this.textBoxIn_YNR.Location = new System.Drawing.Point(25, 75);
            this.textBoxIn_YNR.Multiline = true;
            this.textBoxIn_YNR.Name = "textBoxIn_YNR";
            this.textBoxIn_YNR.ReadOnly = true;
            this.textBoxIn_YNR.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBoxIn_YNR.Size = new System.Drawing.Size(310, 290);

            this.textBoxOut_YNR.Location = new System.Drawing.Point(355, 75);
            this.textBoxOut_YNR.Multiline = true;
            this.textBoxOut_YNR.Name = "textBoxOut_YNR";
            this.textBoxOut_YNR.ReadOnly = true;
            this.textBoxOut_YNR.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBoxOut_YNR.Size = new System.Drawing.Size(310, 290);

            this.buttonOpenFile.Location = new System.Drawing.Point(25, 22);
            this.buttonOpenFile.Name = "buttonOpenFile";
            this.buttonOpenFile.Size = new System.Drawing.Size(140, 35);
            this.buttonOpenFile.Text = "Открыть файл";
            this.buttonOpenFile.UseVisualStyleBackColor = true;
            this.buttonOpenFile.Click += new System.EventHandler(this.buttonOpenFile_Click);

            this.buttonDone.Enabled = false;
            this.buttonDone.Location = new System.Drawing.Point(180, 22);
            this.buttonDone.Name = "buttonDone";
            this.buttonDone.Size = new System.Drawing.Size(140, 35);
            this.buttonDone.Text = "Выполнить";
            this.buttonDone.UseVisualStyleBackColor = true;
            this.buttonDone.Click += new System.EventHandler(this.buttonDone_Click);

            this.buttonHelp.Location = new System.Drawing.Point(525, 22);
            this.buttonHelp.Name = "buttonHelp";
            this.buttonHelp.Size = new System.Drawing.Size(140, 35);
            this.buttonHelp.Text = "Справка";
            this.buttonHelp.UseVisualStyleBackColor = true;
            this.buttonHelp.Click += new System.EventHandler(this.buttonHelp_Click);

            this.openFileDialogTask_YNR.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";

            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(690, 390);
            this.Controls.Add(this.buttonHelp);
            this.Controls.Add(this.buttonDone);
            this.Controls.Add(this.buttonOpenFile);
            this.Controls.Add(this.textBoxOut_YNR);
            this.Controls.Add(this.textBoxIn_YNR);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Спринт 6 | Таск 6 | Вариант 13 | Ялалов Н. Р.";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
