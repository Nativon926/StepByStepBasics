using System;
using System.Collections.Generic;
using System.Text;

namespace CodeStepByStepParameters
{
    internal class GetDaysInMonth
    {
        public static void Main()
        {
            Console.WriteLine(GetDaysInMonthMethod(9));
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
