namespace Tyuiu.YalalovNR.Sprint6.Task5.V27
{
    partial class FormMain
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dataGridViewNums_YNR;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnIndex;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnValue;
        private System.Windows.Forms.PictureBox pictureBoxChart_YNR;
        private System.Windows.Forms.Button buttonDone;
        private System.Windows.Forms.Button buttonOpenFile;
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
            this.dataGridViewNums_YNR = new System.Windows.Forms.DataGridView();
            this.ColumnIndex = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnValue = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pictureBoxChart_YNR = new System.Windows.Forms.PictureBox();
            this.buttonDone = new System.Windows.Forms.Button();
            this.buttonOpenFile = new System.Windows.Forms.Button();
            this.buttonHelp = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewNums_YNR)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxChart_YNR)).BeginInit();
            this.SuspendLayout();

            this.dataGridViewNums_YNR.AllowUserToAddRows = false;
            this.dataGridViewNums_YNR.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewNums_YNR.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColumnIndex,
            this.ColumnValue});
            this.dataGridViewNums_YNR.Location = new System.Drawing.Point(25, 75);
            this.dataGridViewNums_YNR.Name = "dataGridViewNums_YNR";
            this.dataGridViewNums_YNR.ReadOnly = true;
            this.dataGridViewNums_YNR.Size = new System.Drawing.Size(220, 320);

            this.ColumnIndex.HeaderText = "№";
            this.ColumnIndex.Name = "ColumnIndex";
            this.ColumnIndex.ReadOnly = true;
            this.ColumnIndex.Width = 60;

            this.ColumnValue.HeaderText = "Значение";
            this.ColumnValue.Name = "ColumnValue";
            this.ColumnValue.ReadOnly = true;
            this.ColumnValue.Width = 110;

            this.pictureBoxChart_YNR.BackColor = System.Drawing.Color.White;
            this.pictureBoxChart_YNR.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBoxChart_YNR.Location = new System.Drawing.Point(265, 75);
            this.pictureBoxChart_YNR.Name = "pictureBoxChart_YNR";
            this.pictureBoxChart_YNR.Size = new System.Drawing.Size(420, 320);
            this.pictureBoxChart_YNR.Paint += new System.Windows.Forms.PaintEventHandler(this.pictureBoxChart_YNR_Paint);

            this.buttonDone.Location = new System.Drawing.Point(25, 22);
            this.buttonDone.Name = "buttonDone";
            this.buttonDone.Size = new System.Drawing.Size(140, 35);
            this.buttonDone.Text = "Выполнить";
            this.buttonDone.UseVisualStyleBackColor = true;
            this.buttonDone.Click += new System.EventHandler(this.buttonDone_Click);

            this.buttonOpenFile.Location = new System.Drawing.Point(180, 22);
            this.buttonOpenFile.Name = "buttonOpenFile";
            this.buttonOpenFile.Size = new System.Drawing.Size(140, 35);
            this.buttonOpenFile.Text = "Открыть файл";
            this.buttonOpenFile.UseVisualStyleBackColor = true;
            this.buttonOpenFile.Click += new System.EventHandler(this.buttonOpenFile_Click);

            this.buttonHelp.Location = new System.Drawing.Point(545, 22);
            this.buttonHelp.Name = "buttonHelp";
            this.buttonHelp.Size = new System.Drawing.Size(140, 35);
            this.buttonHelp.Text = "Справка";
            this.buttonHelp.UseVisualStyleBackColor = true;
            this.buttonHelp.Click += new System.EventHandler(this.buttonHelp_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(710, 420);
            this.Controls.Add(this.buttonHelp);
            this.Controls.Add(this.buttonOpenFile);
            this.Controls.Add(this.buttonDone);
            this.Controls.Add(this.pictureBoxChart_YNR);
            this.Controls.Add(this.dataGridViewNums_YNR);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Спринт 6 | Таск 5 | Вариант 27 | Ялалов Н. Р.";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewNums_YNR)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxChart_YNR)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
