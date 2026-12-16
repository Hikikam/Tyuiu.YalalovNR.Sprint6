using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.YalalovNR.Sprint6.Task3.V5.Lib;

namespace Tyuiu.YalalovNR.Sprint6.Task3.V5.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            DataService ds = new DataService();

            int[,] matrix = new int[5, 5] {
                { 30, -20,   7,  -8,   9 },
                { 32,  17, -14,  -7,  33 },
                { 19, -19, -13,  14, -20 },
                { 11,  30,  -1,  26,   6 },
                { 30, -15, -20,  -5,  15 }
            };

            int[,] res = ds.Calculate(matrix);

            int[,] wait = new int[5, 5] {
                { 30, -20, -20,  -8,   9 },
                { 32,  17, -14,  -7,  33 },
                { 19, -19, -13,  14, -20 },
                { 11,  30,  -1,  26,   6 },
                { 30, -15,   7,  -5,  15 }
            };

            CollectionAssert.AreEqual(wait, res);
        }
    }
}
