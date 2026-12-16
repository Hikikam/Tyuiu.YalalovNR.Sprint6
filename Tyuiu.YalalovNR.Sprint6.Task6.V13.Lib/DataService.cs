using System;
using System.IO;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.YalalovNR.Sprint6.Task6.V13.Lib
{
    public class DataServiceTest : ISprint6Task6V13
    {
        public string CollectTextFromFile(string path)
        {
            string resStr = "";

            using (StreamReader reader = new StreamReader(path))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    string[] words = line.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                    if (words.Length >= 2)
                    {
                        resStr += words[words.Length - 2] + " ";
                    }
                }
            }

            return resStr.Trim();
        }
    }
}
