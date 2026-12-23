using System;
using System.Collections.Generic;
using System.Text;

namespace CodeStepByStepParameters
{
    internal class Factorial
    {
        public static void Main()
        {
            Console.Write(FactorialMethod(4));
        }

        public static int FactorialMethod(int n)
        {
            int factorial = 0;
            for(int i = 1; i <n; i++)
            {
                factorial = i * (i + 1);
            }

            return factorial;
        }
    }
}
