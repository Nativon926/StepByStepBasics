using System;
using System.Collections.Generic;
using System.Text;

namespace CodeStepByStepParameters
{
    internal class DaysInMonth
    {
        public static void Main()
        {
            Console.Write(DaysInMonthMethod(6));
        }

        public static int DaysInMonthMethod(int m)
        {
            int d = 30;

            if(m == 1 || m == 3 || m == 5 || m == 7 || m == 8 || m == 10 || m == 12)
            {
                d = 31;
            }
            if (m == 2)
            {
                d = 28;
            }

            return d;
        }
    }
}
