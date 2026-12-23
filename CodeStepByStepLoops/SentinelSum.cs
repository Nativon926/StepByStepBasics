using System;
using System.Collections.Generic;
using System.Text;

namespace CodeStepByStepLoops
{
    internal class SentinelSum
    {
        public static void Main()
        {
            int sum = 0;
            int n = 0;

            Console.Write("Type a number: ");
            n = Convert.ToInt32(Console.ReadLine());

            while(n != -1)
            {
                sum += n;
                Console.Write("Type a number: ");
                n = Convert.ToInt32(Console.ReadLine());
            }

            Console.Write("Sum is {0}", sum);
        }
    }
}
