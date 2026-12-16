using System;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.YalalovNR.Sprint6.Task3.V5.Lib
{
    public class DataService : ISprint6Task3V5
    {
        public int[,] Calculate(int[,] matrix)
        {
            int rows = matrix.GetLength(0); 
            int[] col = new int[rows];       
            for (int i = 0; i < rows; i++)
            {
                col[i] = matrix[i, 2];
            }
            Array.Sort(col);

           
            for (int i = 0; i < rows; i++)
            {
                matrix[i, 2] = col[i];
            }

            return matrix;
        }
    }
}
