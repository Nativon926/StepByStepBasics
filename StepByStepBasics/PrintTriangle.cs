using System;
using System.Collections.Generic;
using System.Text;

namespace StepByStepBasics
{
    internal class PrintTriangle
    {
        public static void Main()
        {
            PrintTriangleMethod();
        }

        public static void PrintTriangleMethod()
        {
            for (int row = 1; row <= 6; row++)
            {
                for(int col = 1; col <= row; col++)
                {
                    Console.Write("#");
                }
                Console.WriteLine();
            }
        }
    }
}
