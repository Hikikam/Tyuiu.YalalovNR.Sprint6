using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.YalalovNR.Sprint6.Task4.V14.Lib;

namespace Tyuiu.YalalovNR.Sprint6.Task4.V14.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMassFunction()
        {
            DataService ds = new DataService();
            double[] res = ds.GetMassFunction(-5, 5);

            double[] wait = { -19.62, -17.12, -18.15, -63.13, -24.92, -5.00, -1.46, 1.57, 6.38, 32.78, 225.11 };

            CollectionAssert.AreEqual(wait, res);
        }
    }
}
