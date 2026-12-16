using System;
using System.Windows.Forms;
using Tyuiu.YalalovNR.Sprint6.Task1.V12.Lib;

namespace Tyuiu.YalalovNR.Sprint6.Task1.V12
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private void buttonDone_Click(object sender, EventArgs e)
        {
            DataService ds = new DataService();
            try
            {
                int startStep = Convert.ToInt32(textBoxStart_YNR.Text);
                int stopStep = Convert.ToInt32(textBoxStop_YNR.Text);

                int len = ds.GetMassFunction(startStep, stopStep).Length;
                double[] valueArray = new double[len];
                valueArray = ds.GetMassFunction(startStep, stopStep);

                textBoxResult_YNR.Text = "";
                textBoxResult_YNR.AppendText("+----------+----------+" + Environment.NewLine);
                textBoxResult_YNR.AppendText("|    X     |   f(x)   |" + Environment.NewLine);
                textBoxResult_YNR.AppendText("+----------+----------+" + Environment.NewLine);

                string strLine;
                for (int i = 0; i <= len - 1; i++)
                {
                    strLine = String.Format("|{0,5:d}     |  {1, 6:f2}  |", startStep, valueArray[i]);
                    textBoxResult_YNR.AppendText(strLine + Environment.NewLine);
                    startStep++;
                }

                textBoxResult_YNR.AppendText("+----------+----------+" + Environment.NewLine);
            }
            catch
            {
                MessageBox.Show("Введены неверные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonHelp_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 1 выполнил студент группы ИБКСБ-26-1 Ялалов Н. Р.", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
