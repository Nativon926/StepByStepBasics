using System;
using System.Collections.Generic;
using System.Text;

namespace CodeStepByStepLoops
{
    internal class NumberLoops2
    {
        public static void Main()
        {
            for (int i = 1; i < 6; i++)
            {
                for (int j = (5 - i); j > 0; j--)
                {
                    Console.Write(".");
                }
                for (int j = 0; j < i; j++)
                {
                    Console.Write(i);
                }


                Console.WriteLine();

            }
        }
    }
}
