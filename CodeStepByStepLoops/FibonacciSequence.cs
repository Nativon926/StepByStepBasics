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
            int n1 = 1;
            int n2 = 1;

            do
            {
                // Output n and n1 to the console
                Console.Write(n);

                n2 = n + n1; // add previous two numbers together
                n = n1; 
                n1 = n2;

                if (n <= max)
                {
                    Console.Write(", ");
                }

            } while (n <= max); // Keep the sequence going until max is met

        }
    }
}
