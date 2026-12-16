using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.YalalovNR.Sprint6.Task2.V5.Lib;

namespace Tyuiu.YalalovNR.Sprint6.Task2.V5.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMassFunction()
        {
            DataService ds = new DataService();
            double[] res = ds.GetMassFunction(-5, 5);

            double[] wait = { -32.26, -27.50, -22.80, -17.95, -12.97, -9.00, -0.31, 3.77, 8.57, 13.42, 18.28 };

            CollectionAssert.AreEqual(wait, res);
        }
    }
}
