using System;
using System.Collections.Generic;
using System.Text;

namespace CodeStepByStepParameters
{
    internal class CountDigits
    {
        public static void Main()
        {
            Console.Write(CountDigitsMethod(12));
        }

        public static int CountDigitsMethod(int n)
        {
            // Keeps track of number of digits
            int count = 0; // There should be at least one digit?     

            // while n hasn't reached the "end"
            while(n > 0)
            {
                count++;
                n = n / 10;

            }

            return count;
        }
    } 
}
