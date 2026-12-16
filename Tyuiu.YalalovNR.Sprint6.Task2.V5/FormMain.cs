using System;
using System.Windows.Forms;
using Tyuiu.YalalovNR.Sprint6.Task2.V5.Lib;

namespace Tyuiu.YalalovNR.Sprint6.Task2.V5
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
                int start = Convert.ToInt32(textBoxStart_YNR.Text); 
                int stop = Convert.ToInt32(textBoxStop_YNR.Text);  

                double[] values = ds.GetMassFunction(start, stop);  

                dataGridViewFunction_YNR.Rows.Clear(); 

                for (int i = 0; i < values.Length; i++)
                {
                    
                    dataGridViewFunction_YNR.Rows.Add(Convert.ToString(start), Convert.ToString(values[i]));
                    start++;
                }
            }
            catch
            {
                MessageBox.Show("Введены неверные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonHelp_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 2 выполнил студент группы ИБКСБ-26-1 Ялалов Н. Р.", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
