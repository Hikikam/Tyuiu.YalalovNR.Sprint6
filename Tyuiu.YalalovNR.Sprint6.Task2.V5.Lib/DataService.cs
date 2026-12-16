using System;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.YalalovNR.Sprint6.Task2.V5.Lib
{
    public class DataService : ISprint6Task2V5
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int len = stopValue - startValue + 1;
            double[] res = new double[len];       
            int index = 0;

            for (int x = startValue; x <= stopValue; x++)
            {
                double znam = Math.Cos(x) - 2 * x;

                if (znam == 0) 
                {
                    res[index] = 0;
                }
                else
                {
                    double y = (2 * x - 3) / znam + 5 * x - 6;
                    res[index] = Math.Round(y, 2);
                }
                index++;
            }

            return res;
        }
    }
}
