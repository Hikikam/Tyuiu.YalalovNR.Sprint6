using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Tyuiu.YalalovNR.Sprint6.Task5.V27.Lib;

namespace Tyuiu.YalalovNR.Sprint6.Task5.V27
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        DataService ds = new DataService();
        string path = @"C:\DataSprint6\InPutFileTask5V27.txt";
        double[] numsMass;

        private void buttonDone_Click(object sender, EventArgs e)
        {
            dataGridViewNums_YNR.Rows.Clear();
            numsMass = ds.LoadFromDataFile(path);

            for (int i = 0; i < numsMass.Length; i++)
            {
                dataGridViewNums_YNR.Rows.Add(Convert.ToString(i), Convert.ToString(numsMass[i]));
            }

            pictureBoxChart_YNR.Invalidate();
        }

        private void pictureBoxChart_YNR_Paint(object sender, PaintEventArgs e)
        {
            if (numsMass == null || numsMass.Length == 0)
            {
                return;
            }

            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            int pad = 35;
            int w = pictureBoxChart_YNR.Width - 2 * pad;
            int h = pictureBoxChart_YNR.Height - 2 * pad;

            double minY = Math.Min(0, numsMass.Min());
            double maxY = Math.Max(0, numsMass.Max());
            if (maxY == minY)
            {
                maxY += 1;
            }

            Pen axisPen = new Pen(Color.Gray, 1);
            g.DrawRectangle(axisPen, pad, pad, w, h);

            float zeroY = (float)(pad + h * (maxY / (maxY - minY)));
            g.DrawLine(axisPen, pad, zeroY, pad + w, zeroY);

            float step = (float)w / numsMass.Length;
            float barW = step * 0.6f;

            for (int i = 0; i < numsMass.Length; i++)
            {
                float x = pad + i * step + (step - barW) / 2;
                float valY = (float)(pad + h * ((maxY - numsMass[i]) / (maxY - minY)));

                float top = Math.Min(zeroY, valY);
                float barH = Math.Max(2, Math.Abs(zeroY - valY));

                g.FillRectangle(Brushes.SteelBlue, x, top, barW, barH);
            }

            Font font = new Font("Arial", 8);
            g.DrawString(maxY.ToString("F1"), font, Brushes.Black, 2, pad - 6);
            g.DrawString(minY.ToString("F1"), font, Brushes.Black, 2, pad + h - 6);
        }

        private void buttonOpenFile_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process txt = new System.Diagnostics.Process();
            txt.StartInfo.FileName = "notepad.exe";
            txt.StartInfo.Arguments = path;
            txt.Start();
        }

        private void buttonHelp_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 5 выполнил студент группы <ИБКСБ-26-1> Ялалов Н. Р.", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
