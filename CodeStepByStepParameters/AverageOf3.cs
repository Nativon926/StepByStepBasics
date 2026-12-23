using System;
using System.Collections.Generic;
using System.Text;

namespace CodeStepByStepParameters
{
    internal class AverageOf3
    {
        public static void Main()
        {
            Console.Write(AverageOf3Method(4, 7, 13));
        }

        public static double AverageOf3Method (int n1, int n2, int n3)
        {
            return ((n1 + n2 + n3) / 3);
        }
    }
}
