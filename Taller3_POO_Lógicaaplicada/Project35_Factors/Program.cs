using System;

namespace Project35_Factors
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Ingrese el número a descomponer: ");
            string input = Console.ReadLine();

            if (int.TryParse(input, out int validNumber))
            {
                Factorizer myApp = new Factorizer(validNumber);
                myApp.Decompose();
            }

            Console.WriteLine("\nPRESS ENTER TO EXIT");
            Console.ReadLine();
        }
    }
}