using System;

namespace Project35_Factors
{
    public class Factorizer
    {
        private int number;

        public Factorizer(int inputNumber)
        {
            number = inputNumber;
        }

        public void Decompose()
        {
            int temp = number;
            int divisor = 2;
            string result = number + " = ";

            while (temp > 1)
            {
                while (temp % divisor == 0)
                {
                    result += divisor;
                    temp = temp / divisor;

                    if (temp > 1)
                    {
                        result += " x ";
                    }
                }
                divisor++;
            }
            Console.WriteLine(result);
        }
    }
}
