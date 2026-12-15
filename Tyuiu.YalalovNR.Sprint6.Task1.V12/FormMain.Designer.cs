namespace Tyuiu.YalalovNR.Sprint6.Task1.V12
{
    partial class FormMain
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label labelStart_YNR;
        private System.Windows.Forms.Label labelStop_YNR;
        private System.Windows.Forms.TextBox textBoxStart_YNR;
        private System.Windows.Forms.TextBox textBoxStop_YNR;
        private System.Windows.Forms.TextBox textBoxResult_YNR;
        private System.Windows.Forms.Button buttonDone;
        private System.Windows.Forms.Button buttonHelp;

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
            this.labelStart_YNR = new System.Windows.Forms.Label();
            this.labelStop_YNR = new System.Windows.Forms.Label();
            this.textBoxStart_YNR = new System.Windows.Forms.TextBox();
            this.textBoxStop_YNR = new System.Windows.Forms.TextBox();
            this.textBoxResult_YNR = new System.Windows.Forms.TextBox();
            this.buttonDone = new System.Windows.Forms.Button();
            this.buttonHelp = new System.Windows.Forms.Button();
            this.SuspendLayout();

            this.labelStart_YNR.AutoSize = true;
            this.labelStart_YNR.Location = new System.Drawing.Point(25, 25);
            this.labelStart_YNR.Name = "labelStart_YNR";
            this.labelStart_YNR.Size = new System.Drawing.Size(115, 20);
            this.labelStart_YNR.Text = "Старт шага:";

            
            this.textBoxStart_YNR.Location = new System.Drawing.Point(145, 22);
            this.textBoxStart_YNR.Name = "textBoxStart_YNR";
            this.textBoxStart_YNR.Size = new System.Drawing.Size(70, 27);
            this.textBoxStart_YNR.Text = "-5";

           
            this.labelStop_YNR.AutoSize = true;
            this.labelStop_YNR.Location = new System.Drawing.Point(25, 65);
            this.labelStop_YNR.Name = "labelStop_YNR";
            this.labelStop_YNR.Size = new System.Drawing.Size(115, 20);
            this.labelStop_YNR.Text = "Конец шага:";

    
            this.textBoxStop_YNR.Location = new System.Drawing.Point(145, 62);
            this.textBoxStop_YNR.Name = "textBoxStop_YNR";
            this.textBoxStop_YNR.Size = new System.Drawing.Size(70, 27);
            this.textBoxStop_YNR.Text = "5";

           
            this.textBoxResult_YNR.Font = new System.Drawing.Font("Courier New", 10F);
            this.textBoxResult_YNR.Location = new System.Drawing.Point(25, 110);
            this.textBoxResult_YNR.Multiline = true;
            this.textBoxResult_YNR.Name = "textBoxResult_YNR";
            this.textBoxResult_YNR.ReadOnly = true;
            this.textBoxResult_YNR.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBoxResult_YNR.Size = new System.Drawing.Size(260, 280);

            this.buttonDone.Location = new System.Drawing.Point(305, 22);
            this.buttonDone.Name = "buttonDone";
            this.buttonDone.Size = new System.Drawing.Size(120, 35);
            this.buttonDone.Text = "Выполнить";
            this.buttonDone.UseVisualStyleBackColor = true;
            this.buttonDone.Click += new System.EventHandler(this.buttonDone_Click);

          
            this.buttonHelp.Location = new System.Drawing.Point(305, 65);
            this.buttonHelp.Name = "buttonHelp";
            this.buttonHelp.Size = new System.Drawing.Size(120, 35);
            this.buttonHelp.Text = "Справка";
            this.buttonHelp.UseVisualStyleBackColor = true;
            this.buttonHelp.Click += new System.EventHandler(this.buttonHelp_Click);

           
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(450, 415);
            this.Controls.Add(this.buttonHelp);
            this.Controls.Add(this.buttonDone);
            this.Controls.Add(this.textBoxResult_YNR);
            this.Controls.Add(this.textBoxStop_YNR);
            this.Controls.Add(this.labelStop_YNR);
            this.Controls.Add(this.textBoxStart_YNR);
            this.Controls.Add(this.labelStart_YNR);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Спринт 6 | Таск 1 | Вариант 12 | Ялалов Н. Р.";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
