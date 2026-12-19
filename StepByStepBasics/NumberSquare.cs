using System;
using System.Collections.Generic;
using System.Text;

namespace StepByStepBasics
{
    internal class NumberSquare
    {
        public static void Main()
        {
            NumberSquareMethod(1, 5);
        }

        // Prints the numbers from min to max, inclusive, on one line
        // Then moves to the next line from min + 1 to max.
        // Creating a square of numbers.
        public static void NumberSquareMethod(int min, int max)
        {
            for (int row = min; row <= max; row++)
            {
                for (int num = row; num <= max; num++)
                {
                    Console.Write(num);
                }
                for(int num = min; num < row; num++)
                {
                    Console.Write(num);
                }
                Console.WriteLine();
            }
        }
    }
}
