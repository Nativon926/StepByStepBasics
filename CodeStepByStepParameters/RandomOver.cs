using System;
using System.Collections.Generic;
using System.Text;

namespace CodeStepByStepParameters
{
    internal class RandomOver
    {
        public static void Main()
        {
            RandomOverMethod(900, 1000);
        }

        public static void RandomOverMethod(int n, int max)
        {
            var rand = new Random();
            int current = rand.Next(max);

            // at least one number should be printed regardless of its amount.
            Console.WriteLine("Random number: {0}", current);
            while(current < n)
            {
                current = rand.Next(max);
                Console.WriteLine("Random number: {0}", current);
            }
        }
    }
}
