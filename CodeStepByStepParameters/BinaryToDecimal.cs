using System;
using System.Collections.Generic;
using System.Text;

namespace CodeStepByStepParameters
{
    internal class BinaryToDecimal
    {
        public static void Main()
        {
            Console.Write(BinaryToDecimalMethod(0000001));
        }

        public static int BinaryToDecimalMethod (int n)
        {
            int decRep = 0;
            int current = 0;

            while(n > 0)
            {
                current = n % 10;
                decRep += (int)Math.Pow(current, 2);
            }

            return decRep;
        }
    }
}
