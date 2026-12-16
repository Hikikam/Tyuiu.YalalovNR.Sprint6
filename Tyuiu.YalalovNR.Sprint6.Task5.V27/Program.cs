using System;
using System.Windows.Forms;

namespace Tyuiu.YalalovNR.Sprint6.Task5.V27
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
