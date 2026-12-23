using System;
using System.Collections.Generic;
using System.Text;

namespace CodeStepByStepParameters
{
    internal class CountDigits
    {
        public static void Main()
        {
            Console.Write(CountDigitsMethod(-1212));
        }

        public static int CountDigitsMethod(int n)
        {
            // Keeps track of number of digits
            int count = 0; // There should be at least one digit?     
            
            // Convert negative inputs to positive to prevent logic breaking
            if(n < 0)
            {
                n *= -1;
            }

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
