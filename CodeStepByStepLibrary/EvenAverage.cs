using System;
using System.Collections.Generic;
using System.Text;

namespace StepByStepBasics
{
    internal class EvenAverage
    {
        public static void Main()
        {
            int inputVal = 0;
            double total = 0;
            int evenCount = -1;

            do
            {
                System.Console.Write("int? ");
                inputVal = Convert.ToInt32(System.Console.ReadLine());
                if(inputVal % 2 == 0)
                {
                    total += inputVal;
                    evenCount++;
                }
                else
                {
                    continue;
                }

            } while (inputVal != 0);

            System.Console.WriteLine("Total: {0}", total);
            System.Console.WriteLine("Even Count: {0}", evenCount);
            System.Console.WriteLine("Average: {0}", total / evenCount);

        }


    }
}
