using System;
using System.Collections.Generic;
using System.Text;

namespace CodeStepByStepArrays
{
    internal class GetPercentEvenClass
    {
        public static void Main ()
        {
            int[] testArr = { 6, 4, 9, 11, 5 };
            Console.Write(GetPercentEven(testArr));
        }

        public static double GetPercentEven(int[] a)
        {
            if (a.Length < 1)
            {
                return 0;
            }

            int numerator = 0;

            for(int i =0; i < a.Length; i++)
            {
                if (a[i] % 2 == 0)
                {
                    numerator += 1;
                }
            }

            return ((double)numerator / a.Length) * 100;
        }
    }
}
