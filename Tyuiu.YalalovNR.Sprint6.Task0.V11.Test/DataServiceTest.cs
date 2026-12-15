using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.YalalovNR.Sprint6.Task0.V11.Lib;

namespace Tyuiu.YalalovNR.Sprint6.Task0.V11.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            DataService ds = new DataService();
            double res = ds.Calculate(2);
            double wait = 18.4;
            Assert.AreEqual(wait, res);
        }
    }
}
