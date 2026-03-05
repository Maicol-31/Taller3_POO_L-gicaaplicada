using System;

namespace Project30_MatrixOperations
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter matrix order (N): ");
            int n = int.Parse(Console.ReadLine());

            MatrixProcessor processor = new MatrixProcessor(n);
            processor.CalculateMatrix();

            Console.WriteLine("");
            Console.WriteLine("PRESS ENTER TO EXIT");
            Console.ReadLine();
        }
    }
}