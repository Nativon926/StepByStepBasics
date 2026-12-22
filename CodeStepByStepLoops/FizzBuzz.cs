using System;
using System.Collections.Generic;
using System.Text;

namespace CodeStepByStepLoops
{
    internal class FizzBuzz
    {
        public static void Main()
        {
            Console.Write("Max value? ");
            int max = Convert.ToInt32(Console.ReadLine());

            // Iterate from 1 up to max and display each number according to the rules of Fizz Buzz. 
            for(int i = 1; i <= max; i++)
            {
                // if the number if both a multiple of 5 and 3 output "FizzBuzz"
                if(i % 3 == 0 && i % 5 == 0)
                {
                    Console.Write("FizzBuzz ");
                }
               // if just a multiple of 3 display "Fizz"
                else if(i % 3 == 0)
                {
                    Console.Write("Fizz ");
                }
                // if just a multiple of 5 display "Buzz"
                else if (i % 5 == 0)
                {
                    Console.Write("Buzz ");
                }
                else
                {
                 // all numbers other than multiples of 5 or 3 displayes normally.
                    Console.Write("{0} ", i);
                }

                // Every 20 numbers go to the next line
                if(i % 20 == 0)
                {
                    Console.WriteLine();
                }
            }
        }
    }
}
