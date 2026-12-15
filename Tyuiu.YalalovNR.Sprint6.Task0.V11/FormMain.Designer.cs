namespace Tyuiu.YalalovNR.Sprint6.Task0.V11
{
    partial class FormMain
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox textBoxVarX_YNR;
        private System.Windows.Forms.TextBox textBoxResult_YNR;
        private System.Windows.Forms.Button buttonDone;
        private System.Windows.Forms.Button buttonHelp;
        private System.Windows.Forms.Label labelVarX_YNR;
        private System.Windows.Forms.Label labelResult_YNR;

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
            this.textBoxVarX_YNR = new System.Windows.Forms.TextBox();
            this.textBoxResult_YNR = new System.Windows.Forms.TextBox();
            this.buttonDone = new System.Windows.Forms.Button();
            this.buttonHelp = new System.Windows.Forms.Button();
            this.labelVarX_YNR = new System.Windows.Forms.Label();
            this.labelResult_YNR = new System.Windows.Forms.Label();
            this.SuspendLayout();

        
            this.labelVarX_YNR.AutoSize = true;
            this.labelVarX_YNR.Location = new System.Drawing.Point(30, 30);
            this.labelVarX_YNR.Name = "labelVarX_YNR";
            this.labelVarX_YNR.Size = new System.Drawing.Size(75, 20);
            this.labelVarX_YNR.Text = "Переменная X:";

          
            this.textBoxVarX_YNR.Location = new System.Drawing.Point(150, 27);
            this.textBoxVarX_YNR.Name = "textBoxVarX_YNR";
            this.textBoxVarX_YNR.Size = new System.Drawing.Size(120, 27);
            this.textBoxVarX_YNR.Text = "2";
            this.textBoxVarX_YNR.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBoxVarX_YNR_KeyPress);

     
            this.labelResult_YNR.AutoSize = true;
            this.labelResult_YNR.Location = new System.Drawing.Point(30, 75);
            this.labelResult_YNR.Name = "labelResult_YNR";
            this.labelResult_YNR.Size = new System.Drawing.Size(72, 20);
            this.labelResult_YNR.Text = "Результат:";

          
            this.textBoxResult_YNR.Location = new System.Drawing.Point(150, 72);
            this.textBoxResult_YNR.Name = "textBoxResult_YNR";
            this.textBoxResult_YNR.ReadOnly = true;
            this.textBoxResult_YNR.Size = new System.Drawing.Size(120, 27);

           
            this.buttonDone.Location = new System.Drawing.Point(30, 125);
            this.buttonDone.Name = "buttonDone";
            this.buttonDone.Size = new System.Drawing.Size(115, 35);
            this.buttonDone.Text = "Выполнить";
            this.buttonDone.UseVisualStyleBackColor = true;
            this.buttonDone.Click += new System.EventHandler(this.buttonDone_Click);

            
            this.buttonHelp.Location = new System.Drawing.Point(155, 125);
            this.buttonHelp.Name = "buttonHelp";
            this.buttonHelp.Size = new System.Drawing.Size(115, 35);
            this.buttonHelp.Text = "?";
            this.buttonHelp.UseVisualStyleBackColor = true;
            this.buttonHelp.Click += new System.EventHandler(this.buttonHelp_Click);

           
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(320, 190);
            this.Controls.Add(this.buttonHelp);
            this.Controls.Add(this.buttonDone);
            this.Controls.Add(this.textBoxResult_YNR);
            this.Controls.Add(this.labelResult_YNR);
            this.Controls.Add(this.textBoxVarX_YNR);
            this.Controls.Add(this.labelVarX_YNR);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Спринт 6 | Таск 0 | Вариант 11 | Ялалов Н. Р.";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
