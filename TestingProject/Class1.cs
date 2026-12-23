using System;
using System.Collections.Generic;
using System.Text;

namespace TestingProject
{
    internal class Class1
    {
        public static void Main()
        {
            int a = 5;
            int b = 1;
            int c = 3;
            int three = a;
            int one = b + 1;

            Axiom(a, b, c);
            Axiom(c, three, 10);
            three = Axiom(b + c, one + three, a + one);
            a++;
            b = 0;
            a = Axiom(three, 2, one);
        }

        public static int Axiom(int c, int b, int a)
        {
            Console.WriteLine(a + " + " + c + " = " + b);
            return a + b;
        }
    }
    
}
