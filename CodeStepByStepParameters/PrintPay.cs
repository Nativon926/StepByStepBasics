using System;
using System.Collections.Generic;
using System.Text;

namespace CodeStepByStepParameters
{
    internal class PrintPay
    {
        public static void Main()
        {
            PrintPayMethod(10.0, 11);
        }

        public static void PrintPayMethod(double salary, int hours)
        {
            double pay = 0;
            int overtime = 0;

            Console.WriteLine("Hours worked: {0}", hours);
            if(hours > 8)
            {
                overtime = hours - 8;
                pay = (salary * 1.5) * overtime;
                hours = 8;
            }

            pay = pay + (salary * hours);
            Console.Write("Pay earned: ${0:F2}", pay);
        }
    }
}
