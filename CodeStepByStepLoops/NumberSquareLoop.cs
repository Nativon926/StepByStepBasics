using System;
using System.Collections.Generic;
using System.Text;

namespace CodeStepByStepLoops
{
    internal class NumberSquareLoop
    {
        public static void Main()
        {
            Console.Write("Min? ");
            int min = Convert.ToInt32(Console.ReadLine());
            Console.Write("Max? ");
            int max = Convert.ToInt32(Console.ReadLine());


            for (int row = min; row <= max; row++)
            {
                for (int num = row; num <= max; num++)
                {
                    Console.Write(num);
                }
                for (int num = min; num < row; num++)
                {
                    Console.Write(num);
                }
                Console.WriteLine();
            
        }
    }
    }
}
