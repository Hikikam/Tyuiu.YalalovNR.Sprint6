using System;
using System.Windows.Forms;

namespace Tyuiu.YalalovNR.Sprint6.Task2.V5
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new FormMain());
        }
    }
}
