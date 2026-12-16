using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;
using tyuiu.cources.programming.interfaces.Sprint6;
using Tyuiu.YalalovNR.Sprint6.Task6.V13.Lib;

namespace Tyuiu.YalalovNR.Sprint6.Task6.V13.Test
{
    [TestClass]
    public sealed class DataService
    {
        [TestMethod]
        public void ValidCollectTextFromFile()
        {
            string path = @"C:\DataSprint6\InPutFileTask6V13.txt";
            FileInfo fileInfo = new FileInfo(path);
            bool fileExists = fileInfo.Exists;
            bool wait = true;
            Assert.AreEqual(wait, fileExists);
        }
    }
}