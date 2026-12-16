using System;
using System.Windows.Forms;
using Tyuiu.YalalovNR.Sprint6.Task3.V5.Lib;

namespace Tyuiu.YalalovNR.Sprint6.Task3.V5
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        DataService ds = new DataService();

     
        int[,] matrix = new int[5, 5] {
            { 30, -20,   7,  -8,   9 },
            { 32,  17, -14,  -7,  33 },
            { 19, -19, -13,  14, -20 },
            { 11,  30,  -1,  26,   6 },
            { 30, -15, -20,  -5,  15 }
        };

       
        private void FormMain_Load(object sender, EventArgs e)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            dataGridViewMatrix_YNR.ColumnCount = cols;
            dataGridViewMatrix_YNR.RowCount = rows;

            for (int i = 0; i < cols; i++)
            {
                dataGridViewMatrix_YNR.Columns[i].Width = 55;
            }

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    dataGridViewMatrix_YNR.Rows[i].Cells[j].Value = Convert.ToString(matrix[i, j]);
                }
            }
        }

        
        private void buttonDone_Click(object sender, EventArgs e)
        {
            int[,] res = ds.Calculate(matrix);

            int rows = res.GetLength(0);
            int cols = res.GetLength(1);

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    dataGridViewMatrix_YNR.Rows[i].Cells[j].Value = Convert.ToString(res[i, j]);
                }
            }
        }

        private void buttonHelp_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 3 выполнил студент группы ИБКСБ-26-1 Ялалов Н. Р.", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
