using System;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.YalalovNR.Sprint6.Task4.V14.Lib
{
    public class DataService : ISprint6Task4V14
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int len = stopValue - startValue + 1;
            double[] res = new double[len];
            int index = 0;

            for (int x = startValue; x <= stopValue; x++)
            {
                double znam = Math.Sin(x) + 1;

                if (znam == 0)
                {
                    res[index] = 0;
                }
                else
                {
                    double y = 2 * x - 4 + (2 * x - 1) / znam;
                    res[index] = Math.Round(y, 2);
                }
                index++;
            }

            return res;
        }
    }
}
