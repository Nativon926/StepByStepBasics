using System;
using System.Collections.Generic;
using System.Text;

namespace StepByStepBasics
{
    internal class EvenAverage
    {
        public static void Main()
        {
            int first = 2;
            int second = 4;
            int third = 11;
            double total = 0;
            int numEven = 0;

            System.Console.WriteLine("{0} + {1} = {2}", 2, 4, (first + second));
            if (first % 2 == 0)
            {
                System.Console.WriteLine("{0} is even", first);
                total += first;
                numEven++;
            }
            else
            {
                System.Console.WriteLine("{0} is odd", first);
            }


            if (second % 2 == 0)
            {
                System.Console.WriteLine("{0} is even", second);
                total += second;
                numEven++;
            }
            else
            {
                System.Console.WriteLine("{0} is odd", second);
            }


            if (third % 2 == 0)
            {
                total += third;
                numEven++;
                System.Console.WriteLine("{0} is even", third);
            }
            else
            {
                System.Console.WriteLine("{0} is odd", third);
            }

            double average = total / 2;
            System.Console.WriteLine("Average of even numbers: {0}", average);

        }


    }
}
