using System;
using System.Collections.Generic;
using System.Text;

namespace CodeStepByStepLoops
{
    internal class NumberLoops3
    {
        public static void Main()
        {
            for (int i = 1; i < 6; i++)
            {
                for (int j = 1; j < 6 - i; j++)
                {
                    Console.Write(".");
                    /* else if (j == i)
                    {
                        Console.Write(i);
                    } else
                    {
                        Console.Write(".");
                    }*/
                }
                
                for(int j = i; j > 0; j--)
                {
                    if (j == i)
                    {
                        Console.Write(i);
                    } else
                    {
                        Console.Write(".");
                    }
                }

                Console.WriteLine();
            }
        }
    }
}
