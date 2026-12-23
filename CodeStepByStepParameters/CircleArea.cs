using System;
using System.Collections.Generic;
using System.Text;

namespace CodeStepByStepParameters
{
    internal class CircleArea
    {
        public static void Main()
        {
            Console.Write(CircleAreaMethod(2.0));
        }

        public static double CircleAreaMethod(double r)
        {
            return Math.PI * Math.Pow(r, 2);
        }
    }
}
