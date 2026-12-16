namespace Tyuiu.YalalovNR.Sprint6.Task3.V5
{
    partial class FormMain
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dataGridViewMatrix_YNR;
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
            this.dataGridViewMatrix_YNR = new System.Windows.Forms.DataGridView();
            this.buttonDone = new System.Windows.Forms.Button();
            this.buttonHelp = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewMatrix_YNR)).BeginInit();
            this.SuspendLayout();

        
            this.dataGridViewMatrix_YNR.AllowUserToAddRows = false;
            this.dataGridViewMatrix_YNR.AllowUserToDeleteRows = false;
            this.dataGridViewMatrix_YNR.ColumnHeadersVisible = false;
            this.dataGridViewMatrix_YNR.RowHeadersVisible = false;
            this.dataGridViewMatrix_YNR.ReadOnly = true;
            this.dataGridViewMatrix_YNR.Location = new System.Drawing.Point(25, 25);
            this.dataGridViewMatrix_YNR.Name = "dataGridViewMatrix_YNR";
            this.dataGridViewMatrix_YNR.Size = new System.Drawing.Size(310, 180);

            this.buttonDone.Location = new System.Drawing.Point(355, 25);
            this.buttonDone.Name = "buttonDone";
            this.buttonDone.Size = new System.Drawing.Size(120, 35);
            this.buttonDone.Text = "Выполнить";
            this.buttonDone.UseVisualStyleBackColor = true;
            this.buttonDone.Click += new System.EventHandler(this.buttonDone_Click);

          
            this.buttonHelp.Location = new System.Drawing.Point(355, 70);
            this.buttonHelp.Name = "buttonHelp";
            this.buttonHelp.Size = new System.Drawing.Size(120, 35);
            this.buttonHelp.Text = "Справка";
            this.buttonHelp.UseVisualStyleBackColor = true;
            this.buttonHelp.Click += new System.EventHandler(this.buttonHelp_Click);

        
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(500, 230);
            this.Controls.Add(this.buttonHelp);
            this.Controls.Add(this.buttonDone);
            this.Controls.Add(this.dataGridViewMatrix_YNR);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Спринт 6 | Таск 3 | Вариант 5 | Ялалов Н. Р.";
            this.Load += new System.EventHandler(this.FormMain_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewMatrix_YNR)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
