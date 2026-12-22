using System;
using System.Collections.Generic;
using System.Text;

namespace CodeStepByStepLoops
{
    internal class NumberLoops1
    {
        public static void Main()
        {
            for(int i = 1; i < 6; i++)
            {
                for(int j = 0; j < i; j++)
                {
                    Console.Write(i);
                }
                Console.WriteLine();
            }
        }
    }
}
