using System;
using System.Collections.Generic;
using System.Text;

namespace StepByStepBasics
{
    internal class PercentageGrade
    {
        public static void Main()
        {
            int percent = Convert.ToInt32(Console.ReadLine());

            if (percent >= 90)
            {
                Console.WriteLine("A");
            }
            else if (percent >= 80)
            {
                Console.WriteLine("B");
            }
            else if (percent >= 70)
            {
                Console.WriteLine("C");
            }
            else if (percent >= 60)
            {
                Console.WriteLine("D");
            }
            else
            {
                Console.WriteLine("F");
            }
        }
    }
}
