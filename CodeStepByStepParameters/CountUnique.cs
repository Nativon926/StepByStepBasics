using System;
using System.Collections.Generic;
using System.Text;

namespace CodeStepByStepParameters
{
    internal class CountUnique
    {
        public static void Main()
        {
            Console.Write("The number of unique integers is {0}", CountUniqueMethod(3, 3, 3));
        }

        public static int CountUniqueMethod(int a, int b, int c)
        {
            int count = 3;
            if( a == b && a == c)
            {
                count = 1;
                return count;
            }
            if(a == b)
            {
                count--;
            }
            if(a == c)
            {
                count--;
            }
            if(b == c)
            {
                count--;
            }

            return count;
        }
    }
}
