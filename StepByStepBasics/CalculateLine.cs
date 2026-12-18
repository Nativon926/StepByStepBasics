using System;
using System.Collections.Generic;
using System.Text;

namespace StepByStepBasics
{
    internal class CalculateLine
    {
        public static void Main()
        {
            double slope = 0;
            double yIntercept = 0;
            double x = 0;

            System.Console.WriteLine("This program calculates y coordinates for a line.");
            System.Console.Write("Enter slope (m): ");
            slope = Convert.ToDouble(System.Console.ReadLine());
            System.Console.Write("Enter intercept (b): ");
            yIntercept = Convert.ToDouble(System.Console.ReadLine());
            System.Console.Write("Enter x: ");
            x = Convert.ToDouble(System.Console.ReadLine());
            while (x != -1)
            {
                System.Console.WriteLine("f({0}) = {1}", x, (slope * x + yIntercept));
                System.Console.Write("Enter x: ");
                x = Convert.ToDouble(System.Console.ReadLine());
            }
        }
    }
}