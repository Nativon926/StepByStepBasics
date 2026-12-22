using System;
using System.Collections.Generic;
using System.Text;

namespace CodeStepByStepLoops
{
    internal class ComputeSumOfDigitsClass
    {
        public static void Main ()
        {
            int sum = 0;
            int userInt;
            Console.Write("Type an Integer: ");
            userInt = Convert.ToInt32(Console.ReadLine());

            for (int i = 0; i < userInt; i++)
            {
                sum = userInt % 10;
            }

            Console.WriteLine("Digit sum is " + sum);
        }
    }
}
