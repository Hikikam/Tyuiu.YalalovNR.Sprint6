using System;
using System.IO;
using System.Windows.Forms;
using Tyuiu.YalalovNR.Sprint6.Task7.V12.Lib;

namespace Tyuiu.YalalovNR.Sprint6.Task7.V12
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        static int rows;
        static int columns;
        static string openFilePath;
        DataService ds = new DataService();

        public static int[,] LoadFromFileData(string filePath)
        {
            string fileData = File.ReadAllText(filePath);
            fileData = fileData.Replace('\n', '\r');
            string[] lines = fileData.Split(new char[] { '\r' }, StringSplitOptions.RemoveEmptyEntries);

            rows = lines.Length;
            columns = lines[0].Split(';').Length;

            int[,] arrayValues = new int[rows, columns];

            for (int r = 0; r < rows; r++)
            {
                string[] lineValues = lines[r].Split(';');
                for (int c = 0; c < columns; c++)
                {
                    arrayValues[r, c] = Convert.ToInt32(lineValues[c]);
                }
            }

            return arrayValues;
        }

        private void buttonOpenFile_Click(object sender, EventArgs e)
        {
            if (openFileDialogTask.ShowDialog() == DialogResult.OK)
            {
                openFilePath = openFileDialogTask.FileName;

                int[,] arrayValues = LoadFromFileData(openFilePath);

                dataGridViewIn.ColumnCount = columns;
                dataGridViewIn.RowCount = rows;
                dataGridViewOut.ColumnCount = columns;
                dataGridViewOut.RowCount = rows;

                for (int i = 0; i < columns; i++)
                {
                    dataGridViewIn.Columns[i].Width = 40;
                    dataGridViewOut.Columns[i].Width = 40;
                }

                for (int r = 0; r < rows; r++)
                {
                    for (int c = 0; c < columns; c++)
                    {
                        dataGridViewIn.Rows[r].Cells[c].Value = arrayValues[r, c];
                    }
                }

                buttonDone.Enabled = true;
            }
        }

        private void buttonDone_Click(object sender, EventArgs e)
        {
            int[,] arrayValues = ds.GetMatrix(openFilePath);

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < columns; c++)
                {
                    dataGridViewOut.Rows[r].Cells[c].Value = arrayValues[r, c];
                }
            }

            buttonSaveFile.Enabled = true;
        }

        private void buttonSaveFile_Click(object sender, EventArgs e)
        {
            if (saveFileDialogMatrix.ShowDialog() == DialogResult.OK)
            {
                string path = saveFileDialogMatrix.FileName;

                if (File.Exists(path))
                {
                    File.Delete(path);
                }

                string str = "";
                for (int i = 0; i < rows; i++)
                {
                    for (int j = 0; j < columns; j++)
                    {
                        if (j != columns - 1)
                        {
                            str += dataGridViewOut.Rows[i].Cells[j].Value + ";";
                        }
                        else
                        {
                            str += dataGridViewOut.Rows[i].Cells[j].Value;
                        }
                    }
                    File.AppendAllText(path, str + Environment.NewLine);
                    str = "";
                }
            }
        }

        private void buttonHelp_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 7 выполнил студент группы ИБКСБ-26-1 Ялалов Н. Р.", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
