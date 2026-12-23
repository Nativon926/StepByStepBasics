using System;
using System.Collections.Generic;
using System.Text;

namespace CodeStepByStepLoops
{
    internal class RollTwoDice
    {
        public static void Main()
        {
            int sum = 0;
            int target = 0;
            var rand = new Random();
            int roll1 = 0;
            int roll2 = 0;

            Console.Write("Desired sum: ");
            target = Convert.ToInt32(Console.ReadLine());

            while(sum != target)
            {
                roll1 = rand.Next(6);
                roll2 = rand.Next(6);
                sum = roll1 + roll2;

                Console.WriteLine("{0} and {1} = {2}", roll1, roll2, sum);
            }
        }
    }
}
