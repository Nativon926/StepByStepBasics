using System;
using System.Collections.Generic;
using System.Text;

namespace StepByStepBasics
{
    internal class StandfordVsCal
    {
        public static void Main()
        {
            int standfordScore = 0;
            int calScore = 0;

            Console.Write("Standford: How many points did they score? ");
            standfordScore = Convert.ToInt32(Console.ReadLine());
            Console.Write("Cal: How many points did they score? ");
            calScore = Convert.ToInt32(Console.ReadLine());

            if (standfordScore > calScore)
            {
                Console.Write("Standford won!");
            }
            else
            {
                Console.Write("Cal won!");
            }
        }
    }
}
