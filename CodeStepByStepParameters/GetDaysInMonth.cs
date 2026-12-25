using System;
using System.Collections.Generic;
using System.Text;

namespace CodeStepByStepParameters
{
    internal class GetDaysInMonth
    {
        public static void Main()
        {
            int a = 10;
            int b = 4;
            int c = a + b;

            int d = Mystery(a, b, c);
            b--;
            c = Mystery(c, d, a);
            Mystery(a, c, b);
            Console.WriteLine(a + " " + b + " " + c + " " + d);
        }

        public static int Mystery(int b, int c, int a)
        {
            c++;
            Console.WriteLine(c + " " + a + " " + b);
            return a + 2;
        }
        

        public static int GetDaysInMonthMethod(int month)
        {
            int days = 31;

            if(month == 2)
            {
                days= 28;
            }
            else if(month == 4 || month == 6 || month == 9 || month == 11)
            {
                days = 30;
            }

            return days;

        }
    }
}
