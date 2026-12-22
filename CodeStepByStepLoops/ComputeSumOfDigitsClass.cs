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
          
            Console.Write("Type an integer: ");
            userInt = Convert.ToInt32(Console.ReadLine());
            int max = userInt;

            while ( userInt > 0)
            {
                sum += userInt % 10;
                userInt /= 10;
                
            }
            Console.WriteLine("Digit sum is " + sum);
        }
    }
}
