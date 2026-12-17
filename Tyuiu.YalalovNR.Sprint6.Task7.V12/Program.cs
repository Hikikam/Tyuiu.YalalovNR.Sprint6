using System;
using System.Windows.Forms;

namespace Tyuiu.YalalovNR.Sprint6.Task7.V12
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
