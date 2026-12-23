using System;
using System.Collections.Generic;
using System.Text;

namespace CodeStepByStepLoops
{
    internal class FlipCoinThreeHeads
    {
        public static void Main()
        {
            int hCount = 0;
            long roll = 0;
            var rand = new Random();

            while (hCount < 3)
            {
                roll = rand.Next(2);
                if (roll == 0)
                {
                    Console.Write("H ");
                    hCount++;
                }
                if (roll == 1)
                {
                    Console.Write("T ");
                    hCount = 0;
                }

            }
            Console.WriteLine();
            Console.WriteLine("Three heads in a row!");
        }
    }
}
