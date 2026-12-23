using System;
using System.Collections.Generic;
using System.Text;

namespace CodeStepByStepParameters
{
    internal class Factorial
    {
        public static void Main()
        {
            Console.Write(FactorialMethod(11));
        }

        public static int FactorialMethod(int n)
        {
            int total = n;

            if (n == 0)
            {
                total = 1;
            }

            while (n > 1)
            {
                total = total * (n - 1);
                n = n - 1;
            }

            return total;
        }
    }
}
