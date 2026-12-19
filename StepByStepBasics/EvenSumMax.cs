using System;
using System.Collections.Generic;
using System.Text;

namespace StepByStepBasics
{
    internal class EvenSumMax
    {
        public static void Main()
        {
            int totalCount = 0;
            int totalEvenSum = 0;
            int maxEven = 0;
            int inputVal = 0;

            Console.Write("how many integers? ");
            totalCount = Convert.ToInt32(Console.ReadLine());

            for(int i = 0; i < totalCount; i++)
            {
                Console.Write("next integer? ");
                inputVal = Convert.ToInt32(Console.ReadLine());
                if (inputVal % 2 == 0)
                {
                    totalEvenSum += inputVal;
                    if (inputVal > maxEven)
                    {
                        maxEven = inputVal;
                    }
                }
            }
            Console.WriteLine("even sum = {0}", totalEvenSum);
            Console.WriteLine("even max = {0}", maxEven);
        }
    }
}
