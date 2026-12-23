using System;
using System.Collections.Generic;
using System.Text;

namespace CodeStepByStepParameters
{
    internal class FactorCount
    {
        public static void Main()
        {
            int n = 24;
            Console.Write("The factors of {0} are {1}.", n, FactorCountMethod(n));
        }

        public static int FactorCountMethod(int n)
        {
            int factor = 1; // Number of factors, counting self as first factor
            int count = 1;

            while(factor < n)
            {
                if(n % factor == 0)
                {
                    count++;
                }

                factor++;
            }

            return count;
        }
    }
}
