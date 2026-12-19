using System;
using System.Collections.Generic;
using System.Text;

namespace StepByStepBasics
{
    internal class InchesToCentimeters
    {
        public static void Main()
        {
            int feet = 0;
            int inches = 0;
            double centimeters = 0;

            Console.WriteLine("This program converts feet and inches to centimeters");

            Console.Write("Enter the number of feet: ");
            feet = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter the number of inches: ");
            inches = Convert.ToInt32(Console.ReadLine());

            centimeters = (feet * 12 + inches) * 2.54;
            Console.WriteLine("{0} ft {1} in = {2:F2} cm", feet, inches, centimeters);
        }
    }
}
