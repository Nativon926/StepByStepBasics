using System;
using System.Collections.Generic;
using System.Text;

namespace StepByStepBasics
{
    internal class NumberLoops
    {
        public static void Main()
        {
            for(int i =1; i <=5; i++)
            {
                for(int j = 5; j >= 1; j--)
                {
                    if(i == j)
                    {
                        System.Console.Write(j);
                    }
                    else
                    {
                        System.Console.Write(".");
                    }
                }
                System.Console.WriteLine();
            }
        }
    }
}