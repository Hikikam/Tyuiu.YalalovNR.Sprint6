using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Tyuiu.YalalovNR.Sprint6.Task4.V14.Lib;

namespace Tyuiu.YalalovNR.Sprint6.Task4.V14
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        DataService ds = new DataService();
        double[] valueArray;
        int startStep;
        int stopStep;

        private void buttonDone_Click(object sender, EventArgs e)
        {
            try
            {
                startStep = Convert.ToInt32(textBoxStart_YNR.Text);
                stopStep = Convert.ToInt32(textBoxStop_YNR.Text);

                int len = ds.GetMassFunction(startStep, stopStep).Length;
                valueArray = new double[len];
                valueArray = ds.GetMassFunction(startStep, stopStep);

                textBoxResult_YNR.Text = "";
                int currentX = startStep;

                for (int i = 0; i <= len - 1; i++)
                {
                    textBoxResult_YNR.AppendText(Convert.ToString(valueArray[i]) + Environment.NewLine);
                    currentX++;
                }

                pictureBoxChart_YNR.Invalidate();
            }
            catch
            {
                MessageBox.Show("Введены неверные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void pictureBoxChart_YNR_Paint(object sender, PaintEventArgs e)
        {
            if (valueArray == null || valueArray.Length < 2)
            {
                return;
            }

            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            int pad = 35;
            int w = pictureBoxChart_YNR.Width - 2 * pad;
            int h = pictureBoxChart_YNR.Height - 2 * pad;

            double minY = valueArray.Min();
            double maxY = valueArray.Max();
            if (maxY == minY)
            {
                maxY += 1;
                minY -= 1;
            }

            Pen axisPen = new Pen(Color.Gray, 1);
            g.DrawRectangle(axisPen, pad, pad, w, h);

            if (minY < 0 && maxY > 0)
            {
                float zeroY = (float)(pad + h * (maxY / (maxY - minY)));
                g.DrawLine(axisPen, pad, zeroY, pad + w, zeroY);
            }

            if (startStep < 0 && stopStep > 0)
            {
                float zeroX = (float)(pad + w * ((double)-startStep / (stopStep - startStep)));
                g.DrawLine(axisPen, zeroX, pad, zeroX, pad + h);
            }

            PointF[] points = new PointF[valueArray.Length];
            for (int i = 0; i < valueArray.Length; i++)
            {
                float px = pad + (float)i / (valueArray.Length - 1) * w;
                float py = pad + (float)((maxY - valueArray[i]) / (maxY - minY) * h);
                points[i] = new PointF(px, py);
            }

            Pen graphPen = new Pen(Color.Blue, 2);
            g.DrawLines(graphPen, points);

            Font font = new Font("Arial", 8);
            g.DrawString(maxY.ToString("F1"), font, Brushes.Black, 2, pad - 6);
            g.DrawString(minY.ToString("F1"), font, Brushes.Black, 2, pad + h - 6);
            g.DrawString(startStep.ToString(), font, Brushes.Black, pad - 6, pad + h + 4);
            g.DrawString(stopStep.ToString(), font, Brushes.Black, pad + w - 10, pad + h + 4);
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            try
            {
                string path = Path.Combine(Path.GetTempPath(), "OutPutFileTask4V14.txt");
                File.WriteAllText(path, textBoxResult_YNR.Text);

                DialogResult dialogResult = MessageBox.Show("Файл " + path + " сохранён успешно!\nОткрыть его в блокноте?", "Сообщение", MessageBoxButtons.YesNo, MessageBoxIcon.Information);

                if (dialogResult == DialogResult.Yes)
                {
                    System.Diagnostics.Process txt = new System.Diagnostics.Process();
                    txt.StartInfo.FileName = "notepad.exe";
                    txt.StartInfo.Arguments = path;
                    txt.Start();
                }
            }
            catch
            {
                MessageBox.Show("Сбой при сохранении файла", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonHelp_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 4 выполнил студент группы ИБКСБ-26-1 Ялалов Н. Р.", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
