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
            Console.Write("{0}, {1}, ", n, n2);

            // Should be 1
            n = n + n2;
            Console.Write("{0}, ", n);

            // Should be 2
            n = n + n2;
            Console.Write("{0}, ", n);

        }
    }
}
