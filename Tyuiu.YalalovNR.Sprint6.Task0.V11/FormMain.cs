using System;
using System.Windows.Forms;
using Tyuiu.YalalovNR.Sprint6.Task0.V11.Lib;

namespace Tyuiu.YalalovNR.Sprint6.Task0.V11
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
                textBoxResult_YNR.Text = Convert.ToString(ds.Calculate(Convert.ToInt32(textBoxVarX_YNR.Text)));
            }
            catch
            {
                MessageBox.Show("Введены неверные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void textBoxVarX_YNR_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar <= 47 || e.KeyChar >= 58) && (e.KeyChar != ',') && (e.KeyChar != 8))
            {
                e.Handled = true;
            }
        }

        private void buttonHelp_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 0 выполнил студент группы ИБКСБ-26-1 Ялалов Н. Р.", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
