using System;
using System.Collections.Generic;
using System.Text;

namespace CodeStepByStepParameters
{
    internal class GetFirstDigit
    {
        public static void Main()
        {
            Console.WriteLine(GetFirstDigitMethod(1234));
        }

        public static int GetFirstDigitMethod(int num)
        {
            while ( (num / 10) > 0)
            {
                num = num / 10;
            }

            return num;
        }
    
    }
}
