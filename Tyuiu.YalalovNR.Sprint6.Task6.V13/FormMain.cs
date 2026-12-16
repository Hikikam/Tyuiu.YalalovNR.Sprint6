using System;
using System.IO;
using System.Windows.Forms;
using Tyuiu.YalalovNR.Sprint6.Task6.V13.Lib;

namespace Tyuiu.YalalovNR.Sprint6.Task6.V13
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        string openFilePath;
        DataService ds = new DataService();

        private void buttonOpenFile_Click(object sender, EventArgs e)
        {
            if (openFileDialogTask_YNR.ShowDialog() == DialogResult.OK)
            {
                openFilePath = openFileDialogTask_YNR.FileName;
                textBoxIn_YNR.Text = File.ReadAllText(openFilePath);
                buttonDone.Enabled = true;
            }
        }

        private void buttonDone_Click(object sender, EventArgs e)
        {
            textBoxOut_YNR.Text = ds.CollectTextFromFile(openFilePath);
        }

        private void buttonHelp_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 6 выполнил студент группы ... Ялалов Н. Р.", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
