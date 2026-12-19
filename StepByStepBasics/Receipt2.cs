using System;
using System.Collections.Generic;
using System.Text;

namespace StepByStepBasics
{
    internal class Receipt2
    {
        public static void Main()
        {
            double subtotal = 0;

            Console.WriteLine("What was the meal cost? ");
            subtotal = Convert.ToDouble(Console.ReadLine());

            double tax = subtotal * .08;
            double tip = subtotal * .15;
            double total = subtotal + tax + tip;

            Console.WriteLine("Subtotal: ${0:F2}", subtotal);
            Console.WriteLine("Tax: ${0:F2}", tax);
            Console.WriteLine("Tip: ${0:F2}", tip);
            Console.WriteLine("Total: ${0:F2}", total);
        }
    }
}
