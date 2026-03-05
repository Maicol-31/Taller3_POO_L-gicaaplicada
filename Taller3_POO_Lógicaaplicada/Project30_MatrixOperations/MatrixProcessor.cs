using System;

namespace Project30_MatrixOperations
{
    public class MatrixProcessor
    {
        private int n;
        private int[,] matrix;

        public MatrixProcessor(int order)
        {
            if (order <= 0)
            {
                n = 5;
            }
            else
            {
                n = order;
            }
            matrix = new int[n, n];
        }

        public void CalculateMatrix()
        {
            int sum = 0;
            int max = -999;
            int min = 999;

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    matrix[i, j] = (i + 1) - j;
                    sum = sum + matrix[i, j];

                    if (matrix[i, j] > max) max = matrix[i, j];
                    if (matrix[i, j] < min) min = matrix[i, j];
                }
            }

            PrintResults(sum, max, min);
        }

        private void PrintResults(int sum, int max, int min)
        {
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    Console.Write(matrix[i, j] + "\t");
                }
                Console.WriteLine();
            }

            Console.WriteLine("");
            Console.WriteLine("The sum is: " + sum);
            Console.WriteLine("The maximum value is: " + max);
            Console.WriteLine("The minimum value is: " + min);
        }
    }
}
