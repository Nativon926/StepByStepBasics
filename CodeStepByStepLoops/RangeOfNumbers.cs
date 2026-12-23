using System;
using System.Collections.Generic;
using System.Text;

namespace CodeStepByStepLoops
{
    internal class RangeOfNumbers
    {
        public static void Main()
        {
            int start;
            int end;

            Console.Write("Start? ");
            start = Convert.ToInt32(Console.ReadLine());

            Console.Write("End? ");
            end = Convert.ToInt32(Console.ReadLine());

            if (start < end)
            {
                for (int i = start; i < end; i++)
                {
                    Console.Write("{0}, ", i);
                }
                Console.Write(end);
            }
            else 
            {
                for (int i = start; end < i; i--)
                {
                    Console.Write("{0}, ", i);
                }
                Console.Write(end);
            }
           
        }   
    }    
}

