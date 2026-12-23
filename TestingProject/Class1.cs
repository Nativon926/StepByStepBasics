using System;
using System.Collections.Generic;
using System.Text;

namespace TestingProject
{
    internal class Class1
    {
        public static void Main()
        {
            for (int i = 1; i <= 10; i++)
            {
                for (int j = 1; j <= 10 - i; j++)
                {
                    Console.Write(" ");
                }
                for (int j = 1; j <= 2 * i - 1; j++)
                {
                    Console.Write("*");
                }
                Console.WriteLine();
            }
        }
    }
}
