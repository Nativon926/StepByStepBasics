using System;
using System.Collections.Generic;
using System.Text;

namespace CodeStepByStepLoops
{
    internal class FibonacciSequence
    {
        public static void Main()
        {
            Console.WriteLine("This program lists the Fubonacci Sequence.");
            Console.Write("Max value? ");
            int max = Convert.ToInt32(Console.ReadLine());

            // First Two Numbers of sequence, 0 and 1
            int n = 0;
            int n2 = 1;

            do
            {
                // Output n and n1 to the console
                Console.Write("n = {0} & n2 = {1}, ", n, n2);
                // number 2 = number 1 + number 2
                n2 = n + n2;
                n = n2;
                n2 = n + n2;
            } while (n < max);

        }
    }
}
