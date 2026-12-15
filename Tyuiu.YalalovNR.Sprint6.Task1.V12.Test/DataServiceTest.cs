using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.YalalovNR.Sprint6.Task1.V12.Lib;

namespace Tyuiu.YalalovNR.Sprint6.Task1.V12.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMassFunction()
        {
            DataService ds = new DataService();

            int startValue = -5;
            int stopValue = 5;

            double[] res = ds.GetMassFunction(startValue, stopValue);

            double[] wait = new double[11];
            wait[0] = -8.86;
            wait[1] = -7.19;
            wait[2] = -6.14;
            wait[3] = -4.76;
            wait[4] = -2.33;
            wait[5] = 1.00;
            wait[6] = 4.38;
            wait[7] = 0.00;
            wait[8] = 6.13;
            wait[9] = 7.07;
            wait[10] = 8.61;

            CollectionAssert.AreEqual(wait, res);
        }
    }
}
