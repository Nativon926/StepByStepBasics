using System;
using System.Collections.Generic;
using System.Text;

namespace TestingProject
{
    internal class Class1
    {
        public static void Main()
        {
            Console.WriteLine(3 * 4 + 5 * 6 + 7 * -2);
            Console.WriteLine(1.5 * 2.0 + (5.5 / 2) + 5 / 4);
            Console.WriteLine(23 % 5 + 31 / 4 % 3 - 17 % (16 % 10));
            Console.WriteLine("1" + 2 + 3 + "4" + 5 * 6 + "7" + (8 + 9));
            Console.WriteLine(345 / 10 / 3 * 55 / 5 / 6 + 10 / (5 / 2.0));
            Console.WriteLine(1 / 2 > 0 || 4 == 9 % 5 || 1 + 1 < 1 - 1);
        }
    }
}
